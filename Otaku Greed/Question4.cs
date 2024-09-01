using System;
using System.Drawing;
using Microsoft.VisualBasic;

namespace Otaku_Greed
{
    public partial class Question4
    {
        private string choice;
        private string answer;
        private int seconds = 60;
        private int count = 0;
        private string change = "No";

        public Question4()
        {
            InitializeComponent();
        }

        private void Question3_Load(object sender, EventArgs e)
        {
            // transfer Player1 and Player5 data
            Player1.Text = My.MyProject.Forms.SeventyFiveWon.Player1.Text;
            Player2.Text = My.MyProject.Forms.SeventyFiveWon.Player2.Text;

            // play question 4
            My.MyProject.Computer.Audio.Stop();
            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Question_4_Think_Cue, AudioPlayMode.Background);

            // Load Data
            QuestionText1.Text = "";
            QuestionText2.Text = "\"Tenchi Muyo! War on Geminar\" is known by what Japanese Name.";
            QuestionText3.Text = "";
            Choice1.Text = "Tenchimuyō! U~indōzu-jō no sensō";
            Choice2.Text = "Tenchimuyō! Locatations no sensō";
            Choice3.Text = "Isekai no Seikishi Monogatari";
            Choice4.Text = "Tenchimuyō! Tōmorokoshi no sensō";
            Choice5.Text = "Tenchi Muyō! Ryōōki";
            answer = "Isekai no Seikishi Monogatari";
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            switch (count)
            {
                case 1:
                    {
                        // transfer data to FirstHalfPlayerScreen.QuestionText
                        My.MyProject.Forms.FirstHalfPlayerScreen.QuestionText1.Text = QuestionText1.Text;
                        My.MyProject.Forms.FirstHalfPlayerScreen.QuestionText2.Text = QuestionText2.Text;
                        My.MyProject.Forms.FirstHalfPlayerScreen.QuestionText3.Text = QuestionText3.Text;

                        // show question
                        QuestionText1.Visible = true;
                        My.MyProject.Forms.FirstHalfPlayerScreen.QuestionText1.Visible = true;
                        QuestionText2.Visible = true;
                        My.MyProject.Forms.FirstHalfPlayerScreen.QuestionText2.Visible = true;
                        QuestionText3.Visible = true;
                        My.MyProject.Forms.FirstHalfPlayerScreen.QuestionText3.Visible = true;

                        // Change to Show Choice 1 on MasterButton
                        MasterButton.Text = "Show Choice 1";
                        break;
                    }
                case 2:
                    {
                        // transfer choice1 to FirstHalfPlayerScreen.Choice1
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Text = Choice1.Text;

                        // show choice 1
                        Choice1.Visible = true;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Visible = true;

                        // Change to Show Choice 2 on MasterButton
                        MasterButton.Text = "Show Choice 2";
                        break;
                    }
                case 3:
                    {
                        // transfer choice2 to FirstHalfPlayerScreen.Choice2
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Text = Choice2.Text;

                        // show choice 2
                        Choice2.Visible = true;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Visible = true;

                        // Change to Show Choice 3 on MasterButton
                        MasterButton.Text = "Show Choice 3";
                        break;
                    }
                case 4:
                    {
                        // transfer choice3 to FirstHalfPlayerScreen.Choice3
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Text = Choice3.Text;

                        // show choice 3
                        Choice3.Visible = true;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Visible = true;

                        // Change to Show Choice 4 on MasterButton
                        MasterButton.Text = "Show Choice 4";
                        break;
                    }
                case 5:
                    {
                        // transfer choice4 to FirstHalfPlayerScreen.Choice4
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Text = Choice4.Text;

                        // show choice 4
                        Choice4.Visible = true;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Visible = true;

                        // Change to Show Choice 5 on MasterButton
                        MasterButton.Text = "Show Choice 5";
                        break;
                    }
                case 6:
                    {
                        // transfer choice5 to FirstHalfPlayerScreen.QChoice5
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Text = Choice5.Text;

                        // show choice 5
                        Choice5.Visible = true;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Visible = true;

                        // Change to Start Clock on MasterButton
                        MasterButton.Text = "Start Clock";
                        break;
                    }
                case 7:
                    {
                        // start QuestionClock
                        QuestionClock.Start();

                        // disable masterbutton
                        MasterButton.Enabled = false;

                        // Change to Is Correct
                        MasterButton.Text = "Is Correct?";
                        break;
                    }
                case 8:
                    {
                        // stop music
                        My.MyProject.Computer.Audio.Stop();

                        if ((choice ?? "") == (answer ?? ""))
                        {
                            // perform correct
                            correct();

                            // Change to 100 Won
                            MasterButton.Text = "100 Won";

                            // play background music
                            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.Background);
                        }
                        else
                        {
                            // perform incorrect
                            incorrect();

                            // play background music
                            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.Background);
                        }

