# Otaku-Greed

Host software for Otaku Greed, a team quiz game played at anime convention panels. A team of five climbs the "Tower of Greed" through eight questions worth ¥25,000 up to ¥2,000,000, with one-question Terminator showdowns before the ¥200,000, ¥500,000 and ¥1,000,000 questions.

The program runs the show for the host: it opens a host window with the script and controls, and a separate player screen to put in front of the contestants and audience. It also plays the music and think cues.

## Requirements

- Windows 10 version 20H2 or later
- .NET Framework 4.8.1
- Optional: [JoyToKey](https://joytokey.net/) and a controller, for the showdown buzzers

## Building

The project is a C# Windows Forms application targeting .NET Framework 4.8.1.

1. Open `Otaku Greed.sln` in Visual Studio.
2. Build the solution. The program is written to `Otaku Greed\bin\Debug` or `Otaku Greed\bin\Release` as `Otaku Greed.exe`.

The sounds and images are embedded in the exe, so it runs on its own alongside `Otaku Greed.exe.config`.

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

To use it, put the profile in JoyToKey's profile folder (normally `Documents\JoyToKey`), start JoyToKey, and select the "Otaku Greed" profile before the game begins. The installer can copy the profile there for you.

## Installer

`Installer\Otaku Greed.iss` is an [Inno Setup](https://jrsoftware.org/isinfo.php) script (Inno Setup 6 or later).

1. Build the solution in Release.
2. Compile `Installer\Otaku Greed.iss`. The installer is written to `Installer\Release`.

The installer:

- installs the game to Program Files with a Start Menu entry and an optional desktop shortcut;
- warns if .NET Framework 4.8.1 is missing (it does not download it);
- keeps a copy of the JoyToKey profile in a `JoyToKey` folder beside the game;
- optionally copies the profile to `Documents\JoyToKey`, without replacing an existing profile of the same name.

It does not install JoyToKey itself.

## License

Otaku-Greed is released under the [MIT License](LICENSE).
