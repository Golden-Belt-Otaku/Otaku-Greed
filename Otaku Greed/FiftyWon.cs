using System;
using System.Media;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    public partial class FiftyWon
    {
        private int count = 0;
        private SoundPlayer player;

        public FiftyWon()
        {
            InitializeComponent();
        }

        private void FiftyWon_Load(object sender, EventArgs e)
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
            Script.Text = "All right we are going on to the ¥75,000 question." + Environment.NewLine + "The ¥75,000 question will be answered by player that" + Environment.NewLine + "selected number 3 in the Right to Stay Game" + Environment.NewLine + "which is " + Player3.Text + "." + Environment.NewLine + Player3.Text + " welcome to greed. Now, if I give you ¥2,000,000," + Environment.NewLine + "what would you spend it on?";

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
                        Script.Text = "For the next two questions, you have 60 seconds to give me your answer." + Environment.NewLine + "The captin has the remainder of the time with a miminum of 30 seconds to accept or reject." + Environment.NewLine + "Okay. Here is your ¥75,000 question.";
                        break;
                    }
                case 2:
                    {
                        // open question3
                        My.MyProject.Forms.Question3.Show();
                        break;
                    }
            }
        }
    }
}