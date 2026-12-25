using System;
using System.Windows.Forms;

namespace Otaku_Greed
{
    /// <summary>
    /// The two buzz controllers used in the Terminator showdowns.
    ///
    /// The controllers are joystick buttons that the JoyToKey software turns into key
    /// presses (see the "Otaku Greed.cfg" JoyToKey profile):
    ///     Joystick 1, Button 1  sends the 1 key  (virtual key 0x31) = buzzer 1
    ///     Joystick 1, Button 16 sends the = key  (virtual key 0xBB) = buzzer 2
    ///
    /// The keys are picked up for the whole game, whichever of its windows has the focus,
    /// so it does not matter if the host screen or the player screen was clicked last.
    /// If the JoyToKey profile is changed, change the two keys below to match.
    ///
    /// The host can press the reset key (Backspace) on the keyboard to open the buzzers
    /// again after a player buzzed in by accident.
    /// </summary>
    internal static class Buzzers
    {
        /// <summary>Key sent by JoyToKey for buzzer 1 (Button01=1, 31:00:00:00).</summary>
        public const Keys Buzzer1Key = Keys.D1;

        /// <summary>Key sent by JoyToKey for buzzer 2 (Button16=1, BB:00:00:00).</summary>
        public const Keys Buzzer2Key = Keys.Oemplus;

        /// <summary>Key the host presses to open the buzzers again after an accidental buzz.</summary>
        public const Keys ResetKey = Keys.Back;

        private static bool installed;
        private static Action<int> buzzedIn;
        private static Func<bool> resetRequested;

        /// <summary>True while the game is waiting for a player to buzz in.</summary>
        public static bool IsArmed
        {
            get { return buzzedIn != null; }
        }

        /// <summary>
        /// Starts listening for the buzzer keys. Called once when the game starts.
        /// </summary>
        public static void Install()
        {
            if (!installed)
            {
                installed = true;
                Application.AddMessageFilter(new BuzzerFilter());
            }
        }

        /// <summary>
        /// Opens the buzzers. The first buzzer pressed locks the other one out and
        /// <paramref name="onBuzzedIn"/> is called once with the buzzer number (1 or 2).
        /// </summary>
        public static void Arm(Action<int> onBuzzedIn)
        {
            buzzedIn = onBuzzedIn;
        }

        /// <summary>
        /// Sets what happens when the host presses the reset key. The handler returns
        /// true if there was a buzz to reset. Pass null to switch the reset key off.
        /// </summary>
        public static void SetResetHandler(Func<bool> onResetRequested)
        {
            resetRequested = onResetRequested;
        }

        /// <summary>
        /// Closes the buzzers, any buzzer pressed after this is ignored.
        /// </summary>
        public static void Disarm()
        {
            buzzedIn = null;
        }

        /// <summary>
        /// Works out which buzzer a key belongs to, 0 if the key is not a buzzer.
        /// </summary>
        public static int BuzzerFromKey(Keys key)
        {
            switch (key & Keys.KeyCode)
            {
                case Buzzer1Key:
                    return 1;
                case Buzzer2Key:
                    return 2;
                default:
                    return 0;
            }
        }

        /// <summary>
        /// Handles a key that was pressed. Returns true if the key was a buzzer key
        /// and the buzzers were open, or the reset key and there was a buzz to reset.
        /// </summary>
        public static bool KeyPressed(Keys key)
        {
            if ((key & Keys.KeyCode) == ResetKey)
            {
                return resetRequested != null && resetRequested();
            }

            int buzzer = BuzzerFromKey(key);

            if (buzzer == 0 || buzzedIn == null)
            {
                return false;
            }

            // lock out the other buzzer before telling the game who buzzed in
            Action<int> handler = buzzedIn;
            buzzedIn = null;
            handler(buzzer);

            return true;
        }

        private sealed class BuzzerFilter : IMessageFilter
        {
            private const int WM_KEYDOWN = 0x0100;
            private const int WM_KEYUP = 0x0101;
            private const int WM_CHAR = 0x0102;

            // the buzzer key that is being held down, so the rest of that key press
            // (the typed character and the key release) is kept away from the windows
            private Keys heldKey = Keys.None;

            public bool PreFilterMessage(ref Message m)
            {
                switch (m.Msg)
                {
                    case WM_KEYDOWN:
                        Keys key = (Keys)(m.WParam.ToInt64() & 0xFFFF);

                        if (heldKey != Keys.None && key == heldKey)
                        {
                            // the buzzer is still being held down (key repeat)
                            return true;
                        }

                        if (Control.ModifierKeys == Keys.None && KeyPressed(key))
                        {
                            heldKey = key;
                            return true;
                        }

                        return false;

                    case WM_CHAR:
                        return heldKey != Keys.None;

                    case WM_KEYUP:
                        if (heldKey != Keys.None && (Keys)(m.WParam.ToInt64() & 0xFFFF) == heldKey)
                        {
                            heldKey = Keys.None;
                            return true;
                        }

                        return false;

                    default:
                        return false;
                }
            }
        }
    }
}
