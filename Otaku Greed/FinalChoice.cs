using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    public partial class FinalChoice
    {
        internal int finalPlayers = 1;
        private int count = 0;
        private SoundPlayer player;

        public FinalChoice()
        {
            InitializeComponent();
        }

        private void FinalChoice_Load(object sender, EventArgs e)
        {
            // transfer players
            Player1.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player5.Text;

            // play background music
            player.Stop();
            player = new SoundPlayer(Resources.Background_Music);
            player.PlayLooping();

            if (!string.IsNullOrEmpty(Player2.Text))
            {
                finalPlayers += 1;
            }

            if (!string.IsNullOrEmpty(Player3.Text))
            {
                finalPlayers += 1;
            }

            if (!string.IsNullOrEmpty(Player4.Text))
            {
                finalPlayers += 1;
            }

            if (!string.IsNullOrEmpty(Player5.Text))
            {
                finalPlayers += 1;
            }
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        // check if players is showen
                        if (!string.IsNullOrEmpty(Player2.Text))
                        {
                            var player2Result = MessageBox.Show("Did " + Player2.Text + " decided to Played on?", "Player 2 Choice", MessageBoxButtons.YesNo);

                            if (player2Result == DialogResult.No)
                            {
                                finalPlayers -= 1;

                                // turn Player2 Into red
                                Player2.BackColor = Color.Red;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;
                                Player2.ForeColor = Color.White;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player2.ForeColor = Player2.ForeColor;
                            }
                            else
                            {
                                // turn Player2 Into Green
                                Player2.BackColor = Color.Green;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;
                                Player2.ForeColor = Color.White;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player2.ForeColor = Player2.ForeColor;
                            }
                        }

                        if (!string.IsNullOrEmpty(Player3.Text))
                        {
                            var player3Result = MessageBox.Show("Did " + Player3.Text + " decided to Played on?", "Player 3 Choice", MessageBoxButtons.YesNo);

                            if (player3Result == DialogResult.No)
                            {
                                finalPlayers -= 1;

                                // turn Player3 Into red
                                Player3.BackColor = Color.Red;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;
                                Player3.ForeColor = Color.White;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player3.ForeColor = Player3.ForeColor;
                            }
                            else
                            {
                                // turn Player3 Into Green
                                Player3.BackColor = Color.Green;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;
                                Player3.ForeColor = Color.White;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player3.ForeColor = Player3.ForeColor;
                            }
                        }

                        if (!string.IsNullOrEmpty(Player4.Text))
                        {
                            var player4Result = MessageBox.Show("Did " + Player4.Text + " decided to Played on?", "Player 4 Choice", MessageBoxButtons.YesNo);

                            if (player4Result == DialogResult.No)
                            {
                                finalPlayers -= 1;

                                // turn Player4 Into red
                                Player4.BackColor = Color.Red;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;
                                Player4.ForeColor = Color.White;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player4.ForeColor = Player4.ForeColor;
                            }
                            else
                            {
                                // turn Player4 Into Green
                                Player4.BackColor = Color.Green;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;
                                Player4.ForeColor = Color.White;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player4.ForeColor = Player4.ForeColor;
                            }
                        }

                        if (!string.IsNullOrEmpty(Player5.Text))
                        {
                            var player5Result = MessageBox.Show("Did " + Player5.Text + " decided to Played on?", "Player 5 Choice", MessageBoxButtons.YesNo);

                            if (player5Result == DialogResult.No)
                            {
                                finalPlayers -= 1;

                                // turn Player5 Into red
                                Player5.BackColor = Color.Red;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor;
                                Player5.ForeColor = Color.White;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player5.ForeColor = Player5.ForeColor;
                            }
                            else
                            {
                                // turn Player5 Into Green
                                Player5.BackColor = Color.Green;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor;
                                Player5.ForeColor = Color.White;
                                My.MyProject.Forms.Questions7and8PlayerScreen.Player5.ForeColor = Player5.ForeColor;
                            }
                        }

                        // check Player 1 wants to play
                        var player1Result = MessageBox.Show("Did " + Player1.Text + " decided to Played on?", "Player 1 Choice", MessageBoxButtons.YesNo);

                        if (player1Result == DialogResult.No)
                        {
                            finalPlayers -= 1;

                            // turn Player1 Into red
                            Player1.BackColor = Color.Red;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;
                            Player1.ForeColor = Color.White;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.ForeColor = Player1.ForeColor;
                        }
                        else
                        {
                            // turn Player1 Into Green
                            Player1.BackColor = Color.Green;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;
                            Player1.ForeColor = Color.White;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.ForeColor = Player1.ForeColor;
                        }

                        break;
                    }
                case 2:
                    {
                        if (finalPlayers == 0)
                        {
                            //play end theme
                            player.Stop();
                            player = new SoundPlayer(Resources.Ending_Theme);
                            player.PlaySync();
                            
                            // end the game
                            Environment.Exit(0);
                        }
                        else
                        {
                            // play tense music
                            player.Stop();
                            player = new SoundPlayer(Resources.Final_Choice);
                            player.Play();

                            // script
                            Script.Text = "Please go to Jackpot Hill as we continue the game." + Environment.NewLine + "Now, we know who is playing for what everyone is playing for a $100 Crunchyroll Gift Card." + Environment.NewLine + "The time limit for the question is 30 seconds for thinking" + Environment.NewLine + "and 10 seconds to give the 4 answers (which only one of you will do that part)." + Environment.NewLine + "The clock starts when I finish reading the last answer or after Freebie usage." + Environment.NewLine + "You can work together, but once the four answers are in," + Environment.NewLine + "they are locked. Here is your ¥2,000,000 question.";
                        }

                        break;
                    }
                case 3:
                    {
                        // show question8
                        My.MyProject.Forms.Question8.Show();

                        // hide
                        Hide();
                        break;
                    }
            }
        }
    }
}