using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class Question5 : Form
    {
        private string[] answers = new string[5];
        private string[] answerChoice = new string[5];
        private int seconds = 120;
        private int count = 0;
        private int answerCount = 0;
        internal int freebieUsed = 0;

        public Question5()
        {
            InitializeComponent();
        }

        private void Question5_Load(object sender, EventArgs e)
        {
            //transfer players
            Player1.Text = Forms.Questions5and6PlayerScreen.Player1.Text;
            Player2.Text = Forms.Questions5and6PlayerScreen.Player2.Text;
            Player3.Text = Forms.Questions5and6PlayerScreen.Player3.Text;
            Player4.Text = Forms.Questions5and6PlayerScreen.Player4.Text;
            Player5.Text = Forms.Questions5and6PlayerScreen.Player5.Text;

            //play question 5 music
            Audio.Stop();
            Audio.Play(Properties.Resources.Questions_5_and_8_Think_Cue, AudioPlayMode.BackgroundLoop);

            //Load Data
            QuestionText1.Text = "";
            QuestionText2.Text = "";
            QuestionText3.Text = "";
            Choice1.Text = "";
            Choice2.Text = "";
            Choice3.Text = "";
            Choice4.Text = "";
            Choice5.Text = "";
            Choice6.Text = "";
            answers[0] = "";
            answers[1] = "";
            answers[2] = "";
            answers[3] = "";
            answerChoice[0] = "";
            answerChoice[1] = "";
            answerChoice[2] = "";
            answerChoice[3] = "";
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    //transfer data to Questions5and6PlayerScreen.QuestionText
                    Forms.Questions5and6PlayerScreen.QuestionText1.Text = QuestionText1.Text;
                    Forms.Questions5and6PlayerScreen.QuestionText2.Text = QuestionText2.Text;
                    Forms.Questions5and6PlayerScreen.QuestionText3.Text = QuestionText3.Text;

                    //show question
                    QuestionText1.Visible = true;
                    Forms.Questions5and6PlayerScreen.QuestionText1.Visible = true;
                    QuestionText2.Visible = true;
                    Forms.Questions5and6PlayerScreen.QuestionText2.Visible = true;
                    QuestionText3.Visible = true;
                    Forms.Questions5and6PlayerScreen.QuestionText3.Visible = true;

                    //Change to Show Choice 1 on MasterButton
                    MasterButton.Text = "Show Choice 1";
                    break;
                case 2:
                    //transfer choice1 to Questions5and6PlayerScreen.Choice1
                    Forms.Questions5and6PlayerScreen.Choice1.Text = Choice1.Text;

                    //show choice 1
                    Choice1.Visible = true;
                    Forms.Questions5and6PlayerScreen.Choice1.Visible = true;

                    //Change to Show Choice 2 on MasterButton
                    MasterButton.Text = "Show Choice 2";
                    break;
                case 3:
                    //transfer choice2 to Questions5and6PlayerScreen.Choice2
                    Forms.Questions5and6PlayerScreen.Choice2.Text = Choice2.Text;

                    //show choice 2
                    Choice2.Visible = true;
                    Forms.Questions5and6PlayerScreen.Choice2.Visible = true;

                    //Change to Show Choice 3 on MasterButton
                    MasterButton.Text = "Show Choice 3";
                    break;
                case 4:
                    //transfer choice3 to Questions5and6PlayerScreen.Choice3
                    Forms.Questions5and6PlayerScreen.Choice3.Text = Choice3.Text;

                    //show choice 3
                    Choice3.Visible = true;
                    Forms.Questions5and6PlayerScreen.Choice3.Visible = true;

                    //Change to Show Choice 4 on MasterButton
                    MasterButton.Text = "Show Choice 4";
                    break;
                case 5:
                    //transfer choice4 to Questions5and6PlayerScreen.Choice4
                    Forms.Questions5and6PlayerScreen.Choice4.Text = Choice4.Text;

                    //show choice 4
                    Choice4.Visible = true;
                    Forms.Questions5and6PlayerScreen.Choice4.Visible = true;

                    //Change to Show Choice 5 on MasterButton
                    MasterButton.Text = "Show Choice 5";
                    break;
                case 6:
                    //transfer choice5 to Questions5and6PlayerScreen.Choice5
                    Forms.Questions5and6PlayerScreen.Choice5.Text = Choice5.Text;

                    //show choice 5
                    Choice5.Visible = true;
                    Forms.Questions5and6PlayerScreen.Choice5.Visible = true;

                    //Change to Show Choice 6 on MasterButton
                    MasterButton.Text = "Show Choice 6";
                    break;
                case 7:
                    //transfer choice6 to Questions5and6PlayerScreen.Choice6
                    Forms.Questions5and6PlayerScreen.Choice6.Text = Choice6.Text;

                    //show choice 6
                    Choice6.Visible = true;
                    Forms.Questions5and6PlayerScreen.Choice6.Visible = true;

                    //enable Freebie
                    btnFreebie.Enabled = true;

                    //Change to Start Clock on MasterButton
                    MasterButton.Text = "Start Clock";
                    break;
                case 8:
                    //start QuestionClock
                    QuestionClock.Start();

                    //disable masterbutton
                    MasterButton.Enabled = false;

                    //check if freebie is enabled
                    if (btnFreebie.Enabled == true)
                    {
                        btnFreebie.Enabled = false;
                    }

                    //Change to Show First Correct Answer
                    MasterButton.Text = "Show First Correct Answer";
                    break;
                case 9:
                    if (answerChoice[0] == answers[0] || answerChoice[0] == answers[1] || answerChoice[0] == answers[2] || answerChoice[0] == answers[3])
                    {
                        //perform correct
                        correct();

                        //Change to Show Second Correct Answer
                        MasterButton.Text = "Show Second Correct Answer";
                    }
                    else
                    {
                        //perform incorrect
                        incorrect();

                        //play background music
                        Audio.Stop();
                        Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                        //reveal Correct Answers
                        MasterButton.Text = "Show Correct Answers";

                        //bump count up to 12
                        count = 12;
                    }
                    break;
                case 10:
                    if (answerChoice[1] == answers[0] || answerChoice[1] == answers[1] || answerChoice[1] == answers[2] || answerChoice[1] == answers[3])
                    {
                        //perform correct
                        correct();

                        //Change to Show Third Correct Answer
                        MasterButton.Text = "Show Third Correct Answer";
                    }
                    else
                    {
                        //perform incorrect
                        incorrect();

                        //play background music
                        Audio.Stop();
                        Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                        //reveal Correct Answers
                        MasterButton.Text = "Show Correct Answers";

                        //bump count up to 12
                        count = 12;
                    }
                    break;
                case 11:
                    if (answerChoice[2] == answers[0] || answerChoice[2] == answers[1] || answerChoice[2] == answers[2] || answerChoice[2] == answers[3])
                    {
                        //perform correct
                        correct();

                        //play Final Choice
                        Audio.Stop();
                        Audio.Play(Properties.Resources.Final_Choice, AudioPlayMode.Background);

                        //Change to Show Forth Correct Answer
                        MasterButton.Text = "Show Forth Correct Answer";
                    }
                    else
                    {
                        //perform incorrect
                        incorrect();

                        //play background music
                        Audio.Stop();
                        Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                        //reveal Correct Answers
                        MasterButton.Text = "Show Correct Answers";

                        //bump count up to 12
                        count = 12;
                    }
                    break;
                case 12:
                    if (answerChoice[3] == answers[0] || answerChoice[3] == answers[1] || answerChoice[3] == answers[2] || answerChoice[3] == answers[3])
                    {
                        //perform correct
                        correct();

                        //Change to Show Third Correct Answer
                        MasterButton.Text = "Show Third Correct Answer";
                    }
                    else
                    {
                        //perform incorrect
                        incorrect();

                        //reveal Correct Answers
                        MasterButton.Text = "Show Correct Answers";
                    }

                    //play background music
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);
                    break;
                case 13:
                    if (MasterButton.Text == "200 Won")
                    {
                        //Second YT Break and Fifth Choice
                        Forms.TwoHundrandWon.Show();

                        //hide
                        Hide();
                    }
                    else
                    {
                        //perform correct
                        correct();

                        //Change to Post Script
                        MasterButton.Text = "Post Script";
                    }
                    break;
                case 14:
                    //end the game
                    Environment.Exit(0);
                    break;
            }
        }

        private void Choice1_CheckedChanged(object sender, EventArgs e)
        {
            //change choice1 to Blue
            Choice1.BackColor = Color.Blue;
            Choice1.ForeColor = Color.White;
            Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
            Forms.Questions5and6PlayerScreen.Choice1.ForeColor = Choice1.ForeColor;

            //choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = Choice1.Text;
                    break;
                case 1:
                    answerChoice[1] = Choice1.Text;
                    break;
                case 2:
                    answerChoice[2] = Choice1.Text;
                    break;
                case 3:
                    answerChoice[3] = Choice1.Text;
                    break;
            }

            //add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                //stop QuestionClock
                QuestionClock.Stop();

                //Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice2_CheckedChanged(object sender, EventArgs e)
        {
            //change choice2 to Blue
            Choice2.BackColor = Color.Blue;
            Choice2.ForeColor = Color.White;
            Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
            Forms.Questions5and6PlayerScreen.Choice2.ForeColor = Choice2.ForeColor;

            //choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = Choice2.Text;
                    break;
                case 1:
                    answerChoice[1] = Choice2.Text;
                    break;
                case 2:
                    answerChoice[2] = Choice2.Text;
                    break;
                case 3:
                    answerChoice[3] = Choice2.Text;
                    break;
            }

            //add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                //stop QuestionClock
                QuestionClock.Stop();

                //Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice3_CheckedChanged(object sender, EventArgs e)
        {
            //change Choice3 to Blue
            Choice3.BackColor = Color.Blue;
            Choice3.ForeColor = Color.White;
            Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
            Forms.Questions5and6PlayerScreen.Choice3.ForeColor = Choice3.ForeColor;

            //choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = Choice3.Text;
                    break;
                case 1:
                    answerChoice[1] = Choice3.Text;
                    break;
                case 2:
                    answerChoice[2] = Choice3.Text;
                    break;
                case 3:
                    answerChoice[3] = Choice3.Text;
                    break;
            }

            //add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                //stop QuestionClock
                QuestionClock.Stop();

                //Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice4_CheckedChanged(object sender, EventArgs e)
        {
            //change Choice4 to Blue
            Choice4.BackColor = Color.Blue;
            Choice4.ForeColor = Color.White;
            Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
            Forms.Questions5and6PlayerScreen.Choice4.ForeColor = Choice4.ForeColor;

            //choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = Choice4.Text;
                    break;
                case 1:
                    answerChoice[1] = Choice4.Text;
                    break;
                case 2:
                    answerChoice[2] = Choice4.Text;
                    break;
                case 3:
                    answerChoice[3] = Choice4.Text;
                    break;
            }

            //add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                //stop QuestionClock
                QuestionClock.Stop();

                //Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice5_CheckedChanged(object sender, EventArgs e)
        {
            //change Choice5 to Blue
            Choice5.BackColor = Color.Blue;
            Choice5.ForeColor = Color.White;
            Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
            Forms.Questions5and6PlayerScreen.Choice5.ForeColor = Choice5.ForeColor;

            //choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = Choice5.Text;
                    break;
                case 1:
                    answerChoice[1] = Choice5.Text;
                    break;
                case 2:
                    answerChoice[2] = Choice5.Text;
                    break;
                case 3:
                    answerChoice[3] = Choice5.Text;
                    break;
            }

            //add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                //stop QuestionClock
                QuestionClock.Stop();

                //Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice6_CheckedChanged(object sender, EventArgs e)
        {
            //change Choice6 to Blue
            Choice6.BackColor = Color.Blue;
            Choice6.ForeColor = Color.White;
            Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
            Forms.Questions5and6PlayerScreen.Choice6.ForeColor = Choice6.ForeColor;

            //choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = Choice6.Text;
                    break;
                case 1:
                    answerChoice[1] = Choice6.Text;
                    break;
                case 2:
                    answerChoice[2] = Choice6.Text;
                    break;
                case 3:
                    answerChoice[3] = Choice6.Text;
                    break;
            }

            //add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                //stop QuestionClock
                QuestionClock.Stop();

                //Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void QuestionClock_Tick(object sender, EventArgs e)
        {
            if (seconds > 0)
            {
                //take away one from Seconds
                seconds -= 1;

                //transfer to QuestionTime
                Clock.Text = Convert.ToString(seconds);
                Forms.Questions5and6PlayerScreen.Clock.Text = Clock.Text;
            }
            else
            {
                //stop QuestionClock
                QuestionClock.Stop();

                //Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        public void correct()
        {
            switch (count)
            {
                case 9:
                    if (answerChoice[0] == Choice1.Text)
                    {
                        //turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[0] == Choice2.Text)
                    {
                        //turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[0] == Choice3.Text)
                    {
                        //turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[0] == Choice4.Text)
                    {
                        //turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[0] == Choice5.Text)
                    {
                        //turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[0] == Choice6.Text)
                    {
                        //turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
                case 10:
                    if (answerChoice[1] == Choice1.Text)
                    {
                        //turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[1] == Choice2.Text)
                    {
                        //turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[1] == Choice3.Text)
                    {
                        //turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[1] == Choice4.Text)
                    {
                        //turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[1] == Choice5.Text)
                    {
                        //turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[1] == Choice6.Text)
                    {
                        //turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
                case 11:
                    if (answerChoice[2] == Choice1.Text)
                    {
                        //turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[2] == Choice2.Text)
                    {
                        //turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[2] == Choice3.Text)
                    {
                        //turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[2] == Choice4.Text)
                    {
                        //turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[2] == Choice5.Text)
                    {
                        //turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[2] == Choice6.Text)
                    {
                        //turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
                case 12:
                    if (answerChoice[3] == Choice1.Text)
                    {
                        //turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[3] == Choice2.Text)
                    {
                        //turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[3] == Choice3.Text)
                    {
                        //turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[3] == Choice4.Text)
                    {
                        //turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[3] == Choice5.Text)
                    {
                        //turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[3] == Choice6.Text)
                    {
                        //turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
                case 13:
                    if (answerChoice[0] == Choice1.Text)
                    {
                        //turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[0] == Choice2.Text)
                    {
                        //turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[0] == Choice3.Text)
                    {
                        //turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[0] == Choice4.Text)
                    {
                        //turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[0] == Choice5.Text)
                    {
                        //turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[0] == Choice6.Text)
                    {
                        //turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
                default:
                    if (answers[1] == Choice1.Text)
                    {
                        //turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answers[1] == Choice2.Text)
                    {
                        //turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answers[1] == Choice3.Text)
                    {
                        //turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answers[1] == Choice4.Text)
                    {
                        //turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answers[1] == Choice5.Text)
                    {
                        //turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answers[1] == Choice6.Text)
                    {
                        //turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }

                    if (answers[2] == Choice1.Text)
                    {
                        //turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answers[2] == Choice2.Text)
                    {
                        //turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answers[2] == Choice3.Text)
                    {
                        //turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answers[2] == Choice4.Text)
                    {
                        //turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answers[2] == Choice5.Text)
                    {
                        //turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answers[2] == Choice6.Text)
                    {
                        //turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }

                    if (answers[3] == Choice1.Text)
                    {
                        //turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answers[3] == Choice2.Text)
                    {
                        //turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answers[3] == Choice3.Text)
                    {
                        //turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answers[3] == Choice4.Text)
                    {
                        //turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answers[3] == Choice5.Text)
                    {
                        //turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answers[3] == Choice6.Text)
                    {
                        //turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
            }
        }

        public void incorrect()
        {
            switch (count)
            {
                case 9:
                    if (answerChoice[0] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[0] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[0] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[0] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[0] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[0] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }

                    if (answerChoice[1] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[1] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[1] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[1] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[1] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[1] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }

                    if (answerChoice[2] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[2] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[2] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[2] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[2] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[2] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }

                    if (answerChoice[3] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[3] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[3] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[3] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[3] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[3] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
                case 10:
                    if (answerChoice[1] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[1] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[1] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[1] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[1] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[1] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }

                    if (answerChoice[2] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[2] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[2] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[2] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[2] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[2] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }

                    if (answerChoice[3] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[3] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[3] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[3] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[3] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[3] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
                case 11:
                    if (answerChoice[2] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[2] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[2] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[2] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[2] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[2] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }

                    if (answerChoice[3] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[3] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[3] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[3] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[3] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[3] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
                case 12:
                    if (answerChoice[3] == Choice1.Text)
                    {
                        //turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answerChoice[3] == Choice2.Text)
                    {
                        //turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answerChoice[3] == Choice3.Text)
                    {
                        //turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answerChoice[3] == Choice4.Text)
                    {
                        //turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answerChoice[3] == Choice5.Text)
                    {
                        //turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answerChoice[3] == Choice6.Text)
                    {
                        //turn choice6 to red
                        Choice6.BackColor = Color.Red;
                        Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    break;
            }
        }

        private void btnFreebie_Click(object sender, EventArgs e)
        {
            //add one to freebie used
            freebieUsed += 1;

            int wrongAnswerSelector = 0;
            Random computer = new Random();

            while (!(wrongAnswerSelector != Convert.ToDouble(answers[0]) & wrongAnswerSelector != Convert.ToDouble(answers[1]) & wrongAnswerSelector != Convert.ToDouble(answers[2]) & wrongAnswerSelector != Convert.ToDouble(answers[3])))
            {
                wrongAnswerSelector = computer.Next(1, 7);
            }

            switch (wrongAnswerSelector)
            {
                case 1:
                    //hide Choice1
                    Choice1.Visible = false;
                    Forms.Questions5and6PlayerScreen.Choice1.Visible = false;
                    break;
                case 2:
                    //hide Choice2
                    Choice2.Visible = false;
                    Forms.Questions5and6PlayerScreen.Choice2.Visible = false;
                    break;
                case 3:
                    //hide Choice3
                    Choice3.Visible = false;
                    Forms.Questions5and6PlayerScreen.Choice3.Visible = false;
                    break;
                case 4:
                    //hide Choice4
                    Choice4.Visible = false;
                    Forms.Questions5and6PlayerScreen.Choice4.Visible = false;
                    break;
                case 5:
                    //hide Choice5
                    Choice5.Visible = false;
                    Forms.Questions5and6PlayerScreen.Choice5.Visible = false;
                    break;
                case 6:
                    //hide Choice6
                    Choice6.Visible = false;
                    Forms.Questions5and6PlayerScreen.Choice6.Visible = false;
                    break;
            }

            //disable freebie button
            btnFreebie.Enabled = false;
        }
    }
}
