using System;
using System.Media;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    public partial class FirstSafeHaven
    {
        private int count = 0;
        private SoundPlayer player;

        public FirstSafeHaven()
        {
            InitializeComponent();
        }

        private void FirstSafeHaven_Load(object sender, EventArgs e)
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

            // show Questions5and6PlayerScreen
            My.MyProject.Forms.Questions5and6PlayerScreen.Show();
        }
        private void EndGame_Click(object sender, EventArgs e)
        {
            // PostScript
            Environment.Exit(0);
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 2:
                    {
                        // cue terminator sound
                        player.Stop();
                        player = new SoundPlayer(Resources.Terminator_Theme);
                        player.Play();

                        // Show Terminator Rules
                        Script.Text = "That's the sound of my friend, but for some of you, it might be your nightmare." + Environment.NewLine + "It's the sound of the Terminator. It gives one player" + Environment.NewLine + "a chance to eliminate another player and take his or her score. Once more," + Environment.NewLine + "the eliminated player's safety net will be reduced to ¥25,000 or $10 Crunchyroll Gift Card." + Environment.NewLine + "The player can keep the team the way it is, but to sweeten the offer" + Environment.NewLine + "I'm going to offer the selected player ¥10,000, win or lose." + Environment.NewLine + "Players can only get one Terminator Bonus and Terminator Bonuses are NOT at risk." + Environment.NewLine + "All Terminators will have their shares at risk for special event purposes." + Environment.NewLine + "I'm going to activate the Terminator now.";
                        break;
                    }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        // show ¥200,000 topic to host
                        Script.Text = "Up to now, you only need one answer for each question." + Environment.NewLine + "For the rest of your game, all questions will have four answers." + Environment.NewLine + "Now " + Player1.Text + ", you will need all of your teammates to get your four answers." + Environment.NewLine + "Now, the next question is for ¥200,000 which results in a $25 Crunchyroll Gift Card." + Environment.NewLine + "Before you decide if you want to play on," + Environment.NewLine + "I'll going to give you the topic for the ¥200,000 question." + Environment.NewLine + "It's Sword Art Online. Do you want to quit or do you feed the need for Otaku Greed?";

                        // enable PlayOn and EndGame
                        EndGame.Enabled = true;
                        PlayOn.Enabled = true;

                        // disable btnNext
                        btnNext.Enabled = false;
                        break;
                    }
                case 3:
                    {
                        // stop audio
                        My.MyProject.Computer.Audio.Stop();

                        // start Terminator
                        My.MyProject.Forms.Terminator1.Show();

                        // close the form
                        Hide();
                        break;
                    }
            }
        }
    }
}