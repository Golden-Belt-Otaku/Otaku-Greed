using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class Terminator3 : Form
    {
        private int count = 0;
        private int players;
        private int selector = 0;

        public Terminator3()
        {
            InitializeComponent();
        }

        private void Terminator3_Load(object sender, EventArgs e)
        {
            //transfer players
            Player1.Text = Forms.Questions7and8PlayerScreen.Player1.Text;
            Player2.Text = Forms.Questions7and8PlayerScreen.Player2.Text;
            Player3.Text = Forms.Questions7and8PlayerScreen.Player3.Text;
            Player4.Text = Forms.Questions7and8PlayerScreen.Player4.Text;
            Player5.Text = Forms.Questions7and8PlayerScreen.Player5.Text;

            //transfer players data
            players = Forms.Terminator2.players;

            //terminator randomizer
            terminatorRandomizer();

            //terminator chosen
            terminatorchosen();
        }

        public void terminatorRandomizer()
        {
            if (players == 5)
            {
                //play Terminator Selection cue
                Audio.Play(Properties.Resources.Terminator_Cue, AudioPlayMode.WaitToComplete);

                //perform random selection
                Random TerminatorChallenger = new Random();
                selector = TerminatorChallenger.Next(1, 6);
            }
            else
            {
                while (Player2.Text == "" || Player3.Text == "" || Player4.Text == "" || Player5.Text == "")
                {
                    //play Terminator Selection cue
                    Audio.Play(Properties.Resources.Terminator_Cue, AudioPlayMode.WaitToComplete);

                    //perform random selection
                    Random TerminatorChallenger = new Random();
                    selector = TerminatorChallenger.Next(1, 6);

                    //check if player has text
                    bool exitDo = false;
                    switch (selector)
                    {
                        case 1:
                            exitDo = true;
                            break;
                        case 2:
                            if (Player2.Text != "")
                            {
                                exitDo = true;
                            }
                            break;
                        case 3:
                            if (Player3.Text != "")
                            {
                                exitDo = true;
                            }
                            break;
                        case 4:
                            if (Player4.Text != "")
                            {
                                exitDo = true;
                            }
                            break;
                        case 5:
                            if (Player5.Text != "")
                            {
                                exitDo = true;
                            }
                            break;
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
            //change background of selected player
            switch (selector)
            {
                case 1:
                    Player1.BackColor = Color.Orange;
                    Forms.Questions5and6PlayerScreen.Player1.BackColor = Player1.BackColor;

                    //play Terminator Theme cue
                    Audio.Play(Properties.Resources.Terminator_Theme, AudioPlayMode.Background);

                    //script change
                    if (selector == Forms.Terminator1.selector && players < 5)
                    {
                        Script.Text = Player1.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                    }
                    else
                    {
                        Script.Text = Player1.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                    }
                    break;
                case 2:
                    Player2.BackColor = Color.Orange;
                    Forms.Questions5and6PlayerScreen.Player2.BackColor = Player2.BackColor;

                    //play Terminator Theme cue
                    Audio.Play(Properties.Resources.Terminator_Theme, AudioPlayMode.Background);

                    //script change
                    if (selector == Forms.Terminator1.selector && players < 5)
                    {
                        Script.Text = Player2.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                    }
                    else
                    {
                        Script.Text = Player2.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                    }
                    break;
                case 3:
                    Player3.BackColor = Color.Orange;
                    Forms.Questions5and6PlayerScreen.Player3.BackColor = Player3.BackColor;

                    //play Terminator Theme cue
                    Audio.Play(Properties.Resources.Terminator_Theme, AudioPlayMode.Background);

                    //script change
                    if (selector == Forms.Terminator1.selector && players < 5)
                    {
                        Script.Text = Player3.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                    }
                    else
                    {
                        Script.Text = Player3.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                    }
                    break;
                case 4:
                    Player4.BackColor = Color.Orange;
                    Forms.Questions5and6PlayerScreen.Player4.BackColor = Player4.BackColor;

                    //play Terminator Theme cue
                    Audio.Play(Properties.Resources.Terminator_Theme, AudioPlayMode.Background);

                    //script change
                    if (selector == Forms.Terminator1.selector && players < 5)
                    {
                        Script.Text = Player4.Text + ", the Terminator has chosen you again." + Environment.NewLine + "Now, you can get one bonus, but do you still want to call someone" + Environment.NewLine + "out? That player will get ¥10,000 win or loose.";
                    }
                    else
                    {
                        Script.Text = Player4.Text + ", the Terminator has chosen you." + Environment.NewLine + "Now, here's the question, do you want to call someone" + Environment.NewLine + "out for ¥10,000 win or loose.";
                    }
                    break;
                case 5:
                    Player5.BackColor = Color.Orange;
                    Forms.Questions5and6PlayerScreen.Player5.BackColor = Player5.BackColor;

                    //play Terminator Theme cue
                    Audio.Play(Properties.Resources.Terminator_Theme, AudioPlayMode.Background);

                    //script change
                    if (selector == Forms.Terminator1.selector && players < 5)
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

        private void MasterButton_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            //select case the count
            switch (count)
            {
                case 1:
                    //set count to second to last number
                    count = 3;

                    //set script
                    Script.Text = "Okay. We'll keep it as is. For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";

                    //set button to Question 7
                    MasterButton.Text = "Question 7";
                    break;
                case 2:
                    //set script
                    Script.Text = "Now, here is how this works." + Environment.NewLine + "I'm going to ask an otaku related question" + Environment.NewLine + "that only has two choices. One of which is the correct answer." + Environment.NewLine + "If you know the answer at anytime, buzz in;" + Environment.NewLine + "however, if I did not finish the question," + Environment.NewLine + "you must give me the answer that is on the card." + Environment.NewLine + "The winner may take the loser share" + Environment.NewLine + "of the pot and played for ¥400,000 (¥600,000) [¥800,000]." + Environment.NewLine + "The loser may fall to the safety net and may be out of the game.";

                    //disable Master button
                    MasterButton.Enabled = false;

                    //open the buzzers for the two players in the showdown
                    Showdown.Open(Script, selector,
                        new Label[] { Player1, Player2, Player3, Player4, Player5 },
                        new Label[] { Forms.Questions7and8PlayerScreen.Player1, Forms.Questions7and8PlayerScreen.Player2, Forms.Questions7and8PlayerScreen.Player3, Forms.Questions7and8PlayerScreen.Player4, Forms.Questions7and8PlayerScreen.Player5 });
                    break;
                case 4:
                    //Question 7
                    Forms.Question7.Show();

                    //close terminators
                    Forms.Terminator1.Close();
                    Forms.Terminator2.Close();
                    Close();
                    break;
            }
        }

        private void Player1_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    Player1.BackColor = Color.Orange;
                    Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                    //script detail
                    Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question.";

                    //button Rules
                    MasterButton.Text = "Rules";
                    break;
                case 3:
                    //close the buzzers
                    Showdown.Close();

                    //take one from players
                    players -= 1;

                    if (Player2.BackColor == Color.Orange)
                    {
                        //reset player2 backcolor
                        Player2.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                        //transfer player2 text to player 1
                        Player1.Text = Player2.Text;
                        Forms.Questions7and8PlayerScreen.Player1.Text = Player1.Text;

                        //hide Player2
                        Player2.Text = "";
                        Forms.Questions7and8PlayerScreen.Player2.Text = Player2.Text;
                    }
                    else if (Player3.BackColor == Color.Orange)
                    {
                        //reset player3 backcolor
                        Player3.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                        //transfer player3 text to player 1
                        Player1.Text = Player3.Text;
                        Forms.Questions7and8PlayerScreen.Player1.Text = Player1.Text;

                        //hide Player3
                        Player3.Text = "";
                        Forms.Questions7and8PlayerScreen.Player3.Text = Player3.Text;
                    }
                    else if (Player4.BackColor == Color.Orange)
                    {
                        //reset player4 backcolor
                        Player4.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                        //transfer player4 text to player 1
                        Player1.Text = Player4.Text;
                        Forms.Questions7and8PlayerScreen.Player1.Text = Player1.Text;

                        //hide Player4
                        Player4.Text = "";
                        Forms.Questions7and8PlayerScreen.Player4.Text = Player4.Text;
                    }
                    else
                    {
                        //reset player5 backcolor
                        Player5.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor;

                        //transfer player5 text to player 1
                        Player1.Text = Player5.Text;
                        Forms.Questions7and8PlayerScreen.Player1.Text = Player1.Text;

                        //hide Player5
                        Player5.Text = "";
                        Forms.Questions7and8PlayerScreen.Player5.Text = Player5.Text;
                    }

                    //reset player1 backcolor
                    Player1.BackColor = DefaultBackColor;
                    Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                    //stop terminator music and play background music
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                    //script
                    if (players == 4)
                    {
                        Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                    }
                    else
                    {
                        Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                    }

                    //set button to Question 7 and enable it
                    MasterButton.Text = "Question 7";
                    MasterButton.Enabled = true;
                    break;
            }
        }

        private void Player2_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    Player2.BackColor = Color.Orange;
                    Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                    //script detail
                    Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question.";

                    //button Rules
                    MasterButton.Text = "Rules";
                    break;
                case 3:
                    //close the buzzers
                    Showdown.Close();

                    //take one from players
                    players -= 1;

                    //hide Player2
                    Player2.Text = "";
                    Forms.Questions7and8PlayerScreen.Player2.Text = Player2.Text;

                    //reset player2 backcolor
                    Player2.BackColor = DefaultBackColor;
                    Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                    //stop terminator music and play background music
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                    if (Player1.BackColor == Color.Orange)
                    {
                        //reset player1 backcolor
                        Player1.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                        //script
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
                        //reset player3 backcolor
                        Player3.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                        //script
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
                        //reset player4 backcolor
                        Player4.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                        //script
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
                        //reset player5 backcolor
                        Player5.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor;

                        //script
                        if (players == 4)
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                        else
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                    }

                    //set button to Question 7 and enable it
                    MasterButton.Text = "Question 7";
                    MasterButton.Enabled = true;
                    break;
            }
        }

        private void Player3_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    Player3.BackColor = Color.Orange;
                    Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                    //script detail
                    Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question.";

                    //button Rules
                    MasterButton.Text = "Rules";
                    break;
                case 3:
                    //close the buzzers
                    Showdown.Close();

                    //take one from players
                    players -= 1;

                    //hide Player3
                    Player3.Text = "";
                    Forms.Questions7and8PlayerScreen.Player3.Text = Player3.Text;

                    //reset player1 backcolor
                    Player3.BackColor = DefaultBackColor;
                    Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                    //stop terminator music and play background music
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                    if (Player1.BackColor == Color.Orange)
                    {
                        //reset player1 backcolor
                        Player1.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                        //script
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
                        //reset player2 backcolor
                        Player2.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                        //script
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
                        //reset player4 backcolor
                        Player4.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                        //script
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
                        //reset player5 backcolor
                        Player5.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor;

                        //script
                        if (players == 4)
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                        else
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                    }

                    //set button to Question 7 and enable it
                    MasterButton.Text = "Question 7";
                    MasterButton.Enabled = true;
                    break;
            }
        }

        private void Player4_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    Player4.BackColor = Color.Orange;
                    Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                    //script detail
                    Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question.";

                    //button Rules
                    MasterButton.Text = "Rules";
                    break;
                case 3:
                    //close the buzzers
                    Showdown.Close();

                    //take one from players
                    players -= 1;

                    //hide Player4
                    Player4.Text = "";
                    Forms.Questions7and8PlayerScreen.Player4.Text = Player4.Text;

                    //reset player4 backcolor
                    Player4.BackColor = DefaultBackColor;
                    Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                    //stop terminator music and play background music
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                    if (Player1.BackColor == Color.Orange)
                    {
                        //reset player1 backcolor
                        Player1.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                        //script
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
                        //reset player2 backcolor
                        Player2.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                        //script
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
                        //reset player3 backcolor
                        Player3.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                        //script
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
                        //reset player5 backcolor
                        Player5.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player2.BackColor = Player5.BackColor;

                        //script
                        if (players == 4)
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                        else
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                    }

                    //set button to Question 7 and enable it
                    MasterButton.Text = "Question 7";
                    MasterButton.Enabled = true;
                    break;
            }
        }

        private void Player5_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    Player5.BackColor = Color.Orange;
                    Forms.Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor;

                    //script detail
                    Script.Text = "Okay, please let me give you the buzz controlers that you may be using in this question.";

                    //button Rules
                    MasterButton.Text = "Rules";
                    break;
                case 3:
                    //close the buzzers
                    Showdown.Close();

                    //take one from players
                    players -= 1;

                    //hide Player5
                    Player5.Text = "";
                    Forms.Questions7and8PlayerScreen.Player5.Text = Player5.Text;

                    //reset player5 backcolor
                    Player5.BackColor = DefaultBackColor;
                    Forms.Questions7and8PlayerScreen.Player5.BackColor = Player5.BackColor;

                    //stop terminator music and play background music
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                    if (Player1.BackColor == Color.Orange)
                    {
                        //reset player1 backcolor
                        Player1.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player1.BackColor = Player1.BackColor;

                        //script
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
                        //reset player2 backcolor
                        Player2.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player2.BackColor = Player2.BackColor;

                        //script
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
                        //reset player3 backcolor
                        Player3.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player3.BackColor = Player3.BackColor;

                        //script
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
                        //reset player4 backcolor
                        Player4.BackColor = DefaultBackColor;
                        Forms.Questions7and8PlayerScreen.Player4.BackColor = Player4.BackColor;

                        //script
                        if (players == 4)
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "Now" + Player1.Text + ", since there are four players, you may need to help fill in the answers." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                        else
                        {
                            Script.Text = "Wow, that was a good showdown." + Environment.NewLine + "For the ¥1,000,000 question, you have 240 seconds " + Environment.NewLine + "to give me your four answers." + Environment.NewLine + "Here is the ¥1,000,000 question.";
                        }
                    }

                    //set button to question 7 and enable it
                    MasterButton.Text = "Question 7";
                    MasterButton.Enabled = true;
                    break;
            }
        }
    }
}