                        break;
                    }
                case 9:
                    {
                        if ((choice ?? "") == (answer ?? ""))
                        {
                            // First YT Break and Fourth Choice
                            My.MyProject.Forms.FirstSafeHaven.Show();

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
                case 10:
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
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor;

            // choice
            choice = Choice1.Text;

            // check if the clock is less than 30 seconds
            if (seconds < 30)
            {
                // stop QuestiionClock
                QuestionClock.Stop();

                // reset clock to 30
                seconds = 30;
                Clock.Text = Convert.ToString(seconds);

                // restart QuestionClock
                QuestionClock.Start();
            }

            if (change == "Yes")
            {
                // reset rejected answers
                Choice2.BackColor = DefaultBackColor;
                Choice2.ForeColor = DefaultForeColor;
                Choice3.BackColor = DefaultBackColor;
                Choice3.ForeColor = DefaultForeColor;
                Choice4.BackColor = DefaultBackColor;
                Choice4.ForeColor = DefaultForeColor;
                Choice5.BackColor = DefaultBackColor;
                Choice5.ForeColor = DefaultForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor;

                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;

                // show rejected answer if hidden
                switch (choice ?? "")
                {
                    case var @case when @case == (Choice1.Text ?? ""):
                        {
                            Choice1.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Visible = true;
                            break;
                        }
                    case var case1 when case1 == (Choice2.Text ?? ""):
                        {
                            Choice2.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Visible = true;
                            break;
                        }
                    case var case2 when case2 == (Choice3.Text ?? ""):
                        {
                            Choice3.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Visible = true;
                            break;
                        }
                    case var case3 when case3 == (Choice4.Text ?? ""):
                        {
                            Choice4.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Visible = true;
                            break;
                        }
                    case var case4 when case4 == (Choice5.Text ?? ""):
                        {
                            Choice5.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Visible = true;
                            break;
                        }
                }
            }
        }

        private void Choice2_CheckedChanged(object sender, EventArgs e)
        {
            // change choice2 to Blue
            Choice2.BackColor = Color.Blue;
            Choice2.ForeColor = Color.White;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor;

            // choice
            choice = Choice2.Text;

            // check if the clock is less than 30 seconds
            if (seconds < 30)
            {
                // stop QuestiionClock
                QuestionClock.Stop();

                // reset clock to 30
                seconds = 30;
                Clock.Text = Convert.ToString(seconds);

                // restart QuestionClock
                QuestionClock.Start();
            }

            if (change == "Yes")
            {
                // reset rejected answers
                Choice1.BackColor = DefaultBackColor;
                Choice1.ForeColor = DefaultForeColor;
                Choice3.BackColor = DefaultBackColor;
                Choice3.ForeColor = DefaultForeColor;
                Choice4.BackColor = DefaultBackColor;
                Choice4.ForeColor = DefaultForeColor;
                Choice5.BackColor = DefaultBackColor;
                Choice5.ForeColor = DefaultForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor;

                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;

                // show rejected answer if hidden
                switch (choice ?? "")
                {
                    case var @case when @case == (Choice1.Text ?? ""):
                        {
                            Choice1.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Visible = true;
                            break;
                        }
                    case var case1 when case1 == (Choice2.Text ?? ""):
                        {
                            Choice2.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Visible = true;
                            break;
                        }
                    case var case2 when case2 == (Choice3.Text ?? ""):
                        {
                            Choice3.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Visible = true;
                            break;
                        }
                    case var case3 when case3 == (Choice4.Text ?? ""):
                        {
                            Choice4.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Visible = true;
                            break;
                        }
                    case var case4 when case4 == (Choice5.Text ?? ""):
                        {
                            Choice5.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Visible = true;
                            break;
                        }
                }
            }
        }

        private void Choice3_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice3 to Blue
            Choice3.BackColor = Color.Blue;
            Choice3.ForeColor = Color.White;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor;

            // choice
            choice = Choice3.Text;

            // check if the clock is less than 30 seconds
            if (seconds < 30)
            {
                // stop QuestiionClock
                QuestionClock.Stop();

                // reset clock to 30
                seconds = 30;
                Clock.Text = Convert.ToString(seconds);

                // restart QuestionClock
                QuestionClock.Start();
            }

            if (change == "Yes")
            {
                // reset rejected answers
                Choice1.BackColor = DefaultBackColor;
                Choice1.ForeColor = DefaultForeColor;
                Choice2.BackColor = DefaultBackColor;
                Choice2.ForeColor = DefaultForeColor;
                Choice4.BackColor = DefaultBackColor;
                Choice4.ForeColor = DefaultForeColor;
                Choice5.BackColor = DefaultBackColor;
                Choice5.ForeColor = DefaultForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor;

                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;

                // show rejected answer if hidden
                switch (choice ?? "")
                {
                    case var @case when @case == (Choice1.Text ?? ""):
                        {
                            Choice1.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Visible = true;
                            break;
                        }
                    case var case1 when case1 == (Choice2.Text ?? ""):
                        {
                            Choice2.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Visible = true;
                            break;
                        }
                    case var case2 when case2 == (Choice3.Text ?? ""):
                        {
                            Choice3.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Visible = true;
                            break;
                        }
                    case var case3 when case3 == (Choice4.Text ?? ""):
                        {
                            Choice4.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Visible = true;
                            break;
                        }
                    case var case4 when case4 == (Choice5.Text ?? ""):
                        {
                            Choice5.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Visible = true;
                            break;
                        }
                }
            }
        }

