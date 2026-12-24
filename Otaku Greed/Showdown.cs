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
    /// </summary>
    internal static class Showdown
    {
        private static Label script;
        private static Label[] hostPlayers;
        private static Label[] screenPlayers;
        private static int challenger;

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

            Buzzers.Arm(BuzzedIn);
        }

        /// <summary>
        /// Closes the buzzers and takes the buzzed in marker off the players.
        /// </summary>
        public static void Close()
        {
            Buzzers.Disarm();

            if (hostPlayers != null)
            {
                for (int i = 0; i < hostPlayers.Length; i++)
                {
                    hostPlayers[i].ForeColor = Control.DefaultForeColor;
                    screenPlayers[i].ForeColor = Control.DefaultForeColor;
                }
            }

            script = null;
            hostPlayers = null;
            screenPlayers = null;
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
                return;
            }

            //show who buzzed in on both screens
            hostPlayers[player].ForeColor = Color.Red;
            screenPlayers[player].ForeColor = Color.Red;

            script.Text = hostPlayers[player].Text + " buzzed in!" + Environment.NewLine + "Take the answer, then click the player who lost the showdown.";
        }
    }
}
