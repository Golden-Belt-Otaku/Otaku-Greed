using System;
using System.Drawing;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    public partial class MainRules
    {
        private int count; // declare count as integer

        public MainRules()
        {
            InitializeComponent();
        }

        private void MainRules_Load(object sender, EventArgs e)
        {
            // transfer Player info
            Player1.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player5.Text;

            // play background music
            System.Media.SoundPlayer player = new System.Media.SoundPlayer(Resources.Background_Music);
            player.PlayLooping();

            // hide Right To Stay
            My.MyProject.Forms.RightToStay.Hide();
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        // show moneytree
                        Money1.Visible = true;
                        Money2.Visible = true;
                        Money3.Visible = true;
                        Money4.Visible = true;
                        Money5.Visible = true;
                        Money6.Visible = true;
                        Money7.Visible = true;
                        Money8.Visible = true;

                        Script.Text = "The Tower of Greed starts off at ¥25,000," + Environment.NewLine + "which turns into a $10 Crunchyroll Gift Card for each member.";
                        break;
                    }
                case 2:
                    {
                        // Money1 to Green
                        Money1.BackColor = Color.Green;
                        Money1.ForeColor = Color.White;
                        break;
                    }
                case 3:
                    {
                        // Money2 to Green
                        Money2.BackColor = Color.Green;
                        Money2.ForeColor = Color.White;

                        Script.Text = "Then, it goes by ¥25,000 increments" + Environment.NewLine + "increments to ¥100,000 and $20 Crunchyroll Gift Card" + Environment.NewLine + "which is the first of two safe havens in Otaku Greed.";
                        break;
                    }
                case 4:
                    {
                        // Money3 to Green
                        Money3.BackColor = Color.Green;
                        Money3.ForeColor = Color.White;
                        break;
                    }
                case 5:
                    {
                        // Money4 to Green
                        Money4.BackColor = Color.Green;
                        Money4.ForeColor = Color.White;

                        Script.Text = "I will talk about the safe havens later in the game. Then, the value doubles to ...";
                        break;
                    }
                case 6:
                    {
                        // Money5 to Green
                        Money5.BackColor = Color.Green;
                        Money5.ForeColor = Color.White;

                        Script.Text = "... ¥200,000 which results in a $25 Crunchyroll Gift Card" + Environment.NewLine + "for each surviving member. Then, the value goes to ...";
                        break;
                    }
                case 7:
                    {
                        // Money6 to Green
                        Money6.BackColor = Color.Green;
                        Money6.ForeColor = Color.White;

                        Script.Text = "... ¥500,000 which results in a $30 Crunchyroll Gift Card" + Environment.NewLine + "for each surviving member which is the final" + Environment.NewLine + "of the two safe havens in Otaku Greed. The value doubles to ...";
                        break;
                    }
                case 8:
                    {
                        // Money7 to Green
                        Money7.BackColor = Color.Green;
                        Money7.ForeColor = Color.White;

                        Script.Text = "... ¥1,000,000 which results in a $35 Crunchyroll Gift Card" + Environment.NewLine + " for each surviving member. The value for both the question doubles to ...";
                        break;
                    }
                case 9:
                    {
                        // Money8 to Gold
                        Money8.BackColor = Color.Gold;
                        Money8.ForeColor = Color.White;

                        Script.Text = "... ¥2,000,000 and a $50 Crunchyroll Gift Card respectively for each surviving member. Any team that misses a question in the first" + Environment.NewLine +"four questions will only lose their Gift Cards, the DVD is not at risk.";
                        break;
                    }
                case 10:
                    {
                        // reset MoneyTree
                        Money1.BackColor = DefaultBackColor;
                        Money2.BackColor = DefaultBackColor;
                        Money3.BackColor = DefaultBackColor;
                        Money4.BackColor = DefaultBackColor;
                        Money5.BackColor = DefaultBackColor;
                        Money6.BackColor = DefaultBackColor;
                        Money7.BackColor = DefaultBackColor;
                        Money8.BackColor = DefaultBackColor;
                        Money1.ForeColor = DefaultForeColor;
                        Money2.ForeColor = DefaultForeColor;
                        Money3.ForeColor = DefaultForeColor;
                        Money4.ForeColor = DefaultForeColor;
                        Money5.ForeColor = DefaultForeColor;
                        Money6.ForeColor = DefaultForeColor;
                        Money7.ForeColor = DefaultForeColor;
                        Money8.ForeColor = DefaultForeColor;

                        Script.Text = "Now " + Player1.Text + ", since you were picked number 1 in the Right to Stay Game," + Environment.NewLine + "you are the captain. As captain you have powers that could affect the game" + Environment.NewLine + "to either a better outcome or a not so good outcome. These powers are that you" + Environment.NewLine + "can reject any answer that your teammates give you and replace it with one of your own;";
                        break;
                    }
                case 11:
                    {
                        Script.Text = "... however, your answer is final. You can decide to quit at any time" + Environment.NewLine + "with the money that you have won because only you have the destiny of how far you want" + Environment.NewLine + "to take your team up the Tower of Greed. Each of you start" + Environment.NewLine + "with one share for our scoreboard for our Otaku Greed" + Environment.NewLine + "Special Events that may happen later. One share is one fifth of" + Environment.NewLine + "the question value. Got that.";
                        break;
                    }
                case 12:
                    {
                        Script.Text = "Now, on Otaku Greed, we kick off with big money right away with ¥25,000." + Environment.NewLine + "The ¥25,000 question will be asked to the player that selected number 5" + Environment.NewLine + "in the Right to Stay Game, which is " + Player5.Text + "." + Environment.NewLine + Player5.Text + " welcome to Otaku Greed. Now, if I give you the ¥2,000,000," + Environment.NewLine + "what would you spend it on?";
                        break;
                    }
                case 13:
                    {
                        Script.Text = "For the first two questions, you have 30 seconds to give me your answer." + Environment.NewLine + "The captin has the rest of the time with a minimum of 15 seconds to accept or reject." + Environment.NewLine + "Here is your ¥25,000 question.";
                        break;
                    }
                case 14:
                    {
                        // open Question 1
                        My.MyProject.Forms.Question1.Show();
                        break;
                    }
            }
        }
    }
}