        private void Choice4_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice4 to Blue
            Choice4.BackColor = Color.Blue;
            Choice4.ForeColor = Color.White;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor;

            // choice
            choice = Choice4.Text;

            // check if the clock is less than 30 seconds
            if (seconds < 30)
            {
                // stop QuestiionClock
                QuestionClock.Stop();

                // reset clock to 30
                seconds = 30;
                Clock.Text = Convert.ToString(seconds);

                // restart QuestionClock
                QuestionClock.Start();
            }

            if (change == "Yes")
            {
                // reset rejected answers
                Choice1.BackColor = DefaultBackColor;
                Choice1.ForeColor = DefaultForeColor;
                Choice2.BackColor = DefaultBackColor;
                Choice2.ForeColor = DefaultForeColor;
                Choice3.BackColor = DefaultBackColor;
                Choice3.ForeColor = DefaultForeColor;
                Choice5.BackColor = DefaultBackColor;
                Choice5.ForeColor = DefaultForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor;

                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;

                // show rejected answer if hidden
                switch (choice ?? "")
                {
                    case var @case when @case == (Choice1.Text ?? ""):
                        {
                            Choice1.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Visible = true;
                            break;
                        }
                    case var case1 when case1 == (Choice2.Text ?? ""):
                        {
                            Choice2.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Visible = true;
                            break;
                        }
                    case var case2 when case2 == (Choice3.Text ?? ""):
                        {
                            Choice3.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Visible = true;
                            break;
                        }
                    case var case3 when case3 == (Choice4.Text ?? ""):
                        {
                            Choice4.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Visible = true;
                            break;
                        }
                    case var case4 when case4 == (Choice5.Text ?? ""):
                        {
                            Choice5.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Visible = true;
                            break;
                        }
                }
            }
        }

        private void Choice5_CheckedChanged(object sender, EventArgs e)
        {
            // change Choice5 to Blue
            Choice5.BackColor = Color.Blue;
            Choice5.ForeColor = Color.White;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor;
            My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.ForeColor = Choice5.ForeColor;

            // choice
            choice = Choice5.Text;

            // check if the clock is less than 30 seconds
            if (seconds < 30)
            {
                // stop QuestiionClock
                QuestionClock.Stop();

                // reset clock to 30
                seconds = 30;
                Clock.Text = Convert.ToString(seconds);

                // restart QuestionClock
                QuestionClock.Start();
            }

            if (change == "Yes")
            {
                // reset rejected answers
                Choice1.BackColor = DefaultBackColor;
                Choice1.ForeColor = DefaultForeColor;
                Choice2.BackColor = DefaultBackColor;
                Choice2.ForeColor = DefaultForeColor;
                Choice3.BackColor = DefaultBackColor;
                Choice3.ForeColor = DefaultForeColor;
                Choice4.BackColor = DefaultBackColor;
                Choice4.ForeColor = DefaultForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.ForeColor = Choice1.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.BackColor = Choice2.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.ForeColor = Choice2.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.ForeColor = Choice3.ForeColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor;
                My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.ForeColor = Choice4.ForeColor;

                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;

                // show rejected answer if hidden
                switch (choice ?? "")
                {
                    case var @case when @case == (Choice1.Text ?? ""):
                        {
                            Choice1.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Visible = true;
                            break;
                        }
                    case var case1 when case1 == (Choice2.Text ?? ""):
                        {
                            Choice2.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Visible = true;
                            break;
                        }
                    case var case2 when case2 == (Choice3.Text ?? ""):
                        {
                            Choice3.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Visible = true;
                            break;
                        }
                    case var case3 when case3 == (Choice4.Text ?? ""):
                        {
                            Choice4.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Visible = true;
                            break;
                        }
                    case var case4 when case4 == (Choice5.Text ?? ""):
                        {
                            Choice5.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Visible = true;
                            break;
                        }
                }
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
                My.MyProject.Forms.FirstHalfPlayerScreen.Clock.Text = Clock.Text;
            }
            else
            {
                // stop QuestionClock
                QuestionClock.Stop();

                // Enable MasterButton
                MasterButton.Enabled = true;

                // show rejected answer if hidden
                switch (choice ?? "")
                {
                    case var @case when @case == (Choice1.Text ?? ""):
                        {
                            Choice1.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Visible = true;
                            break;
                        }
                    case var case1 when case1 == (Choice2.Text ?? ""):
                        {
                            Choice2.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Visible = true;
                            break;
                        }
                    case var case2 when case2 == (Choice3.Text ?? ""):
                        {
                            Choice3.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Visible = true;
                            break;
                        }
                    case var case3 when case3 == (Choice4.Text ?? ""):
                        {
                            Choice4.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Visible = true;
                            break;
                        }
                    case var case4 when case4 == (Choice5.Text ?? ""):
                        {
                            Choice5.Visible = true;
                            My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Visible = true;
                            break;
                        }
                }
            }
        }

        public void correct()
        {
            switch (choice ?? "")
            {
                case var @case when @case == (Choice1.Text ?? ""):
                    {
                        // turn choice1 to green
                        Choice1.BackColor = Color.Green;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor;
                        break;
                    }
                case var case1 when case1 == (Choice2.Text ?? ""):
                    {
                        // turn choice2 to green
                        Choice2.BackColor = Color.Green;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.BackColor = Choice1.BackColor;
                        break;
                    }
                case var case2 when case2 == (Choice3.Text ?? ""):
                    {
                        // turn choice3 to green
                        Choice3.BackColor = Color.Green;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor;
                        break;
                    }
                case var case3 when case3 == (Choice4.Text ?? ""):
                    {
                        // turn choice4 to green
                        Choice4.BackColor = Color.Green;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor;
                        break;
                    }
                case var case4 when case4 == (Choice5.Text ?? ""):
                    {
                        // turn choice5 to green
                        Choice5.BackColor = Color.Green;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor;
                        break;
                    }
            }
        }

        public void incorrect()
        {
            switch (choice ?? "")
            {
                case var @case when @case == (Choice1.Text ?? ""):
                    {
                        // turn choice1 to red
                        Choice1.BackColor = Color.Red;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.BackColor = Choice1.BackColor;
                        break;
                    }
                case var case1 when case1 == (Choice2.Text ?? ""):
                    {
                        // turn choice2 to red
                        Choice2.BackColor = Color.Red;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.BackColor = Choice1.BackColor;
                        break;
                    }
                case var case2 when case2 == (Choice3.Text ?? ""):
                    {
                        // turn choice3 to red
                        Choice3.BackColor = Color.Red;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.BackColor = Choice3.BackColor;
                        break;
                    }
                case var case3 when case3 == (Choice4.Text ?? ""):
                    {
                        // turn choice4 to red
                        Choice4.BackColor = Color.Red;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.BackColor = Choice4.BackColor;
                        break;
                    }
                case var case4 when case4 == (Choice5.Text ?? ""):
                    {
                        // turn choice5 to red
                        Choice5.BackColor = Color.Red;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.BackColor = Choice5.BackColor;
                        break;
                    }
            }
        }

        private void Accept_Click(object sender, EventArgs e)
        {
            // stop QuestionClock
            QuestionClock.Stop();

            // Enable MasterButton
            MasterButton.Enabled = true;
        }

        private void Reject_Click(object sender, EventArgs e)
        {
            // change change to yes
            change = "yes";

            // hide selected answer
            switch (choice ?? "")
            {
                case var @case when @case == (Choice1.Text ?? ""):
                    {
                        Choice1.Visible = false;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice1.Visible = false;
                        break;
                    }
                case var case1 when case1 == (Choice2.Text ?? ""):
                    {
                        Choice2.Visible = false;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice2.Visible = false;
                        break;
                    }
                case var case2 when case2 == (Choice3.Text ?? ""):
                    {
                        Choice3.Visible = false;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice3.Visible = false;
                        break;
                    }
                case var case3 when case3 == (Choice4.Text ?? ""):
                    {
                        Choice4.Visible = false;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice4.Visible = false;
                        break;
                    }
                case var case4 when case4 == (Choice5.Text ?? ""):
                    {
                        Choice5.Visible = false;
                        My.MyProject.Forms.FirstHalfPlayerScreen.Choice5.Visible = false;
                        break;
                    }
            }
        }

    }
}