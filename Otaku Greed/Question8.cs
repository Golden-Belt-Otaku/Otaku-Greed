using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class Question8 : Form
    {
        private string[] answers = new string[5];
        private int[] answerChoice = new int[5];
        private int[] officialAnswers = new int[5];
        private int seconds = 30;
        private int count = 0;
        private int answerCount = 0;
        internal int freebieUsed;

        public Question8()
        {
            InitializeComponent();
        }

        private void Question8_Load(object sender, EventArgs e)
        {
            // transfer players
            Player1.Text = Forms.Questions7and8PlayerScreen.Player1.Text;
            Player2.Text = Forms.Questions7and8PlayerScreen.Player2.Text;
            Player3.Text = Forms.Questions7and8PlayerScreen.Player3.Text;
            Player4.Text = Forms.Questions7and8PlayerScreen.Player4.Text;
            Player5.Text = Forms.Questions7and8PlayerScreen.Player5.Text;

            // play question 8 music
            Audio.Stop();
            Audio.Play(Properties.Resources.Questions_5_and_8_Think_Cue, AudioPlayMode.Background);

            // Load Data
            GreedQuestion question = GameSetup.Question(8);

            //take the question before off the player screen
            GameSetup.ClearPlayerScreen(
                new[] { Forms.Questions7and8PlayerScreen.QuestionText1, Forms.Questions7and8PlayerScreen.QuestionText2, Forms.Questions7and8PlayerScreen.QuestionText3 },
                new[] { Forms.Questions7and8PlayerScreen.Choice1, Forms.Questions7and8PlayerScreen.Choice2, Forms.Questions7and8PlayerScreen.Choice3, Forms.Questions7and8PlayerScreen.Choice4, Forms.Questions7and8PlayerScreen.Choice5, Forms.Questions7and8PlayerScreen.Choice6, Forms.Questions7and8PlayerScreen.Choice7, Forms.Questions7and8PlayerScreen.Choice8, Forms.Questions7and8PlayerScreen.Choice9 });

            //the question and its choices, from the question file
            GameSetup.ShowOnHost(
                question,
                new[] { QuestionText1, QuestionText2, QuestionText3 },
                new ButtonBase[] { Choice1, Choice2, Choice3, Choice4, Choice5, Choice6, Choice7, Choice8, Choice9 });

            //the thinking clock on the player screen starts where the host's does
            Forms.Questions7and8PlayerScreen.Clock.Text = Clock.Text;

            //the four correct choices: their texts and their numbers
            for (int i = 0; i < 4; i++)
            {
                answers[i] = question.AnswerText(i);
                officialAnswers[i] = question.AnswerNumber(i);
            }

            //nothing is chosen yet
            for (int i = 0; i < 4; i++)
            {
                answerChoice[i] = 0;
            }
        }

        /// <summary>True when a choice (1 for the first one) is one of the four correct choices.</summary>
        private bool IsOfficialAnswer(int choice)
        {
            return choice > 0 && Array.IndexOf(officialAnswers, choice, 0, 4) >= 0;
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    // transfer data to Questions7and8PlayerScreen.QuestionText
                    Forms.Questions7and8PlayerScreen.QuestionText1.Text = QuestionText1.Text;
                    Forms.Questions7and8PlayerScreen.QuestionText2.Text = QuestionText2.Text;
                    Forms.Questions7and8PlayerScreen.QuestionText3.Text = QuestionText3.Text;

                    // show question
                    QuestionText1.Visible = true;
                    Forms.Questions7and8PlayerScreen.QuestionText1.Visible = true;
                    QuestionText2.Visible = true;
                    Forms.Questions7and8PlayerScreen.QuestionText2.Visible = true;
                    QuestionText3.Visible = true;
                    Forms.Questions7and8PlayerScreen.QuestionText3.Visible = true;

                    // Change to Show Choice 1 on MasterButton
                    MasterButton.Text = "Show Choice 1";
                    break;
                case 2:
                    // transfer choice1 to Questions7and8PlayerScreen.Choice1
                    Forms.Questions7and8PlayerScreen.Choice1.Text = Choice1.Text;

                    // show choice 1
                    Choice1.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice1.Visible = true;

                    // Change to Show Choice 2 on MasterButton
                    MasterButton.Text = "Show Choice 2";
                    break;
                case 3:
                    // transfer choice2 to Questions7and8PlayerScreen.Choice2
                    Forms.Questions7and8PlayerScreen.Choice2.Text = Choice2.Text;

                    // show choice 2
                    Choice2.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice2.Visible = true;

                    // Change to Show Choice 3 on MasterButton
                    MasterButton.Text = "Show Choice 3";
                    break;
                case 4:
                    // transfer choice3 to Questions7and8PlayerScreen.Choice3
                    Forms.Questions7and8PlayerScreen.Choice3.Text = Choice3.Text;

                    // show choice 3
                    Choice3.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice3.Visible = true;

                    // Change to Show Choice 4 on MasterButton
                    MasterButton.Text = "Show Choice 4";
                    break;
                case 5:
                    // transfer choice4 to Questions7and8PlayerScreen.Choice4
                    Forms.Questions7and8PlayerScreen.Choice4.Text = Choice4.Text;

                    // show choice 4
                    Choice4.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice4.Visible = true;

                    // Change to Show Choice 5 on MasterButton
                    MasterButton.Text = "Show Choice 5";
                    break;
                case 6:
                    // transfer choice5 to Questions7and8PlayerScreen.QChoice5
                    Forms.Questions7and8PlayerScreen.Choice5.Text = Choice5.Text;

                    // show choice 5
                    Choice5.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice5.Visible = true;

                    // Change to Show Choice 6 on MasterButton
                    MasterButton.Text = "Show Choice 6";
                    break;
                case 7:
                    // transfer choice6 to Questions7and8PlayerScreen.Choice6
                    Forms.Questions7and8PlayerScreen.Choice6.Text = Choice6.Text;

                    // show choice 6
                    Choice6.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice6.Visible = true;

                    // Change to Show Choice 7 on MasterButton
                    MasterButton.Text = "Show Choice 7";
                    break;
                case 8:
                    // transfer choice7 to Questions7and8PlayerScreen.Choice7
                    Forms.Questions7and8PlayerScreen.Choice7.Text = Choice7.Text;

                    // show choice 7
                    Choice7.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice7.Visible = true;

                    // Change to Show Choice 8 on MasterButton
                    MasterButton.Text = "Show Choice 8";
                    break;
                case 9:
                    // transfer choice8 to Questions7and8PlayerScreen.Choice8
                    Forms.Questions7and8PlayerScreen.Choice8.Text = Choice8.Text;

                    // show choice 8
                    Choice8.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice8.Visible = true;

                    // Change to Show Choice 9 on MasterButton
                    MasterButton.Text = "Show Choice 9";
                    break;
                case 10:
                    // transfer choice9 to Questions7and8PlayerScreen.Choice9
                    Forms.Questions7and8PlayerScreen.Choice9.Text = Choice9.Text;

                    // show choice 9
                    Choice9.Visible = true;
                    Forms.Questions7and8PlayerScreen.Choice9.Visible = true;

                    // enable Freebie if not used
                    if (freebieUsed == 1)
                    {
                        btnFreebie.Enabled = false;
                    }
                    else
                    {
                        btnFreebie.Enabled = true;
                    }

                    // Change to Start Clock on MasterButton
                    MasterButton.Text = "Start Thinking Clock";
                    break;
                case 11:
                    if (answerCount >= 4)
                    {
                        // the four answers are in already, so no clock is needed
                        count = 12;
                        MasterButton.Text = "Show First Correct Answer";
                        break;
                    }

                    // start QuestionClock
                    QuestionClock.Start();

                    // disable masterbutton
                    MasterButton.Enabled = false;

                    // Change to Show First Correct Answer
                    MasterButton.Text = "Start Answer Clock";
                    break;
                case 12:
                    if (answerCount >= 4)
                    {
                        // the four answers are in already, so no clock is needed
                        MasterButton.Text = "Show First Correct Answer";
                        break;
                    }

                    // start AnswerClock
                    AnswerClock.Start();

                    // disable masterbutton
                    MasterButton.Enabled = false;

                    // Change to Show First Correct Answer
                    MasterButton.Text = "Show First Correct Answer";
                    break;
                case 13:
                    if (IsOfficialAnswer(answerChoice[0]))
                    {
                        // perform correct
                        correct();

                        // Change to Show Second Correct Answer
                        MasterButton.Text = "Show Second Correct Answer";
                    }
                    else
                    {
                        // perform incorrect
                        incorrect();

                        // play background music
                        Audio.Stop();
                        Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                        // reveal Correct Answers
                        MasterButton.Text = "Show Correct Answers";

                        // bump count up to 16
                        count = 16;
                    }
                    break;
                case 14:
                    if (IsOfficialAnswer(answerChoice[1]))
                    {
                        // perform correct
                        correct();

                        // Change to Show Third Correct Answer
                        MasterButton.Text = "Show Third Correct Answer";
                    }
                    else
                    {
                        // perform incorrect
                        incorrect();

                        // play background music
                        Audio.Stop();
                        Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                        // reveal Correct Answers
                        MasterButton.Text = "Show Correct Answers";

                        // bump count up to 16
                        count = 16;
                    }
                    break;
                case 15:
                    if (IsOfficialAnswer(answerChoice[2]))
                    {
                        // perform correct
                        correct();

                        // play Final Choice
                        Audio.Stop();
                        Audio.Play(Properties.Resources.Final_Choice, AudioPlayMode.Background);

                        // Change to Show Forth Correct Answer
                        MasterButton.Text = "Show Forth Correct Answer";
                    }
                    else
                    {
                        // perform incorrect
                        incorrect();

                        // play background music
                        Audio.Stop();
                        Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);

                        // reveal Correct Answers
                        MasterButton.Text = "Show Correct Answers";

                        // bump count up to 16
                        count = 16;
                    }
                    break;
                case 16:
                    // play tense music for ¥2,000,000
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Final_Choice, AudioPlayMode.WaitToComplete);

                    if (IsOfficialAnswer(answerChoice[3]))
                    {
                        // perform correct
                        correct();

                        // Change to 2 million won
                        MasterButton.Text = "Two Million Won";
                    }
                    else
                    {
                        // perform incorrect
                        incorrect();

                        // reveal Correct Answers
                        MasterButton.Text = "Show Correct Answers";
                    }

                    // play background music
                    Audio.Stop();
                    Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.Background);
                    break;
                case 17:
                    if (MasterButton.Text == "Two Million Won")
                    {
                        // Victory
                        Forms.Victory.Show();

                        // hide
                        Hide();
                    }
                    else
                    {
                        // perform correct
                        correct();

                        // Change to Post Script
                        MasterButton.Text = "Post Script";
                    }
                    break;
                case 18:
                    // play ending theme
                    Audio.Play(Properties.Resources.Ending_Theme, AudioPlayMode.WaitToComplete);

                    // end the game
                    Environment.Exit(0);
                    break;
            }
        }

        private void Choice1_CheckedChanged(object sender, EventArgs e)
        {
            // change choice1 to Blue
            Choice1.BackColor = Color.Blue;
            Choice1.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
            Forms.Questions7and8PlayerScreen.Choice1.ForeColor = Choice1.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 1;
                    break;
                case 1:
                    answerChoice[1] = 1;
                    break;
                case 2:
                    answerChoice[2] = 1;
                    break;
                case 3:
                    answerChoice[3] = 1;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        private void Choice2_CheckedChanged(object sender, EventArgs e)
        {
            // change choice2 to Blue
            Choice2.BackColor = Color.Blue;
            Choice2.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
            Forms.Questions7and8PlayerScreen.Choice2.ForeColor = Choice2.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 2;
                    break;
                case 1:
                    answerChoice[1] = 2;
                    break;
                case 2:
                    answerChoice[2] = 2;
                    break;
                case 3:
                    answerChoice[3] = 2;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        private void Choice3_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice3 to Blue
            Choice3.BackColor = Color.Blue;
            Choice3.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
            Forms.Questions7and8PlayerScreen.Choice3.ForeColor = Choice3.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 3;
                    break;
                case 1:
                    answerChoice[1] = 3;
                    break;
                case 2:
                    answerChoice[2] = 3;
                    break;
                case 3:
                    answerChoice[3] = 3;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        private void Choice4_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice4 to Blue
            Choice4.BackColor = Color.Blue;
            Choice4.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
            Forms.Questions7and8PlayerScreen.Choice4.ForeColor = Choice4.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 4;
                    break;
                case 1:
                    answerChoice[1] = 4;
                    break;
                case 2:
                    answerChoice[2] = 4;
                    break;
                case 3:
                    answerChoice[3] = 4;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        private void Choice5_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice5 to Blue
            Choice5.BackColor = Color.Blue;
            Choice5.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
            Forms.Questions7and8PlayerScreen.Choice5.ForeColor = Choice5.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 5;
                    break;
                case 1:
                    answerChoice[1] = 5;
                    break;
                case 2:
                    answerChoice[2] = 5;
                    break;
                case 3:
                    answerChoice[3] = 5;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        private void Choice6_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice6 to Blue
            Choice6.BackColor = Color.Blue;
            Choice6.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
            Forms.Questions7and8PlayerScreen.Choice6.ForeColor = Choice6.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 6;
                    break;
                case 1:
                    answerChoice[1] = 6;
                    break;
                case 2:
                    answerChoice[2] = 6;
                    break;
                case 3:
                    answerChoice[3] = 6;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        private void Choice7_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice7 to Blue
            Choice7.BackColor = Color.Blue;
            Choice7.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
            Forms.Questions7and8PlayerScreen.Choice7.ForeColor = Choice7.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 7;
                    break;
                case 1:
                    answerChoice[1] = 7;
                    break;
                case 2:
                    answerChoice[2] = 7;
                    break;
                case 3:
                    answerChoice[3] = 7;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        private void Choice8_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice8 to Blue
            Choice8.BackColor = Color.Blue;
            Choice8.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
            Forms.Questions7and8PlayerScreen.Choice8.ForeColor = Choice8.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 8;
                    break;
                case 1:
                    answerChoice[1] = 8;
                    break;
                case 2:
                    answerChoice[2] = 8;
                    break;
                case 3:
                    answerChoice[3] = 8;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        private void Choice9_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice9 to Blue
            Choice9.BackColor = Color.Blue;
            Choice9.ForeColor = Color.White;
            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
            Forms.Questions7and8PlayerScreen.Choice9.ForeColor = Choice9.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    answerChoice[0] = 9;
                    break;
                case 1:
                    answerChoice[1] = 9;
                    break;
                case 2:
                    answerChoice[2] = 9;
                    break;
                case 3:
                    answerChoice[3] = 9;
                    break;
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                AllAnswersGiven();
            }
        }

        /// <summary>
        /// The fourth answer was given: both clocks stop and the host can show the answers.
        /// </summary>
        private void AllAnswersGiven()
        {
            QuestionClock.Stop();
            AnswerClock.Stop();

            if (count == 11)
            {
                // the answers came in the thinking time, so there is no answer clock to start
                count = 12;
                MasterButton.Text = "Show First Correct Answer";
            }

            // Enable MasterButton
            MasterButton.Enabled = true;
        }

        private void QuestionClock_Tick(object sender, EventArgs e)
        {
            if (seconds > 0)
            {
                // take away one from Seconds
                seconds -= 1;

                // transfer to QuestionTime
                Clock.Text = Convert.ToString(seconds);
                Forms.Questions7and8PlayerScreen.Clock.Text = Clock.Text;
            }
            else
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // reset clock to ten seconds
                seconds = 10;
                Clock.Text = Convert.ToString(seconds);
                Forms.Questions7and8PlayerScreen.Clock.Text = Clock.Text;

                // change background to red
                Clock.BackColor = Color.Red;
                Clock.ForeColor = Color.White;
                Forms.Questions7and8PlayerScreen.Clock.BackColor = Clock.BackColor;
                Forms.Questions7and8PlayerScreen.Clock.ForeColor = Clock.ForeColor;

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void AnswerClock_Tick(object sender, EventArgs e)
        {
            if (seconds > 0)
            {
                // take away one from Seconds
                seconds -= 1;

                // transfer to QuestionTime
                Clock.Text = Convert.ToString(seconds);
                Forms.Questions7and8PlayerScreen.Clock.Text = Clock.Text;
            }
            else
            {
                // stop AnswerClock
                AnswerClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        public void correct()
        {
            switch (count)
            {
                case 13:
                    switch (answerChoice[0])
                    {
                        case 1:
                            // turn choice1 to green
                            Choice1.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to green
                            Choice2.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to green
                            Choice3.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to green
                            Choice4.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to green
                            Choice5.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to green
                            Choice6.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to green
                            Choice7.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to green
                            Choice8.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to green
                            Choice9.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }
                    break;
                case 14:
                    switch (answerChoice[1])
                    {
                        case 1:
                            // turn choice1 to green
                            Choice1.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to green
                            Choice2.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to green
                            Choice3.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to green
                            Choice4.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to green
                            Choice5.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to green
                            Choice6.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to green
                            Choice7.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to green
                            Choice8.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to green
                            Choice9.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }
                    break;
                case 15:
                    switch (answerChoice[2])
                    {
                        case 1:
                            // turn choice1 to green
                            Choice1.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to green
                            Choice2.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to green
                            Choice3.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to green
                            Choice4.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to green
                            Choice5.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to green
                            Choice6.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to green
                            Choice7.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to green
                            Choice8.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to green
                            Choice9.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }
                    break;
                case 16:
                    switch (answerChoice[3])
                    {
                        case 1:
                            // turn choice1 to green
                            Choice1.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to green
                            Choice2.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to green
                            Choice3.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to green
                            Choice4.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to green
                            Choice5.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to green
                            Choice6.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to green
                            Choice7.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to green
                            Choice8.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to green
                            Choice9.BackColor = Color.Green;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }
                    break;
                case 17:
                    if (answers[0] == Choice1.Text)
                    {
                        // turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answers[0] == Choice2.Text)
                    {
                        // turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answers[0] == Choice3.Text)
                    {
                        // turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answers[0] == Choice4.Text)
                    {
                        // turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answers[0] == Choice5.Text)
                    {
                        // turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answers[0] == Choice6.Text)
                    {
                        // turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    else if (answers[0] == Choice7.Text)
                    {
                        // turn choice7 to green
                        Choice7.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                    }
                    else if (answers[0] == Choice8.Text)
                    {
                        // turn choice8 to green
                        Choice8.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                    }
                    else if (answers[0] == Choice9.Text)
                    {
                        // turn choice9 to green
                        Choice9.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                    }

                    if (answers[1] == Choice1.Text)
                    {
                        // turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answers[1] == Choice2.Text)
                    {
                        // turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answers[1] == Choice3.Text)
                    {
                        // turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answers[1] == Choice4.Text)
                    {
                        // turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answers[1] == Choice5.Text)
                    {
                        // turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answers[1] == Choice6.Text)
                    {
                        // turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    else if (answers[1] == Choice7.Text)
                    {
                        // turn choice7 to green
                        Choice7.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                    }
                    else if (answers[1] == Choice8.Text)
                    {
                        // turn choice8 to green
                        Choice8.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                    }
                    else if (answers[1] == Choice9.Text)
                    {
                        // turn choice9 to green
                        Choice9.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                    }

                    if (answers[2] == Choice1.Text)
                    {
                        // turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answers[2] == Choice2.Text)
                    {
                        // turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answers[2] == Choice3.Text)
                    {
                        // turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answers[2] == Choice4.Text)
                    {
                        // turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answers[2] == Choice5.Text)
                    {
                        // turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answers[2] == Choice6.Text)
                    {
                        // turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    else if (answers[2] == Choice7.Text)
                    {
                        // turn choice7 to green
                        Choice7.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                    }
                    else if (answers[2] == Choice8.Text)
                    {
                        // turn choice8 to green
                        Choice8.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                    }
                    else if (answers[2] == Choice9.Text)
                    {
                        // turn choice9 to green
                        Choice9.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                    }

                    if (answers[3] == Choice1.Text)
                    {
                        // turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                    }
                    else if (answers[3] == Choice2.Text)
                    {
                        // turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                    }
                    else if (answers[3] == Choice3.Text)
                    {
                        // turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                    }
                    else if (answers[3] == Choice4.Text)
                    {
                        // turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                    }
                    else if (answers[3] == Choice5.Text)
                    {
                        // turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                    }
                    else if (answers[3] == Choice6.Text)
                    {
                        // turn choice6 to green
                        Choice6.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                    }
                    else if (answers[3] == Choice7.Text)
                    {
                        // turn choice7 to green
                        Choice7.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                    }
                    else if (answers[3] == Choice8.Text)
                    {
                        // turn choice8 to green
                        Choice8.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                    }
                    else if (answers[3] == Choice9.Text)
                    {
                        // turn choice9 to green
                        Choice9.BackColor = Color.Green;
                        Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                    }
                    break;
            }
        }

        public void incorrect()
        {
            switch (count)
            {
                case 13:
                    switch (answerChoice[0])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }

                    switch (answerChoice[1])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }

                    switch (answerChoice[2])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }

                    switch (answerChoice[3])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }
                    break;
                case 14:
                    switch (answerChoice[1])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }

                    switch (answerChoice[2])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }

                    switch (answerChoice[3])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }
                    break;
                case 15:
                    switch (answerChoice[2])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }

                    switch (answerChoice[3])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }
                    break;
                case 16:
                    switch (answerChoice[3])
                    {
                        case 1:
                            // turn choice1 to red
                            Choice1.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                            break;
                        case 2:
                            // turn choice2 to red
                            Choice2.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                            break;
                        case 3:
                            // turn choice3 to red
                            Choice3.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                            break;
                        case 4:
                            // turn choice4 to red
                            Choice4.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                            break;
                        case 5:
                            // turn choice5 to red
                            Choice5.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                            break;
                        case 6:
                            // turn choice6 to red
                            Choice6.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                            break;
                        case 7:
                            // turn choice7 to red
                            Choice7.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                            break;
                        case 8:
                            // turn choice8 to red
                            Choice8.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                            break;
                        case 9:
                            // turn choice9 to red
                            Choice9.BackColor = Color.Red;
                            Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                            break;
                    }
                    break;
            }
        }

        private void btnFreebie_Click(object sender, EventArgs e)
        {
            // add one to freebie used
            freebieUsed += 1;

            //start on a correct choice, so that the computer picks until it has a wrong one
            int wrongAnswerSelector = officialAnswers[0];
            Random computer = new Random();

            while (!(wrongAnswerSelector != officialAnswers[0] && wrongAnswerSelector != officialAnswers[1] && wrongAnswerSelector != officialAnswers[2] && wrongAnswerSelector != officialAnswers[3]))
            {
                wrongAnswerSelector = computer.Next(1, 9);
            }

            switch (wrongAnswerSelector)
            {
                case 1:
                    // hide Choice1
                    Choice1.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice1.Visible = false;
                    break;
                case 2:
                    // hide Choice2
                    Choice2.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice2.Visible = false;
                    break;
                case 3:
                    // hide Choice3
                    Choice3.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice3.Visible = false;
                    break;
                case 4:
                    // hide Choice4
                    Choice4.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice4.Visible = false;
                    break;
                case 5:
                    // hide Choice5
                    Choice5.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice5.Visible = false;
                    break;
                case 6:
                    // hide Choice6
                    Choice6.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice6.Visible = false;
                    break;
                case 7:
                    // hide Choice7
                    Choice7.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice7.Visible = false;
                    break;
                case 8:
                    // hide Choice8
                    Choice8.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice8.Visible = false;
                    break;
                case 9:
                    // hide Choice9
                    Choice9.Visible = false;
                    Forms.Questions7and8PlayerScreen.Choice9.Visible = false;
                    break;
            }

            // disable freebie button
            btnFreebie.Enabled = false;
        }
    }
}
