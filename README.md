# Otaku-Greed

Host software for Otaku Greed, a team quiz game played at anime convention panels. A team of five climbs the "Tower of Greed" through eight questions worth ¥25,000 up to ¥2,000,000, with one-question Terminator showdowns before the ¥200,000, ¥500,000 and ¥1,000,000 questions.

The program runs the show for the host: it opens a host window with the script and controls, and a separate player screen to put in front of the contestants and audience. It also plays the music and think cues.

## Requirements

- Windows 10 version 2004 or later
- .NET Framework 4.8 (part of Windows 10 and 11, nothing to install)
- Optional: [JoyToKey](https://joytokey.net/) and a controller, for the showdown buzzers

## Building

The project is a C# Windows Forms application targeting .NET Framework 4.8.

1. Open `Otaku Greed.sln` in Visual Studio.
2. Build the solution. The program is written to `Otaku Greed\bin\Debug` or `Otaku Greed\bin\Release` as `Otaku Greed.exe`.

The sounds and images are embedded in the exe, so it runs on its own alongside `Otaku Greed.exe.config`.

## Setting up a show

The Welcome window is where the players and the questions are set up. It shows only each file's name, its topic and whether it can be used, never a question or its answer, so it can be on screen while people are in the room.

1. **Import the eight question files** (see below).
2. **Type the six players' names**, in the order they choose in the Right to Stay. Five of them make the team. A name that is left empty is played as "Player 1" to "Player 6".
3. Click **Start The Show**. It can be clicked once every question has a usable file. The files are read once more at that moment, so a file that was corrected after the import is played as it is now.

### Importing the question files

Each question is one plain text file. Any of these brings the files in:

- **Import Question Files...**: select all eight files at once.
- **Browse...**: choose the file for the selected question. A double click on a question does the same.
- Drag the files, or the folder that holds them, onto the window.

The number in a file's name says which question it is for: `Question 1.txt` to `Question 8.txt`, `Q3.txt`, `3 - Studio Ghibli.txt` or `Anime Quiz 03.txt`. A number after "Question" or "Q" counts first, then the number the name begins with, then the last number in the name. Files without a number from 1 to 8 take the questions that are still free, in the order of their names. Eight or more files replace the whole list; fewer only replace the questions they are named for.

**Move Up** and **Move Down** swap the selected question's file with its neighbour, **Remove** takes it off the list and **Clear All** empties the list. The text under the list says what was imported and what is wrong with a file.

A file is marked **Ready**, **Ready - check** (it can be used, but something should be looked at: a text that is probably too long for the Player Screen, a blank topic, the same question twice) or with what is wrong with it.

### Question file format

Plain text, as Notepad saves it. The questions do not all have the same number of choices and answers, so their files do not have the same number of lines:

| Question | Played for | Choices | Correct answers | Lines in the file |
| --- | --- | --- | --- | --- |
| 1 | ¥25,000 | 4 | 1 | 9 |
| 2 | ¥50,000 | 4 | 1 | 9 |
| 3 | ¥75,000 | 5 | 1 | 10 |
| 4 | ¥100,000 | 5 | 1 | 10 |
| 5 | ¥200,000 | 6 | 4 | 14 |
| 6 | ¥500,000 | 7 | 4 | 15 |
| 7 | ¥1,000,000 | 8 | 4 | 16 |
| 8 | ¥2,000,000 | 9 | 4 | 17 |

| Lines | Content |
| --- | --- |
| 1 | The topic. The host's script names the topic of Questions 4 and 5 before they are asked. |
| 2 to 4 | The question, on up to three lines. Leave the lines you do not need empty. |
| next | The choices, one on each line. Every choice needs a text of its own. |
| last | The correct answer, or for Questions 5 to 8 the four correct answers, one on each line: the text of the choice, or its letter (A for the first choice). |

Example for Question 1:

```text
Anime Basics
What is the Japanese word for
hand-drawn or computer animation?

Anime
Manga
Kawaii
Sushi
Anime
```

An answer line is read the way people write it: `B`, `b.`, `(B)`, `Choice B`, `Answer: B`, `Kyoto`, `Answer: Kyoto`, `B: Kyoto`. It is refused when it does not say which choice is meant, for example a text that is none of the choices, or a single letter that is also the text of another choice. For Questions 5 to 8 the four answers have to be four different choices.

Each line of the question and each choice is shown on a single line of the screens, so keep them short.

`Sample Questions` holds eight ready-made files for trying the program out.

## Buzzers

The Terminator showdowns use two buzzers, read as keyboard keys:

| Buzzer | Key | Player |
| --- | --- | --- |
| 1 | `1` | The player the Terminator picked |
| 2 | `=` | The player they called out |

- The buzzers open when the host clicks "Rules" in a showdown.
- The first press locks out the other buzzer, turns that player's name red on the host and player screens, and shows who buzzed in on the host script.
- The buzzers close, and the red clears, when the host clicks the player who lost.
- The keys work whichever of the game's windows has focus.
- After an accidental buzz, the host presses Backspace on the keyboard. This clears the red name, puts the host script back, and opens both buzzers again. Backspace does nothing unless a player has buzzed in.

The buzzer keys and the reset key are constants at the top of `Otaku Greed\Buzzers.cs`.

### JoyToKey

JoyToKey turns controller buttons into those key presses. The profile in `Installer\JoyToKey\Otaku Greed.cfg` maps Button 1 on Joystick 1 to the `1` key and Button 16 to the `=` key.

To use it, put the profile in JoyToKey's profile folder (normally `Documents\JoyToKey`), start JoyToKey, and select the "Otaku Greed" profile before the game begins. The "Install JoyToKey Buzzer Profile" button on the Welcome window copies the profile there for you, and so can the Inno Setup installer. Neither replaces an existing profile of the same name.

## Installers

The game can be shipped as an MSIX package or as a classic setup program. Both install the same game.

### MSIX package

`Otaku Greed.Package` is a Windows Application Packaging Project (Desktop Bridge) that wraps the game in an MSIX package for sideloading. Building it needs Visual Studio with the "Windows application development" workload.

To build the signed package, run:

```powershell
powershell -ExecutionPolicy Bypass -File Installer\Build-Msix.ps1
```

The script writes `Otaku Greed.Package_<version>_AnyCPU.msix` and a matching `.cer` certificate to a folder under `Installer\Release\Msix`. One package runs on every Windows architecture.

- The package is signed with a self-signed certificate for `CN=Golden Belt Otaku LLC`. The script creates it in your personal certificate store the first time it runs. Back it up with its private key if you will ever build on another computer; a package signed with a new certificate has to be trusted again by everyone who installs it.
- The package version in `Otaku Greed.Package\Package.appxmanifest` must match `AssemblyVersion` in `Otaku Greed\Properties\AssemblyInfo.cs`. The script stops if they differ.
- Packages built from inside Visual Studio are not signed; use the script for a package to hand out.
- The logo images in `Otaku Greed.Package\Images` are generated from the title picture by `Installer\New-MsixLogos.ps1`.

To install it on another computer, copy the `.msix` and the `.cer` there, then:

1. Trust the certificate, once per computer. Double-click the `.cer`, choose "Install Certificate", "Local Machine", "Place all certificates in the following store", and pick "Trusted People". This needs an administrator.
2. Double-click the `.msix` and choose Install.

Alternatively, copy the whole output folder and run `Install.ps1` in it, which does both steps.

The game then appears in the Start menu and is removed from Settings, Apps like any other app. An MSIX package cannot copy the JoyToKey profile during installation; use the button on the Welcome window instead.

### Setup program

`Installer\Otaku Greed.iss` is an [Inno Setup](https://jrsoftware.org/isinfo.php) script (Inno Setup 6 or later).

1. Build the solution in Release.
2. Compile `Installer\Otaku Greed.iss`. The installer is written to `Installer\Release`.

The installer:

- installs the game to Program Files with a Start Menu entry and an optional desktop shortcut;
- warns if .NET Framework 4.8 is missing (it does not download it);
- keeps a copy of the JoyToKey profile in a `JoyToKey` folder beside the game;
- optionally copies the profile to `Documents\JoyToKey`, without replacing an existing profile of the same name.

It does not install JoyToKey itself.

## License

Otaku-Greed is released under the [MIT License](LICENSE).
