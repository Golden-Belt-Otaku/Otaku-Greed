using System;
using System.Drawing;
using Microsoft.VisualBasic;

namespace Otaku_Greed
{
    public partial class Question5
    {
        private string[] answers = new string[5];
        private int[] answerChoice = new int[5];
        private int[] officialAnswers = new int[5];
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
            // transfer players
            Player1.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player5.Text;

            // play question 5 music
            My.MyProject.Computer.Audio.Stop();
            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Questions_5_and_8_Think_Cue, AudioPlayMode.BackgroundLoop);

            // Load Data
            QuestionText1.Text = "Which four of the following six";
            QuestionText2.Text = "Real Life Characters played";
            QuestionText3.Text = "Sword Art Online?";
            Choice1.Text = "Alice Zuberg";
            Choice2.Text = "Andrew Gilbert Mills";
            Choice3.Text = "Kazuto Narusaka";
            Choice4.Text = "Rika Shinozaki";
            Choice5.Text = "Suguha Kirigaya";
            Choice6.Text = "Asuna Yuuki";
            answers[0] = "Andrew Gilbert Mills";
            answers[1] = "Kazuto Narusaka";
            answers[2] = "Rika Shinozaki";
            answers[3] = "Asuna Yuuki";
            answerChoice[0] = 1;
            answerChoice[1] = 2;
            answerChoice[2] = 3;
            answerChoice[3] = 4;
            officialAnswers[0] = 2;
            officialAnswers[1] = 3;
            officialAnswers[2] = 4;
            officialAnswers[3] = 6;
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        // transfer data to Questions5and6PlayerScreen.QuestionText
                        My.MyProject.Forms.Questions5and6PlayerScreen.QuestionText1.Text = QuestionText1.Text;
                        My.MyProject.Forms.Questions5and6PlayerScreen.QuestionText2.Text = QuestionText2.Text;
                        My.MyProject.Forms.Questions5and6PlayerScreen.QuestionText3.Text = QuestionText3.Text;

                        // show question
                        QuestionText1.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.QuestionText1.Visible = true;
                        QuestionText2.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.QuestionText2.Visible = true;
                        QuestionText3.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.QuestionText3.Visible = true;

