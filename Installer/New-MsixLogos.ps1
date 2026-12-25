# Generates the MSIX logo images in "Otaku Greed.Package\Images" from the
# game's title picture. The picture is fitted inside each logo and the rest is
# filled with the picture's own background colour.
#
# Run this again only if the title picture changes:
#     powershell -ExecutionPolicy Bypass -File Installer\New-MsixLogos.ps1

$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root   = Split-Path -Parent $PSScriptRoot
$source = Join-Path $root 'Otaku Greed\Resources\Otaku Greed (Software).png'
$images = Join-Path $root 'Otaku Greed.Package\Images'
New-Item -ItemType Directory -Force $images | Out-Null

$picture    = [System.Drawing.Image]::FromFile($source)
$background = ([System.Drawing.Bitmap]$picture).GetPixel(0, 0)

function New-Logo([string]$name, [int]$width, [int]$height) {
    $logo     = New-Object System.Drawing.Bitmap $width, $height
    $graphics = [System.Drawing.Graphics]::FromImage($logo)
    $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
    $graphics.PixelOffsetMode   = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $graphics.Clear($background)

    # fit the whole picture inside the logo, centred
    $scale = [Math]::Min($width / $picture.Width, $height / $picture.Height)
    $w = $picture.Width * $scale
    $h = $picture.Height * $scale
    $target = New-Object System.Drawing.Rectangle ([int][Math]::Round(($width - $w) / 2)), ([int][Math]::Round(($height - $h) / 2)), ([int][Math]::Round($w)), ([int][Math]::Round($h))

    # mirror the picture at its edges so they do not blend into a visible seam
    $edges = New-Object System.Drawing.Imaging.ImageAttributes
    $edges.SetWrapMode([System.Drawing.Drawing2D.WrapMode]::TileFlipXY)
    $graphics.DrawImage($picture, $target, 0, 0, $picture.Width, $picture.Height, [System.Drawing.GraphicsUnit]::Pixel, $edges)
    $edges.Dispose()

    $graphics.Dispose()
    $logo.Save((Join-Path $images $name), [System.Drawing.Imaging.ImageFormat]::Png)
    $logo.Dispose()
}

# Start menu tiles and the Store logo, at 100% and 200% display scale
foreach ($scale in 100, 200) {
    $f = $scale / 100
    New-Logo "Square44x44Logo.scale-$scale.png"   (44 * $f)  (44 * $f)
    New-Logo "Square150x150Logo.scale-$scale.png" (150 * $f) (150 * $f)
    New-Logo "Wide310x150Logo.scale-$scale.png"   (310 * $f) (150 * $f)
    New-Logo "StoreLogo.scale-$scale.png"         (50 * $f)  (50 * $f)
}

# taskbar, Start menu list and Alt+Tab icons
foreach ($size in 16, 24, 32, 48, 256) {
    New-Logo "Square44x44Logo.targetsize-$size.png" $size $size
    New-Logo "Square44x44Logo.targetsize-${size}_altform-unplated.png" $size $size
}

$picture.Dispose()
Get-ChildItem $images | Select-Object Name, Length
