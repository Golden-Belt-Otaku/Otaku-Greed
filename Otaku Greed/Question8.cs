using System;
using System.Drawing;
using Microsoft.VisualBasic;

namespace Otaku_Greed
{
    public partial class Question8
    {
        private string[] answers = new string[5];
        private int[] answerChoice = new int[5];
        private int[] officialAnswers = new int[5];
        private int seconds = 30000;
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
            Player1.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player5.Text;

            // play question 8 music
            My.MyProject.Computer.Audio.Stop();
            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Questions_5_and_8_Think_Cue, AudioPlayMode.Background);

            // Load Data
            QuestionText1.Text = "Which four of the folllowing nine were";
            QuestionText2.Text = "nominated for Best Actor when Snow";
            QuestionText3.Text = "White with the Red Hair aired in Japan?";
            Choice1.Text = "Sylvester Stallone";
            Choice2.Text = "Michael Fassbender";
            Choice3.Text = "Leonardo DiCaprio";
            Choice4.Text = "Tom Hardy";
            Choice5.Text = "Ethan Hawke";
            Choice6.Text = "Michael Keaton";
            Choice7.Text = "Bryan Cranston";
            Choice8.Text = "Ryan Gosling";
            Choice9.Text = "Eddie Redmayne";
            answers[0] = "Michael Fassbender";
            answers[1] = "Leonardo DiCaprio";
            answers[2] = "Bryan Cranston";
            answers[3] = "Eddie Redmayne";
            answerChoice[0] = 1;
            answerChoice[1] = 2;
            answerChoice[2] = 3;
            answerChoice[3] = 4;
            officialAnswers[0] = 2;
            officialAnswers[1] = 3;
            officialAnswers[2] = 7;
            officialAnswers[3] = 9;
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        // transfer data to Questions7and8PlayerScreen.QuestionText
                        My.MyProject.Forms.Questions7and8PlayerScreen.QuestionText1.Text = QuestionText1.Text;
                        My.MyProject.Forms.Questions7and8PlayerScreen.QuestionText2.Text = QuestionText2.Text;
                        My.MyProject.Forms.Questions7and8PlayerScreen.QuestionText3.Text = QuestionText3.Text;

                        // show question
                        QuestionText1.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.QuestionText1.Visible = true;
                        QuestionText2.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.QuestionText2.Visible = true;
                        QuestionText3.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.QuestionText3.Visible = true;