                        // Change to Show Choice 1 on MasterButton
                        MasterButton.Text = "Show Choice 1";
                        break;
                    }
                case 2:
                    {
                        // transfer choice1 to Questions5and6PlayerScreen.Choice1
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.Text = Choice1.Text;

                        // show choice 1
                        Choice1.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.Visible = true;

                        // Change to Show Choice 2 on MasterButton
                        MasterButton.Text = "Show Choice 2";
                        break;
                    }
                case 3:
                    {
                        // transfer choice2 to Questions5and6PlayerScreen.Choice2
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.Text = Choice2.Text;

                        // show choice 2
                        Choice2.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.Visible = true;

                        // Change to Show Choice 3 on MasterButton
                        MasterButton.Text = "Show Choice 3";
                        break;
                    }
                case 4:
                    {
                        // transfer choice3 to Questions5and6PlayerScreen.Choice3
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.Text = Choice3.Text;

                        // show choice 3
                        Choice3.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.Visible = true;

                        // Change to Show Choice 4 on MasterButton
                        MasterButton.Text = "Show Choice 4";
                        break;
                    }
                case 5:
                    {
                        // transfer choice4 to Questions5and6PlayerScreen.Choice4
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.Text = Choice4.Text;

                        // show choice 4
                        Choice4.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.Visible = true;

                        // Change to Show Choice 5 on MasterButton
                        MasterButton.Text = "Show Choice 5";
                        break;
                    }
                case 6:
                    {
                        // transfer choice5 to Questions5and6PlayerScreen.Choice5
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.Text = Choice5.Text;

                        // show choice 5
                        Choice5.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.Visible = true;

                        // Change to Show Choice 6 on MasterButton
                        MasterButton.Text = "Show Choice 6";
                        break;
                    }
                case 7:
                    {
                        // transfer choice6 to Questions5and6PlayerScreen.Choice6
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.Text = Choice6.Text;

                        // show choice 6
                        Choice6.Visible = true;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.Visible = true;

                        // enable Freebie
                        btnFreebie.Enabled = true;

                        // Change to Start Clock on MasterButton
                        MasterButton.Text = "Start Clock";
                        break;
                    }
                case 8:
                    {
                        // start QuestionClock
                        QuestionClock.Start();

                        // disable masterbutton
                        MasterButton.Enabled = false;

                        // check if freebie is enabled
                        if (btnFreebie.Enabled == true)
                        {
                            btnFreebie.Enabled = false;
                        }

                        // Change to Show First Correct Answer
                        MasterButton.Text = "Show First Correct Answer";
                        break;
                    }
                case 9:
                    {
                        switch (answerChoice[0])
                        {
                            case var @case when @case == (officialAnswers[0] | officialAnswers[1] | officialAnswers[2] | officialAnswers[3]):
                                {
                                    // perform correct
                                    correct();

                                    // Change to Show Second Correct Answer
                                    MasterButton.Text = "Show Second Correct Answer";
                                    break;
                                }

                            default:
                                {
                                    // perform incorrect
                                    incorrect();

                                    // play background music
                                    My.MyProject.Computer.Audio.Stop();
                                    My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.Background);

                                    // reveal Correct Answers
                                    MasterButton.Text = "Show Correct Answers";

                                    // bump count up to 12
                                    count = 12;
                                    break;
                                }
                        }

                        break;
                    }
                case 10:
                    {
                        switch (answerChoice[1])
                        {
                            case var case1 when case1 == (officialAnswers[0] | officialAnswers[1] | officialAnswers[2] | officialAnswers[3]):
                                {
                                    // perform correct
                                    correct();

                                    // Change to Show Third Correct Answer
                                    MasterButton.Text = "Show Third Correct Answer";
                                    break;
                                }

                            default:
                                {
                                    // perform incorrect
                                    incorrect();

                                    // play background music
                                    My.MyProject.Computer.Audio.Stop();
                                    My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.Background);

                                    // reveal Correct Answers
                                    MasterButton.Text = "Show Correct Answers";

                                    // bump count up to 12
                                    count = 12;
                                    break;
                                }
                        }

                        break;
                    }
                case 11:
                    {
                        switch (answerChoice[2])
                        {
                            case var case2 when case2 == (officialAnswers[0] | officialAnswers[1] | officialAnswers[2] | officialAnswers[3]):
                                {
                                    // perform correct
                                    correct();

                                    // play Final Choice
                                    My.MyProject.Computer.Audio.Stop();
                                    My.MyProject.Computer.Audio.Play(My.Resources.Resources.Final_Choice, AudioPlayMode.Background);

                                    // Change to Show Forth Correct Answer
                                    MasterButton.Text = "Show Forth Correct Answer";
                                    break;
                                }

                            default:
                                {
                                    // perform incorrect
                                    incorrect();

                                    // play background music
                                    My.MyProject.Computer.Audio.Stop();
                                    My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.Background);

                                    // reveal Correct Answers
                                    MasterButton.Text = "Show Correct Answers";

                                    // bump count up to 12
                                    count = 12;
                                    break;
                                }
                        }

                        break;
                    }
                case 12:
                    {
                        switch (answerChoice[3])
                        {
                            case var case3 when case3 == (officialAnswers[0] | officialAnswers[1] | officialAnswers[2] | officialAnswers[3]):
                                {
                                    // perform correct
                                    correct();

                                    // Change to 200 Won
                                    MasterButton.Text = "200 Won";
                                    break;
                                }

                            default:
                                {
                                    // perform incorrect
                                    incorrect();

                                    // reveal Correct Answers
                                    MasterButton.Text = "Show Correct Answers";
                                    break;
                                }
                        }

                        // play background music
                        My.MyProject.Computer.Audio.Stop();
                        My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.Background);
                        break;
                    }
                case 13:
                    {
                        if (MasterButton.Text == "200 Won")
                        {
                            // Second YT Break and Fifth Choice
                            My.MyProject.Forms.TwoHundrandWon.Show();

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
                    }
                case 14:
                    {
                        // end the game
                        Environment.Exit(0);
                        break;
                    }
            }
        }

        private void Choice1_CheckedChanged(object sender, EventArgs e)
        {
            // change choice1 to Blue
            Choice1.BackColor = Color.Blue;
            Choice1.ForeColor = Color.White;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.ForeColor = Choice1.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 1;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 1;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 1;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 1;
                        break;
                    }
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice2_CheckedChanged(object sender, EventArgs e)
        {
            // change choice2 to Blue
            Choice2.BackColor = Color.Blue;
            Choice2.ForeColor = Color.White;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.ForeColor = Choice2.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 2;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 2;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 2;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 2;
                        break;
                    }
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice3_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice3 to Blue
            Choice3.BackColor = Color.Blue;
            Choice3.ForeColor = Color.White;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.ForeColor = Choice3.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 3;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 3;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 3;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 3;
                        break;
                    }
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice4_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice4 to Blue
            Choice4.BackColor = Color.Blue;
            Choice4.ForeColor = Color.White;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.ForeColor = Choice4.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 4;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 4;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 4;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 4;
                        break;
                    }
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice5_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice5 to Blue
            Choice5.BackColor = Color.Blue;
            Choice5.ForeColor = Color.White;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.ForeColor = Choice5.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 5;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 5;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 5;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 5;
                        break;
                    }
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void Choice6_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice6 to Blue
            Choice6.BackColor = Color.Blue;
            Choice6.ForeColor = Color.White;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.ForeColor = Choice6.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 6;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 6;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 6;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 6;
                        break;
                    }
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void QuestionClock_Tick(object sender, EventArgs e)
        {
            if (seconds > 0)
            {
                // take away one from Seconds
                seconds -= 1;

                // transfer to QuestionTime
                Clock.Text = Convert.ToString(seconds);
                My.MyProject.Forms.Questions5and6PlayerScreen.Clock.Text = Clock.Text;
            }
            else
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        public void correct()
        {
            switch (count)
            {
                case 9:
                    {
                        switch (answerChoice[0])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 10:
                    {
                        switch (answerChoice[1])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 11:
                    {
                        switch (answerChoice[2])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 12:
                    {
                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 13:
                    {
                        switch (answerChoice[0])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }

                default:
                    {
                        switch (answers[1] ?? "")
                        {
                            case var @case when @case == (Choice1.Text ?? ""):
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case var case1 when case1 == (Choice2.Text ?? ""):
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case var case2 when case2 == (Choice3.Text ?? ""):
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case var case3 when case3 == (Choice4.Text ?? ""):
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case var case4 when case4 == (Choice5.Text ?? ""):
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case var case5 when case5 == (Choice6.Text ?? ""):
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        switch (answers[2] ?? "")
                        {
                            case var case6 when case6 == (Choice1.Text ?? ""):
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case var case7 when case7 == (Choice2.Text ?? ""):
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case var case8 when case8 == (Choice3.Text ?? ""):
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case var case9 when case9 == (Choice4.Text ?? ""):
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case var case10 when case10 == (Choice5.Text ?? ""):
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case var case11 when case11 == (Choice6.Text ?? ""):
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        switch (answers[3] ?? "")
                        {
                            case var case12 when case12 == (Choice1.Text ?? ""):
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case var case13 when case13 == (Choice2.Text ?? ""):
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case var case14 when case14 == (Choice3.Text ?? ""):
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case var case15 when case15 == (Choice4.Text ?? ""):
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case var case16 when case16 == (Choice5.Text ?? ""):
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case var case17 when case17 == (Choice6.Text ?? ""):
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
            }
        }

        public void incorrect()
        {
            switch (count)
            {
                case 9:
                    {
                        switch (answerChoice[0])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[1])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[2])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 10:
                    {
                        switch (answerChoice[1])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[2])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 11:
                    {
                        switch (answerChoice[2])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 12:
                    {
                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
            }
        }

        private void btnFreebie_Click(object sender, EventArgs e)
        {
            // add one to freebie used
            freebieUsed += 1;

            var wrongAnswerSelector = default(int);
            var computer = new Random();

            while (!(wrongAnswerSelector != officialAnswers[0] & wrongAnswerSelector != officialAnswers[1] & wrongAnswerSelector != officialAnswers[2] & wrongAnswerSelector != officialAnswers[3]))
                wrongAnswerSelector = computer.Next(1, 7);

            switch (wrongAnswerSelector)
            {
                case 1:
                    {
                        // hide Choice1
                        Choice1.Visible = false;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice1.Visible = false;
                        break;
                    }
                case 2:
                    {
                        // hide Choice2
                        Choice2.Visible = false;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice2.Visible = false;
                        break;
                    }
                case 3:
                    {
                        // hide Choice3
                        Choice3.Visible = false;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice3.Visible = false;
                        break;
                    }
                case 4:
                    {
                        // hide Choice4
                        Choice4.Visible = false;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice4.Visible = false;
                        break;
                    }
                case 5:
                    {
                        // hide Choice5
                        Choice5.Visible = false;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice5.Visible = false;
                        break;
                    }
                case 6:
                    {
                        // hide Choice6
                        Choice6.Visible = false;
                        My.MyProject.Forms.Questions5and6PlayerScreen.Choice6.Visible = false;
                        break;
                    }
            }

            // disable freebie button
            btnFreebie.Enabled = false;
        }
    }
}