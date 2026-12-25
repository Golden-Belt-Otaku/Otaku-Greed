using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    /// <summary>
    /// The buzz-in part of a Terminator showdown.
    ///
    /// Buzzer 1 (JoyToKey Button 1, the 1 key) is given to the player the Terminator chose.
    /// Buzzer 2 (JoyToKey Button 16, the = key) is given to the player that was called out.
    /// The first buzzer pressed locks the other one out, and the name of the player who
    /// buzzed in turns red on the host screen and on the player screen.
    ///
    /// If a player buzzed in by accident, the host presses the reset key (Backspace) to
    /// clear the buzz and open both buzzers again.
    /// </summary>
    internal static class Showdown
    {
        private static Label script;
        private static Label[] hostPlayers;
        private static Label[] screenPlayers;
        private static int challenger;
        private static string scriptBeforeBuzz;

        /// <summary>
        /// Opens the buzzers for the two players in the showdown.
        /// </summary>
        /// <param name="scriptLabel">the host script label</param>
        /// <param name="selector">number (1 to 5) of the player the Terminator chose</param>
        /// <param name="host">the five player labels on the host screen</param>
        /// <param name="screen">the five player labels on the player screen</param>
        public static void Open(Label scriptLabel, int selector, Label[] host, Label[] screen)
        {
            script = scriptLabel;
            hostPlayers = host;
            screenPlayers = screen;
            challenger = selector - 1;
            scriptBeforeBuzz = null;

            Buzzers.Arm(BuzzedIn);
            Buzzers.SetResetHandler(Reset);
        }

        /// <summary>
        /// Clears an accidental buzz and opens both buzzers again. Returns false if
        /// there is no showdown or nobody has buzzed in yet.
        /// </summary>
        public static bool Reset()
        {
            if (hostPlayers == null || Buzzers.IsArmed)
            {
                return false;
            }

            ClearBuzzedInMarker();

            //put the host script back to what it said before the buzz
            if (scriptBeforeBuzz != null)
            {
                script.Text = scriptBeforeBuzz;
                scriptBeforeBuzz = null;
            }

            Buzzers.Arm(BuzzedIn);

            return true;
        }

        /// <summary>
        /// Closes the buzzers and takes the buzzed in marker off the players.
        /// </summary>
        public static void Close()
        {
            Buzzers.Disarm();
            Buzzers.SetResetHandler(null);

            ClearBuzzedInMarker();

            script = null;
            hostPlayers = null;
            screenPlayers = null;
            scriptBeforeBuzz = null;
        }

        private static void ClearBuzzedInMarker()
        {
            if (hostPlayers != null)
            {
                for (int i = 0; i < hostPlayers.Length; i++)
                {
                    hostPlayers[i].ForeColor = Control.DefaultForeColor;
                    screenPlayers[i].ForeColor = Control.DefaultForeColor;
                }
            }
        }

        private static void BuzzedIn(int buzzer)
        {
            if (hostPlayers == null)
            {
                return;
            }

            //buzzer 1 belongs to the player the Terminator chose
            int player = challenger;

            if (buzzer == 2)
            {
                //buzzer 2 belongs to the other player in the showdown
                for (int i = 0; i < hostPlayers.Length; i++)
                {
                    if (i != challenger && hostPlayers[i].BackColor == Color.Orange)
                    {
                        player = i;
                        break;
                    }
                }
            }

            if (player < 0 || player >= hostPlayers.Length)
            {
                //nobody to mark, so keep the buzzers open
                Buzzers.Arm(BuzzedIn);
                return;
            }

            scriptBeforeBuzz = script.Text;

            //show who buzzed in on both screens
            hostPlayers[player].ForeColor = Color.Red;
            screenPlayers[player].ForeColor = Color.Red;

            script.Text = hostPlayers[player].Text + " buzzed in!" + Environment.NewLine + "Take the answer, then click the player who lost the showdown." + Environment.NewLine + "(Accidental buzz? Press Backspace to reset the buzzers.)";
        }
    }
}
