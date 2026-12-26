using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class FirstSafeHaven : Form
    {
        private int count = 0;

        public FirstSafeHaven()
        {
            InitializeComponent();
        }

        private void FirstSafeHaven_Load(object sender, EventArgs e)
        {
            //transfer Player info
            Player1.Text = Forms.FirstHalfPlayerScreen.Player1.Text;
            Player2.Text = Forms.FirstHalfPlayerScreen.Player2.Text;
            Player3.Text = Forms.FirstHalfPlayerScreen.Player3.Text;
            Player4.Text = Forms.FirstHalfPlayerScreen.Player4.Text;
            Player5.Text = Forms.FirstHalfPlayerScreen.Player5.Text;

            //play background music
            Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.BackgroundLoop);

            //show Questions5and6PlayerScreen
            Forms.Questions5and6PlayerScreen.Show();
        }

        private void EndGame_Click(object sender, EventArgs e)
        {
            //PostScript
            Environment.Exit(0);
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            switch (count)
            {
                case 2:
                    //cue terminator sound
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Terminator_Theme, AudioPlayMode.Background);

                    //Show Terminator Rules
                    Script.Text = "That's the sound of my friend, but for some of you, it might be your nightmare." + Environment.NewLine + "It's the sound of the Terminator. It gives one player" + Environment.NewLine + "a chance to eliminate another player and take his or her score. Once more," + Environment.NewLine + "the elimminated player's safety net will be reduced to ¥25,000." + Environment.NewLine + "The player can keep the team the way it is, but to sweeten the offer" + Environment.NewLine + "I'm going to offer the selected player ¥10,000, win or lose." + Environment.NewLine + "I'm going to activate the Terminator now.";
                    break;
            }

            //enable next
            btnNext.Enabled = true;
            EndGame.Enabled = false;
            PlayOn.Enabled = false;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    //show ¥200,000 topic to host
                    Script.Text = "Up to now, you only need one answer for each question." + Environment.NewLine + "For the rest of your game, all questions will have four answers." + Environment.NewLine + "Now " + Player1.Text + ", you will need all of your teammates to get your four answers." + Environment.NewLine + "Now, the next question is for ¥200,000 which results in a $30 Crunchyroll Gift Card." + Environment.NewLine + "Before you decide if you want to play on," + Environment.NewLine + "I'll going to give you the topic for the ¥200,000 question." + Environment.NewLine + "It's " + GameSetup.Topic(5, "____________") + ". Do you want to quit" + Environment.NewLine + "or do you feed the need for Otaku Greed?";

                    //enable PlayOn and EndGame
                    EndGame.Enabled = true;
                    PlayOn.Enabled = true;

                    //disable btnNext
                    btnNext.Enabled = false;
                    break;
                case 3:
                    //stop audio
                    Audio.Stop();

                    //start Terminator
                    Forms.Terminator1.Show();

                    //close the form
                    Hide();
                    break;
            }
        }

    }
}