                        // Change to Show Choice 1 on MasterButton
                        MasterButton.Text = "Show Choice 1";
                        break;
                    }
                case 2:
                    {
                        // transfer choice1 to Questions7and8PlayerScreen.Choice1
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.Text = Choice1.Text;

                        // show choice 1
                        Choice1.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.Visible = true;

                        // Change to Show Choice 2 on MasterButton
                        MasterButton.Text = "Show Choice 2";
                        break;
                    }
                case 3:
                    {
                        // transfer choice2 to Questions7and8PlayerScreen.Choice2
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.Text = Choice2.Text;

                        // show choice 2
                        Choice2.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.Visible = true;

                        // Change to Show Choice 3 on MasterButton
                        MasterButton.Text = "Show Choice 3";
                        break;
                    }
                case 4:
                    {
                        // transfer choice3 to Questions7and8PlayerScreen.Choice3
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.Text = Choice3.Text;

                        // show choice 3
                        Choice3.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.Visible = true;

                        // Change to Show Choice 4 on MasterButton
                        MasterButton.Text = "Show Choice 4";
                        break;
                    }
                case 5:
                    {
                        // transfer choice4 to Questions7and8PlayerScreen.Choice4
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.Text = Choice4.Text;

                        // show choice 4
                        Choice4.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.Visible = true;

                        // Change to Show Choice 5 on MasterButton
                        MasterButton.Text = "Show Choice 5";
                        break;
                    }
                case 6:
                    {
                        // transfer choice5 to Questions7and8PlayerScreen.QChoice5
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.Text = Choice5.Text;

                        // show choice 5
                        Choice5.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.Visible = true;

                        // Change to Show Choice 6 on MasterButton
                        MasterButton.Text = "Show Choice 6";
                        break;
                    }
                case 7:
                    {
                        // transfer choice6 to Questions7and8PlayerScreen.Choice6
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.Text = Choice6.Text;

                        // show choice 6
                        Choice6.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.Visible = true;

                        // Change to Show Choice 7 on MasterButton
                        MasterButton.Text = "Show Choice 7";
                        break;
                    }
                case 8:
                    {
                        // transfer choice7 to Questions7and8PlayerScreen.Choice7
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.Text = Choice7.Text;

                        // show choice 7
                        Choice7.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.Visible = true;

                        // Change to Show Choice 8 on MasterButton
                        MasterButton.Text = "Show Choice 8";
                        break;
                    }
                case 9:
                    {
                        // transfer choice8 to Questions7and8PlayerScreen.Choice8
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.Text = Choice8.Text;

                        // show choice 8
                        Choice8.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.Visible = true;

                        // Change to Show Choice 9 on MasterButton
                        MasterButton.Text = "Show Choice 9";
                        break;
                    }
                case 10:
                    {
                        // transfer choice9 to Questions7and8PlayerScreen.Choice9
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.Text = Choice9.Text;

                        // show choice 9
                        Choice9.Visible = true;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.Visible = true;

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
                    }
                case 11:
                    {
                        // start QuestionClock
                        QuestionClock.Start();

                        // disable masterbutton
                        MasterButton.Enabled = false;

                        // Change to Show First Correct Answer
                        MasterButton.Text = "Start Answer Clock";
                        break;
                    }
                case 12:
                    {
                        // start AnswerClock
                        AnswerClock.Start();

                        // disable masterbutton
                        MasterButton.Enabled = false;

                        // Change to Show First Correct Answer
                        MasterButton.Text = "Show First Correct Answer";
                        break;
                    }
                case 13:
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

                                    // bump count up to 16
                                    count = 16;
                                    break;
                                }
                        }

                        break;
                    }
                case 14:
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

                                    // bump count up to 16
                                    count = 16;
                                    break;
                                }
                        }

                        break;
                    }
                case 15:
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

                                    // bump count up to 16
                                    count = 16;
                                    break;
                                }
                        }

                        break;
                    }
                case 16:
                    {
                        // play tense music for ¥2,000,000
                        My.MyProject.Computer.Audio.Stop();
                        My.MyProject.Computer.Audio.Play(My.Resources.Resources.Final_Choice, AudioPlayMode.WaitToComplete);

                        switch (answerChoice[3])
                        {
                            case var case3 when case3 == (officialAnswers[0] | officialAnswers[1] | officialAnswers[2] | officialAnswers[3]):
                                {
                                    // perform correct
                                    correct();

                                    // Change to 2 million won
                                    MasterButton.Text = "Two Million Won";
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
                case 17:
                    {
                        if (MasterButton.Text == "Two Million Won")
                        {
                            // Victory
                            My.MyProject.Forms.Victory.Show();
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
                case 18:
                    {
                        // play ending theme
                        My.MyProject.Computer.Audio.Play(My.Resources.Resources.Ending_Theme, AudioPlayMode.WaitToComplete);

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

        private void Choice7_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice7 to Blue
            Choice7.BackColor = Color.Blue;
            Choice7.ForeColor = Color.White;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice7.BackColor = Choice7.BackColor;
            My.MyProject.Forms.Questions5and6PlayerScreen.Choice7.ForeColor = Choice7.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 7;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 7;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 7;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 7;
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

        private void Choice8_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice8 to Blue
            Choice8.BackColor = Color.Blue;
            Choice8.ForeColor = Color.White;
            My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
            My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.ForeColor = Choice8.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 8;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 8;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 8;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 8;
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

        private void Choice9_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice9 to Blue
            Choice9.BackColor = Color.Blue;
            Choice9.ForeColor = Color.White;
            My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
            My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.ForeColor = Choice9.ForeColor;

            // choice check
            switch (answerCount)
            {
                case 0:
                    {
                        answerChoice[0] = 9;
                        break;
                    }
                case 1:
                    {
                        answerChoice[1] = 9;
                        break;
                    }
                case 2:
                    {
                        answerChoice[2] = 9;
                        break;
                    }
                case 3:
                    {
                        answerChoice[3] = 9;
                        break;
                    }
            }

            // add one to answerCount
            answerCount += 1;

            if (answerCount == 4)
            {
                // stop AnswerClock
                AnswerClock.Stop();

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
                My.MyProject.Forms.Questions7and8PlayerScreen.Clock.Text = Clock.Text;
            }
            else
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // reset clock to ten seconds
                seconds = 10000;
                Clock.Text = Convert.ToString(seconds);
                My.MyProject.Forms.Questions7and8PlayerScreen.Clock.Text = Clock.Text;

                // change background to red
                Clock.BackColor = Color.Red;
                Clock.ForeColor = Color.White;
                My.MyProject.Forms.Questions7and8PlayerScreen.Clock.BackColor = Clock.BackColor;
                My.MyProject.Forms.Questions7and8PlayerScreen.Clock.ForeColor = Clock.ForeColor;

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
                My.MyProject.Forms.Questions7and8PlayerScreen.Clock.Text = Clock.Text;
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
                case 13:
                    {
                        switch (answerChoice[0])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to green
                                    Choice7.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to green
                                    Choice8.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to green
                                    Choice9.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 14:
                    {
                        switch (answerChoice[1])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to green
                                    Choice7.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to green
                                    Choice8.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to green
                                    Choice9.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 15:
                    {
                        switch (answerChoice[2])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to green
                                    Choice7.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to green
                                    Choice8.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to green
                                    Choice9.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 16:
                    {
                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to green
                                    Choice7.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to green
                                    Choice8.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to green
                                    Choice9.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 17:
                    {
                        switch (answers[0] ?? "")
                        {
                            case var @case when @case == (Choice1.Text ?? ""):
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case var case1 when case1 == (Choice2.Text ?? ""):
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case var case2 when case2 == (Choice3.Text ?? ""):
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case var case3 when case3 == (Choice4.Text ?? ""):
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case var case4 when case4 == (Choice5.Text ?? ""):
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case var case5 when case5 == (Choice6.Text ?? ""):
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case var case6 when case6 == (Choice7.Text ?? ""):
                                {
                                    // turn choice7 to green
                                    Choice7.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case var case7 when case7 == (Choice8.Text ?? ""):
                                {
                                    // turn choice8 to green
                                    Choice8.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case var case8 when case8 == (Choice9.Text ?? ""):
                                {
                                    // turn choice9 to green
                                    Choice9.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answers[1] ?? "")
                        {
                            case var case9 when case9 == (Choice1.Text ?? ""):
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case var case10 when case10 == (Choice2.Text ?? ""):
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case var case11 when case11 == (Choice3.Text ?? ""):
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case var case12 when case12 == (Choice4.Text ?? ""):
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case var case13 when case13 == (Choice5.Text ?? ""):
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case var case14 when case14 == (Choice6.Text ?? ""):
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case var case15 when case15 == (Choice7.Text ?? ""):
                                {
                                    // turn choice7 to green
                                    Choice7.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case var case16 when case16 == (Choice8.Text ?? ""):
                                {
                                    // turn choice8 to green
                                    Choice8.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case var case17 when case17 == (Choice9.Text ?? ""):
                                {
                                    // turn choice9 to green
                                    Choice9.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answers[2] ?? "")
                        {
                            case var case18 when case18 == (Choice1.Text ?? ""):
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case var case19 when case19 == (Choice2.Text ?? ""):
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case var case20 when case20 == (Choice3.Text ?? ""):
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case var case21 when case21 == (Choice4.Text ?? ""):
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case var case22 when case22 == (Choice5.Text ?? ""):
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case var case23 when case23 == (Choice6.Text ?? ""):
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case var case24 when case24 == (Choice7.Text ?? ""):
                                {
                                    // turn choice7 to green
                                    Choice7.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case var case25 when case25 == (Choice8.Text ?? ""):
                                {
                                    // turn choice8 to green
                                    Choice8.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case var case26 when case26 == (Choice9.Text ?? ""):
                                {
                                    // turn choice9 to green
                                    Choice9.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answers[3] ?? "")
                        {
                            case var case27 when case27 == (Choice1.Text ?? ""):
                                {
                                    // turn choice1 to green
                                    Choice1.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case var case28 when case28 == (Choice2.Text ?? ""):
                                {
                                    // turn choice2 to green
                                    Choice2.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case var case29 when case29 == (Choice3.Text ?? ""):
                                {
                                    // turn choice3 to green
                                    Choice3.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case var case30 when case30 == (Choice4.Text ?? ""):
                                {
                                    // turn choice4 to green
                                    Choice4.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case var case31 when case31 == (Choice5.Text ?? ""):
                                {
                                    // turn choice5 to green
                                    Choice5.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case var case32 when case32 == (Choice6.Text ?? ""):
                                {
                                    // turn choice6 to green
                                    Choice6.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case var case33 when case33 == (Choice7.Text ?? ""):
                                {
                                    // turn choice7 to green
                                    Choice7.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case var case34 when case34 == (Choice8.Text ?? ""):
                                {
                                    // turn choice8 to green
                                    Choice8.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case var case35 when case35 == (Choice9.Text ?? ""):
                                {
                                    // turn choice9 to green
                                    Choice9.BackColor = Color.Green;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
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
                case 13:
                    {
                        switch (answerChoice[0])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[1])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[2])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 14:
                    {
                        switch (answerChoice[1])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[2])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 15:
                    {
                        switch (answerChoice[2])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
                                    break;
                                }
                        }

                        break;
                    }
                case 16:
                    {
                        switch (answerChoice[3])
                        {
                            case 1:
                                {
                                    // turn choice1 to red
                                    Choice1.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.BackColor = Choice1.BackColor;
                                    break;
                                }
                            case 2:
                                {
                                    // turn choice2 to red
                                    Choice2.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.BackColor = Choice2.BackColor;
                                    break;
                                }
                            case 3:
                                {
                                    // turn choice3 to red
                                    Choice3.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.BackColor = Choice3.BackColor;
                                    break;
                                }
                            case 4:
                                {
                                    // turn choice4 to red
                                    Choice4.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.BackColor = Choice4.BackColor;
                                    break;
                                }
                            case 5:
                                {
                                    // turn choice5 to red
                                    Choice5.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.BackColor = Choice5.BackColor;
                                    break;
                                }
                            case 6:
                                {
                                    // turn choice6 to red
                                    Choice6.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.BackColor = Choice6.BackColor;
                                    break;
                                }
                            case 7:
                                {
                                    // turn choice7 to red
                                    Choice7.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.BackColor = Choice7.BackColor;
                                    break;
                                }
                            case 8:
                                {
                                    // turn choice8 to red
                                    Choice8.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.BackColor = Choice8.BackColor;
                                    break;
                                }
                            case 9:
                                {
                                    // turn choice9 to red
                                    Choice9.BackColor = Color.Red;
                                    My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.BackColor = Choice9.BackColor;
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
                wrongAnswerSelector = computer.Next(1, 9);

            switch (wrongAnswerSelector)
            {
                case 1:
                    {
                        // hide Choice1
                        Choice1.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice1.Visible = false;
                        break;
                    }
                case 2:
                    {
                        // hide Choice2
                        Choice2.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice2.Visible = false;
                        break;
                    }
                case 3:
                    {
                        // hide Choice3
                        Choice3.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice3.Visible = false;
                        break;
                    }
                case 4:
                    {
                        // hide Choice4
                        Choice4.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice4.Visible = false;
                        break;
                    }
                case 5:
                    {
                        // hide Choice5
                        Choice5.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice5.Visible = false;
                        break;
                    }
                case 6:
                    {
                        // hide Choice6
                        Choice6.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice6.Visible = false;
                        break;
                    }
                case 7:
                    {
                        // hide Choice7
                        Choice7.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice7.Visible = false;
                        break;
                    }
                case 8:
                    {
                        // hide Choice8
                        Choice8.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice8.Visible = false;
                        break;
                    }
                case 9:
                    {
                        // hide Choice9
                        Choice9.Visible = false;
                        My.MyProject.Forms.Questions7and8PlayerScreen.Choice9.Visible = false;
                        break;
                    }
            }

            // disable freebie button
            btnFreebie.Enabled = false;
        }
    }
}