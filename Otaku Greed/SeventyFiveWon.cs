using System;
using System.Media;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    public partial class SeventyFiveWon
    {
        private int count = 0;
        private SoundPlayer player;

        public SeventyFiveWon()
        {
            InitializeComponent();
        }

        private void SeventyFiveWon_Load(object sender, EventArgs e)
        {
            // transfer Player info
            Player1.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player5.Text;

            // play background music
            player = new SoundPlayer(Resources.Background_Music);
            player.PlayLooping();
        }

        private void EndGame_Click(object sender, EventArgs e)
        {
            // PostScript
            Environment.Exit(0);
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            // script
            Script.Text = "All right we are going on to the ¥100,000 question." + Environment.NewLine + "The ¥100,000 question will be answered by the player that" + Environment.NewLine + "selected number 2 in the Right to Stay Game" + Environment.NewLine + "which is " + Player2.Text + "." + Environment.NewLine + Player2.Text + " welcome to greed. Now, if I give you ¥2,000,000," + Environment.NewLine + "what would you spend it on?";

            // hide EndGame and PlayOn Buttons
            EndGame.Visible = false;
            PlayOn.Visible = false;

            // show Question3 Button
            MasterButton.Visible = true;
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        Script.Text = Player2.Text + " and " + Player1.Text + ", the next question will be Foregin Language." + Environment.NewLine + "Okay. Here is your ¥100,000 question.";
                        break;
                    }
                case 2:
                    {
                        // open question4
                        My.MyProject.Forms.Question4.Show();
                        break;
                    }
            }
        }

    }
}