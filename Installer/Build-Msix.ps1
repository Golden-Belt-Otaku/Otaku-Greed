# Builds the signed MSIX package of Otaku Greed for sideloading.
#
#     powershell -ExecutionPolicy Bypass -File Installer\Build-Msix.ps1
#
# The package is written to Installer\Release\Msix, together with the public
# certificate (.cer) that a computer must trust before it will install the
# package. One package runs on every Windows architecture.
#
# The package is signed with a self-signed code signing certificate kept in the
# current user's certificate store. It is created the first time this script
# runs. Its subject is the Publisher in Package.appxmanifest. The private key
# never leaves the certificate store and is not part of the repository; back
# the certificate up (certmgr.msc, Personal, Certificates, export with the
# private key) if the package will ever be built on another computer, because
# users have to trust each new certificate again.

$ErrorActionPreference = 'Stop'

$root     = Split-Path -Parent $PSScriptRoot
$solution = Join-Path $root 'Otaku Greed.sln'
$manifest = Join-Path $root 'Otaku Greed.Package\Package.appxmanifest'
$assembly = Join-Path $root 'Otaku Greed\Properties\AssemblyInfo.cs'
$output   = Join-Path $PSScriptRoot 'Release\Msix\'

# --- the package version must follow AssemblyInfo.cs -------------------------
$identity = ([xml](Get-Content $manifest -Raw)).Package.Identity
if ((Get-Content $assembly -Raw) -notmatch 'AssemblyVersion\("([\d.]+)"\)') {
    throw "AssemblyVersion was not found in $assembly"
}
if ($identity.Version -ne $Matches[1]) {
    throw "Package.appxmanifest is version $($identity.Version) but AssemblyInfo.cs is version $($Matches[1]). Make them the same."
}

# --- find or create the signing certificate ----------------------------------
$codeSigning = '1.3.6.1.5.5.7.3.3'
$certificate = Get-ChildItem Cert:\CurrentUser\My |
    Where-Object {
        $_.Subject -eq $identity.Publisher -and $_.HasPrivateKey -and
        $_.NotAfter -gt (Get-Date).AddDays(1) -and
        $_.EnhancedKeyUsageList.ObjectId -contains $codeSigning
    } |
    Sort-Object NotAfter -Descending | Select-Object -First 1

if (-not $certificate) {
    Write-Host "Creating a signing certificate for $($identity.Publisher)"
    $certificate = New-SelfSignedCertificate -Type Custom `
        -Subject $identity.Publisher `
        -FriendlyName 'Otaku Greed MSIX signing' `
        -KeyUsage DigitalSignature `
        -CertStoreLocation Cert:\CurrentUser\My `
        -NotAfter (Get-Date).AddYears(5) `
        -TextExtension @("2.5.29.37={text}$codeSigning", '2.5.29.19={text}')
}
Write-Host "Signing with certificate $($certificate.Thumbprint) (expires $($certificate.NotAfter.ToShortDateString()))"

# --- build -------------------------------------------------------------------
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msbuild = & $vswhere -latest -requires Microsoft.Component.MSBuild -find 'MSBuild\**\Bin\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) {
    throw 'MSBuild was not found. Install Visual Studio with the "Windows application development" workload.'
}

if (Test-Path $output) { Remove-Item $output -Recurse -Force }

& $msbuild $solution /m /nologo /v:minimal /restore `
    /p:Configuration=Release '/p:Platform=Any CPU' `
    /p:AppxBundle=Never `
    /p:UapAppxPackageBuildMode=SideloadOnly `
    /p:AppxPackageSigningEnabled=true `
    /p:PackageCertificateThumbprint=$($certificate.Thumbprint) `
    /p:AppxPackageDir=$output
if ($LASTEXITCODE -ne 0) {
    throw "The build failed (MSBuild exit code $LASTEXITCODE)."
}

Write-Host ''
Write-Host 'Built:'
Get-ChildItem $output -Recurse -Include *.msix, *.cer | ForEach-Object { Write-Host "  $($_.FullName)" }
