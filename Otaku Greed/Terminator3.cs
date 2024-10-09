using System;
using System.Drawing;
using System.Media;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    public partial class Terminator3
    {
        private int count = 0;
        private int players;
        private int selector = 0;
        private SoundPlayer player;

        public Terminator3()
        {
            InitializeComponent();
        }

        private void Terminator3_Load(object sender, EventArgs e)
        {
            // transfer players
            Player1.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player5.Text;

            // transfer players data
            players = My.MyProject.Forms.Terminator2.players;

            // terminator randomizer
            terminatorRandomizer();

            // terminator chosen
            terminatorchosen();
        }
        public void terminatorRandomizer()
        {
            if (players == 5)
            {
                // play Terminator Selection cue
                player = new SoundPlayer(Resources.Terminator_Cue);
                player.PlaySync();

                // perform random selection
                var TerminatorChallenger = new Random();
                selector = TerminatorChallenger.Next(1, 6);
            }
            else
            {
                while (string.IsNullOrEmpty(Player2.Text) | string.IsNullOrEmpty(Player3.Text) | string.IsNullOrEmpty(Player4.Text) | string.IsNullOrEmpty(Player5.Text))
                {
                    // play Terminator Selection cue
                    player = new SoundPlayer(Resources.Terminator_Cue);
                    player.PlaySync();

                    // perform random selection
                    var TerminatorChallenger = new Random();
                    selector = TerminatorChallenger.Next(1, 6);

                    // check if player has text
                    bool exitDo = false;
                    switch (selector)
                    {
                        case 1:
                            {
                                exitDo = true;
                                break;
                            }
                        case 2:
                            {
                                if (!string.IsNullOrEmpty(Player2.Text))
                                {
                                    exitDo = true;
                                    break;
                                }

                                break;
                            }
                        case 3:
                            {
                                if (!string.IsNullOrEmpty(Player3.Text))
                                {
                                    exitDo = true;
                                    break;
                                }

                                break;
                            }
                        case 4:
                            {
                                if (!string.IsNullOrEmpty(Player4.Text))
                                {
                                    exitDo = true;
                                    break;
                                }

                                break;
                            }
                        case 5:
                            {
                                if (!string.IsNullOrEmpty(Player5.Text))
                                {
                                    exitDo = true;
                                    break;
                                }

                                break;
                            }
                    }

                    if (exitDo)
                    {
                        break;
                    }
                }
            }
        }

        public void terminatorchosen()
        {
            // change background of selected player
            switch (selector)
            {
                case 1:
                    {
                        Player1.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor;

                        // play Terminator Theme cue
                        player = new SoundPlayer(Resources.Terminator_Theme);
                        player.Play();

                        // script change
                        if (selector == My.MyProject.Forms.Terminator1.selector & players < 5)
                        {
                            Script.Text = Player1.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                        }
                        else
                        {
                            Script.Text = Player1.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                        }

                        break;
                    }
                case 2:
                    {
                        Player2.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor;

                        // play Terminator Theme cue
                        player = new SoundPlayer(Resources.Terminator_Theme);
                        player.Play();

                        // script change
                        if (selector == My.MyProject.Forms.Terminator1.selector & players < 5)
                        {
                            Script.Text = Player2.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                        }
                        else
                        {
                            Script.Text = Player2.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                        }

                        break;
                    }
                case 3:
                    {
                        Player3.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor;

                        // play Terminator Theme cue
                        player = new SoundPlayer(Resources.Terminator_Theme);
                        player.Play();

                        // script change
                        if (selector == My.MyProject.Forms.Terminator1.selector & players < 5)
                        {
                            Script.Text = Player3.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                        }
                        else
                        {
                            Script.Text = Player3.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                        }

                        break;
                    }
                case 4:
                    {
                        Player4.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor;

                        // play Terminator Theme cue
                        player = new SoundPlayer(Resources.Terminator_Theme);
                        player.Play();

                        // script change
                        if (selector == My.MyProject.Forms.Terminator1.selector & players < 5)
                        {
                            Script.Text = Player4.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                        }
                        else
                        {
                            Script.Text = Player4.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                        }

                        break;
                    }
                case 5:
                    {
                        Player5.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Player5.BackColor = Player5.BackColor;

                        // play Terminator Theme cue
                        player = new SoundPlayer(Resources.Terminator_Theme);
                        player.Play();

                        // script change
                        if (selector == My.MyProject.Forms.Terminator1.selector & players < 5)
                        {
                            Script.Text = Player5.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                        }
                        else
                        {
                            Script.Text = Player5.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                        }

                        break;
                    }
            }
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            // select case the count
            switch (count)
            {
                case 1:
                    {
                        // set count to second to last number
                        count = 3;

                        // set script
                        Script.Text = "Okay. We'll keep it as is. For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";

                        // set button to Question 7
                        MasterButton.Text = "Question 7";
                        break;
                    }
                case 2:
                    {
                        // set script
                        Script.Text = "Now, here is how this works." + Environment.NewLine + "I'm going to ask an otaku related question" + Environment.NewLine + "that only has two choices. One of which is the correct answer." + Environment.NewLine + "If you know the answer at anytime, buzz in;" + Environment.NewLine + "however, if I did not finish the question," + Environment.NewLine + "you must give me the answer that is on the card." + Environment.NewLine + "The winner may take the loser share" + Environment.NewLine + "of the pot and played for ¥400,000 (¥600,000) [¥800,000]." + Environment.NewLine + "The loser will leave with a $15 Crunchyroll Gift Card and will be out of the game.";

                        // disable Master button
                        MasterButton.Enabled = false;
                        break;
                    }
                case 4:
                    {
                        // Question 7
                        My.MyProject.Forms.Question7.Show();

                        // close terminators
                        My.MyProject.Forms.Terminator1.Close();
                        My.MyProject.Forms.Terminator2.Close();
                        Close();
                        break;
                    }
            }
        }

        private void Player1_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        Player1.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                        // script detail
                        Script.Text = "Okay, please let me give you the buzz controllers that you may be using in this question.";

                        // button Rules
                        MasterButton.Text = "Rules";
                        break;
                    }
                case 3:
                    {
                        // take one from players
                        players -= 1;

                        if (Player2.BackColor == Color.Orange)
                        {
                            // reset player2 backcolor
                            Player2.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                            // transfer player2 text to player 1
                            Player1.Text = Player2.Text;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.Text = Player1.Text;

                            // hide Player2
                            Player2.Text = "";
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.Text = Player2.Text;
                        }
                        else if (Player3.BackColor == Color.Orange)
                        {
                            // reset player3 backcolor
                            Player3.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                            // transfer player3 text to player 1
                            Player1.Text = Player3.Text;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.Text = Player1.Text;

                            // hide Player3
                            Player3.Text = "";
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player3.Text = Player3.Text;
                        }
                        else if (Player4.BackColor == Color.Orange)
                        {
                            // reset player4 backcolor
                            Player4.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                            // transfer player4 text to player 1
                            Player1.Text = Player4.Text;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.Text = Player1.Text;

                            // hide Player4
                            Player4.Text = "";
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player4.Text = Player4.Text;
                        }
                        else
                        {
                            // reset player5 backcolor
                            Player5.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor;

                            // transfer player5 text to player 1
                            Player1.Text = Player5.Text;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.Text = Player1.Text;

                            // hide Player5
                            Player5.Text = "";
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player5.Text = Player5.Text;
                        }

                        // reset player1 backcolor
                        Player1.BackColor = DefaultBackColor;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                        // stop terminator music and play background music
                        // stop terminator music and play background music
                        player.Stop();
                        player = new SoundPlayer(Resources.Background_Music);
                        player.Play();

                        // script
                        if (players == 4)
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                        else
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }

                        // set button to Question 7 and enable it
                        MasterButton.Text = "Question 7";
                        MasterButton.Enabled = true;
                        break;
                    }
            }
        }

        private void Player2_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        Player2.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                        // script detail
                        Script.Text = "Okay, please let me give you the buzz controllers that you may be using in this question.";

                        // button Rules
                        MasterButton.Text = "Rules";
                        break;
                    }
                case 3:
                    {
                        // take one from players
                        players -= 1;

                        // hide Player2
                        Player2.Text = "";
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player2.Text = Player2.Text;

                        // reset player2 backcolor
                        Player2.BackColor = DefaultBackColor;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                        // stop terminator music and play background music
                        // stop terminator music and play background music
                        player.Stop();
                        player = new SoundPlayer(Resources.Background_Music);
                        player.Play();

                        if (Player1.BackColor == Color.Orange)
                        {
                            // reset player1 backcolor
                            Player1.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else if (Player3.BackColor == Color.Orange)
                        {
                            // reset player3 backcolor
                            Player3.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else if (Player4.BackColor == Color.Orange)
                        {
                            // reset player4 backcolor
                            Player4.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else
                        {
                            // reset player5 backcolor
                            Player5.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }

                        // set button to Question 7 and enable it
                        MasterButton.Text = "Question 7";
                        MasterButton.Enabled = true;
                        break;
                    }
            }
        }

        private void Player3_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        Player3.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                        // script detail
                        Script.Text = "Okay, please let me give you the buzz controllers that you may be using in this question.";

                        // button Rules
                        MasterButton.Text = "Rules";
                        break;
                    }
                case 3:
                    {
                        // take one from players
                        players -= 1;

                        // hide Player3
                        Player3.Text = "";
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player3.Text = Player3.Text;

                        // reset player1 backcolor
                        Player3.BackColor = DefaultBackColor;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                        // stop terminator music and play background music
                        // stop terminator music and play background music
                        player.Stop();
                        player = new SoundPlayer(Resources.Background_Music);
                        player.Play();

                        if (Player1.BackColor == Color.Orange)
                        {
                            // reset player1 backcolor
                            Player1.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else if (Player2.BackColor == Color.Orange)
                        {
                            // reset player2 backcolor
                            Player2.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else if (Player4.BackColor == Color.Orange)
                        {
                            // reset player4 backcolor
                            Player4.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else
                        {
                            // reset player5 backcolor
                            Player5.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }

                        // set button to Question 7 and enable it
                        MasterButton.Text = "Question 7";
                        MasterButton.Enabled = true;
                        break;
                    }
            }
        }

        private void Player4_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        Player4.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                        // script detail
                        Script.Text = "Okay, please let me give you the buzz controllers that you may be using in this question.";

                        // button Rules
                        MasterButton.Text = "Rules";
                        break;
                    }
                case 3:
                    {
                        // take one from players
                        players -= 1;

                        // hide Player4
                        Player4.Text = "";
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player4.Text = Player4.Text;

                        // reset player4 backcolor
                        Player4.BackColor = DefaultBackColor;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                        // stop terminator music and play background music
                        // stop terminator music and play background music
                        player.Stop();
                        player = new SoundPlayer(Resources.Background_Music);
                        player.Play();

                        if (Player1.BackColor == Color.Orange)
                        {
                            // reset player1 backcolor
                            Player1.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else if (Player2.BackColor == Color.Orange)
                        {
                            // reset player2 backcolor
                            Player2.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else if (Player3.BackColor == Color.Orange)
                        {
                            // reset player3 backcolor
                            Player3.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else
                        {
                            // reset player5 backcolor
                            Player5.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }

                        // set button to Question 7 and enable it
                        MasterButton.Text = "Question 7";
                        MasterButton.Enabled = true;
                        break;
                    }
            }
        }

        private void Player5_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        Player5.BackColor = Color.Orange;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor;

                        // script detail
                        Script.Text = "Okay, please let me give you the buzz controllers that you may be using in this question.";

                        // button Rules
                        MasterButton.Text = "Rules";
                        break;
                    }
                case 3:
                    {
                        // take one from players
                        players -= 1;

                        // hide Player5
                        Player5.Text = "";
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player5.Text = Player5.Text;

                        // reset player5 backcolor
                        Player5.BackColor = DefaultBackColor;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor;

                        // stop terminator music and play background music
                        // stop terminator music and play background music
                        player.Stop();
                        player = new SoundPlayer(Resources.Background_Music);
                        player.Play();

                        if (Player1.BackColor == Color.Orange)
                        {
                            // reset player1 backcolor
                            Player1.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else if (Player2.BackColor == Color.Orange)
                        {
                            // reset player2 backcolor
                            Player2.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else if (Player3.BackColor == Color.Orange)
                        {
                            // reset player3 backcolor
                            Player3.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }
                        else
                        {
                            // reset player4 backcolor
                            Player4.BackColor = DefaultBackColor;
                            My.MyProject.Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                            // script
                            if (players == 4)
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                            else
                            {
                                Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                            }
                        }

                        // set button to question 7 and enable it
                        MasterButton.Text = "Question 7";
                        MasterButton.Enabled = true;
                        break;
                    }
            }
        }
    }
}