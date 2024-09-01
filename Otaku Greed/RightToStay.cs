using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Otaku_Greed
{
    public partial class RightToStay
    {
        internal string[] players = new string[7]; // set players as a string array
        private int count = 0; // declare count as Integer
        private int selection = 0; // declare selection as Integer
        private int buttonCount = 0; // declare buttonCount as Integer

        public RightToStay()
        {
            InitializeComponent();
        }

        private void RightToStay_Load(object sender, EventArgs e)
        {
            // Play Right to Stay Music
            My.MyProject.Computer.Audio.Stop();
            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Right_to_Stay, AudioPlayMode.BackgroundLoop);
        }

        private void Script_Click(object sender, EventArgs e)
        {
            // close the opening window
            My.MyProject.Forms.Opening.Close();

            var random = new Random();
            selection = random.Next(1, 7);

            LabelA.Text = Convert.ToString(selection);

            do
                selection = random.Next(1, 7);
            while (selection == Conversions.ToInteger(LabelA.Text));

            LabelB.Text = Convert.ToString(selection);

            do
                selection = random.Next(1, 7);
            while (!(selection != Conversions.ToInteger(LabelA.Text) & selection != Conversions.ToInteger(LabelB.Text)));

            LabelC.Text = Convert.ToString(selection);

            do
                selection = random.Next(1, 7);
            while (!(selection != Conversions.ToInteger(LabelA.Text) & selection != Conversions.ToInteger(LabelB.Text) & selection != Conversions.ToInteger(LabelC.Text)));

            LabelD.Text = Convert.ToString(selection);

            do
                selection = random.Next(1, 7);
            while (!(selection != Conversions.ToInteger(LabelA.Text) & selection != Conversions.ToInteger(LabelB.Text) & selection != Conversions.ToInteger(LabelC.Text) & selection != Conversions.ToInteger(LabelD.Text)));

            LabelE.Text = Convert.ToString(selection);

            do
                selection = random.Next(1, 7);
            while (!(selection != Conversions.ToInteger(LabelA.Text) & selection != Conversions.ToInteger(LabelB.Text) & selection != Conversions.ToInteger(LabelC.Text) & selection != Conversions.ToInteger(LabelD.Text) & selection != Conversions.ToInteger(LabelE.Text)));

            LabelF.Text = Convert.ToString(selection);
        }


        private void MasterButton_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            if (count == 1)
            {
                // replace Script text with the following
                Script.Text = players[0] + ", you will start the Right to Stay game. Please pick a letter.";

                // show boxes
                ButtonA.Visible = true;
                ButtonB.Visible = true;
                ButtonC.Visible = true;
                ButtonD.Visible = true;
                ButtonE.Visible = true;
                ButtonF.Visible = true;

                // show Lables
                LabelA.Visible = true;
                LabelB.Visible = true;
                LabelC.Visible = true;
                LabelD.Visible = true;
                LabelE.Visible = true;
                LabelF.Visible = true;

                // show FirstHalfPlayerScreen Labels
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayA.Visible = true;
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayB.Visible = true;
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayC.Visible = true;
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayD.Visible = true;
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayE.Visible = true;
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayF.Visible = true;

                // disable MasterButton
                MasterButton.Enabled = false;
            }
            else
            {
                // reset buttonCount to Zero
                buttonCount = 0;
            }

            if (ButtonA.Visible == false)
            {
                // hide LabelA
                LabelA.Visible = false;
            }

            if (ButtonB.Visible == false)
            {
                // hide LabelB
                LabelB.Visible = false;
            }

            if (ButtonC.Visible == false)
            {
                // hide LabelC
                LabelC.Visible = false;
            }

            if (ButtonD.Visible == false)
            {
                // hide LabelD
                LabelD.Visible = false;
            }

            if (ButtonE.Visible == false)
            {
                // hide LabelE
                LabelE.Visible = false;
            }

            if (ButtonF.Visible == false)
            {
                // hide LabelF
                LabelF.Visible = false;
            }

            switch (count)
            {
                case 2:
                    {
                        Script.Text = "Next up Is " + players[1] + ". Please pick a letter.";

                        // disable MasterButton
                        MasterButton.Enabled = false;
                        break;
                    }
                case 3:
                    {
                        Script.Text = "Next up Is " + players[2] + ". Please pick a letter.";

                        // disable MasterButton
                        MasterButton.Enabled = false;
                        break;
                    }
                case 4:
                    {
                        Script.Text = "Next up Is " + players[3] + ". Please pick a letter.";

                        // disable MasterButton
                        MasterButton.Enabled = false;
                        break;
                    }
                case 5:
                    {
                        Script.Text = "Last one picking is" + players[4] + "." + Environment.NewLine + "(One of you will play. The other will go back into" + Environment.NewLine + "the Right to Stay pool for the Second Game time permitting.)" + Environment.NewLine + "Please pick a letter.";

                        // disable MasterButton
                        MasterButton.Enabled = false;
                        break;
                    }
                case 6:
                    {
                        Script.Text = players[5] + ", you got letter _____.";

                        // disable MasterButton
                        MasterButton.Enabled = false;
                        break;
                    }
                case 7:
                    {
                        Script.Text = "We got our players." + Environment.NewLine + "Otaku fans, this is your team for Otaku Greed.";
                        break;
                    }
                case 8:
                    {
                        // transfer data to Team Labels
                        My.MyProject.Forms.FirstHalfPlayerScreen.Player1.Text = My.MyProject.Forms.FirstHalfPlayerScreen.team[0];
                        My.MyProject.Forms.FirstHalfPlayerScreen.Player2.Text = My.MyProject.Forms.FirstHalfPlayerScreen.team[1];
                        My.MyProject.Forms.FirstHalfPlayerScreen.Player3.Text = My.MyProject.Forms.FirstHalfPlayerScreen.team[2];
                        My.MyProject.Forms.FirstHalfPlayerScreen.Player4.Text = My.MyProject.Forms.FirstHalfPlayerScreen.team[3];
                        My.MyProject.Forms.FirstHalfPlayerScreen.Player5.Text = My.MyProject.Forms.FirstHalfPlayerScreen.team[5];

                        // open mainrules
                        My.MyProject.Forms.MainRules.Show();
                        break;
                    }
            }
        }

        private void ButtonA_Click(object sender, EventArgs e)
        {
            // add one to button count
            buttonCount += 1;

            // check the button count
            if (buttonCount == 1)
            {
                Script.Text = "Let’s see what is behind Letter A.";
            }
            else
            {
                // hide button
                ButtonA.Visible = false;

                // transfer data
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayA.Text = LabelA.Text;

                switch (LabelA.Text ?? "")
                {
                    case "1":
                        {
                            Script.Text = "It’s Number 1. You are the team captain. " + Environment.NewLine + "Your seat at position number 1 in the center.";
                            break;
                        }
                    case "2":
                        {
                            Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center.";
                            break;
                        }
                    case "3":
                        {
                            Script.Text = "It’s Number 3. Your seat at position number 3 on the far left.";
                            break;
                        }
                    case "4":
                        {
                            Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center.";
                            break;
                        }
                    case "5":
                        {
                            Script.Text = "It’s Number 5. Your seat at position number 5 on the far left.";
                            break;
                        }
                    case "6":
                        {
                            Script.Text = "It’s Number 6. You are out of this Right to Stay Game.";
                            break;
                        }
                }

                if (LabelA.Text != "6")
                {
                    switch (count)
                    {
                        case 1:
                            {
                                switch (LabelA.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[0];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[0];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[0];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[0];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[0];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 2:
                            {
                                switch (LabelA.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[1];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[1];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[1];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[1];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[1];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 3:
                            {
                                switch (LabelA.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[2];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[2];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[2];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[2];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[2];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 4:
                            {
                                switch (LabelA.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[3];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[3];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[3];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[3];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[3];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 5:
                            {
                                switch (LabelA.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[4];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[4];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[4];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[4];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[4];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 6:
                            {
                                switch (LabelA.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[5];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[5];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[5];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[5];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[5];
                                            break;
                                        }
                                }

                                break;
                            }
                    }
                }

                // enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void ButtonB_Click(object sender, EventArgs e)
        {
            // add one to button count
            buttonCount += 1;

            // check the button count
            if (buttonCount == 1)
            {
                Script.Text = "Let’s see what is behind Letter B.";
            }
            else
            {
                // hide button
                ButtonB.Visible = false;

                // transfer data
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayB.Text = LabelB.Text;

                switch (LabelB.Text ?? "")
                {
                    case "1":
                        {
                            Script.Text = "It’s Number 1. You are the team captain. " + Environment.NewLine + "Your seat at position number 1 in the center.";
                            break;
                        }
                    case "2":
                        {
                            Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center.";
                            break;
                        }
                    case "3":
                        {
                            Script.Text = "It’s Number 3. Your seat at position number 3 on the far left.";
                            break;
                        }
                    case "4":
                        {
                            Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center.";
                            break;
                        }
                    case "5":
                        {
                            Script.Text = "It’s Number 5. Your seat at position number 5 on the far left.";
                            break;
                        }
                    case "6":
                        {
                            Script.Text = "It’s Number 6. You are out of this Right to Stay Game.";
                            break;
                        }
                }

                if (LabelB.Text != "6")
                {
                    switch (count)
                    {
                        case 1:
                            {
                                switch (LabelB.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[0];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[0];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[0];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[0];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[0];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 2:
                            {
                                switch (LabelB.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[1];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[1];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[1];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[1];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[1];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 3:
                            {
                                switch (LabelB.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[2];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[2];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[2];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[2];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[2];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 4:
                            {
                                switch (LabelB.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[3];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[3];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[3];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[3];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[3];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 5:
                            {
                                switch (LabelB.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[4];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[4];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[4];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[4];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[4];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 6:
                            {
                                switch (LabelB.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[5];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[5];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[5];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[5];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[5];
                                            break;
                                        }
                                }

                                break;
                            }
                    }
                }

                // enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void ButtonC_Click(object sender, EventArgs e)
        {
            // add one to button count
            buttonCount += 1;

            // check the button count
            if (buttonCount == 1)
            {
                Script.Text = "Let’s see what is behind Letter C.";
            }
            else
            {
                // hide button
                ButtonC.Visible = false;

                // transfer data
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayC.Text = LabelC.Text;

                switch (LabelC.Text ?? "")
                {
                    case "1":
                        {
                            Script.Text = "It’s Number 1. You are the team captain. " + Environment.NewLine + "Your seat at position number 1 in the center.";
                            break;
                        }
                    case "2":
                        {
                            Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center.";
                            break;
                        }
                    case "3":
                        {
                            Script.Text = "It’s Number 3. Your seat at position number 3 on the far left.";
                            break;
                        }
                    case "4":
                        {
                            Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center.";
                            break;
                        }
                    case "5":
                        {
                            Script.Text = "It’s Number 5. Your seat at position number 5 on the far left.";
                            break;
                        }
                    case "6":
                        {
                            Script.Text = "It’s Number 6. You are out of this Right to Stay Game.";
                            break;
                        }
                }


                if (LabelC.Text != "6")
                {
                    switch (count)
                    {
                        case 1:
                            {
                                switch (LabelC.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[0];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[0];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[0];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[0];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[0];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 2:
                            {
                                switch (LabelC.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[1];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[1];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[1];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[1];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[1];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 3:
                            {
                                switch (LabelC.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[2];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[2];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[2];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[2];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[2];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 4:
                            {
                                switch (LabelC.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[3];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[3];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[3];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[3];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[3];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 5:
                            {
                                switch (LabelC.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[4];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[4];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[4];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[4];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[4];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 6:
                            {
                                switch (LabelC.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[5];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[5];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[5];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[5];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[5];
                                            break;
                                        }
                                }

                                break;
                            }
                    }
                }

                // enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void ButtonD_Click(object sender, EventArgs e)
        {
            // add one to button count
            buttonCount += 1;

            // check the button count
            if (buttonCount == 1)
            {
                Script.Text = "Let’s see what is behind Letter D.";
            }
            else
            {
                // hide button
                ButtonD.Visible = false;

                // transfer data
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayD.Text = LabelD.Text;

                switch (LabelD.Text ?? "")
                {
                    case "1":
                        {
                            Script.Text = "It’s Number 1. You are the team captain. " + Environment.NewLine + "Your seat at position number 1 in the center.";
                            break;
                        }
                    case "2":
                        {
                            Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center.";
                            break;
                        }
                    case "3":
                        {
                            Script.Text = "It’s Number 3. Your seat at position number 3 on the far left.";
                            break;
                        }
                    case "4":
                        {
                            Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center.";
                            break;
                        }
                    case "5":
                        {
                            Script.Text = "It’s Number 5. Your seat at position number 5 on the far left.";
                            break;
                        }
                    case "6":
                        {
                            Script.Text = "It’s Number 6. You are out of this Right to Stay Game.";
                            break;
                        }
                }


                if (LabelD.Text != "6")
                {
                    switch (count)
                    {
                        case 1:
                            {
                                switch (LabelD.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[0];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[0];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[0];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[0];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[0];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 2:
                            {
                                switch (LabelD.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[1];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[1];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[1];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[1];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[1];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 3:
                            {
                                switch (LabelD.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[2];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[2];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[2];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[2];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[2];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 4:
                            {
                                switch (LabelD.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[3];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[3];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[3];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[3];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[3];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 5:
                            {
                                switch (LabelD.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[4];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[4];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[4];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[4];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[4];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 6:
                            {
                                switch (LabelD.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[5];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[5];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[5];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[5];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[5];
                                            break;
                                        }
                                }

                                break;
                            }
                    }
                }

                // enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void ButtonE_Click(object sender, EventArgs e)
        {
            // add one to button count
            buttonCount += 1;

            // check the button count
            if (buttonCount == 1)
            {
                Script.Text = "Let’s see what is behind Letter E.";
            }
            else
            {
                // hide button
                ButtonE.Visible = false;

                // transfer data
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayE.Text = LabelE.Text;

                switch (LabelE.Text ?? "")
                {
                    case "1":
                        {
                            Script.Text = "It’s Number 1. You are the team captain. " + Environment.NewLine + "Your seat at position number 1 in the center.";
                            break;
                        }
                    case "2":
                        {
                            Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center.";
                            break;
                        }
                    case "3":
                        {
                            Script.Text = "It’s Number 3. Your seat at position number 3 on the far left.";
                            break;
                        }
                    case "4":
                        {
                            Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center.";
                            break;
                        }
                    case "5":
                        {
                            Script.Text = "It’s Number 5. Your seat at position number 5 on the far left.";
                            break;
                        }
                    case "6":
                        {
                            Script.Text = "It’s Number 6. You are out of this Right to Stay Game.";
                            break;
                        }
                }

                if (LabelE.Text != "6")
                {
                    switch (count)
                    {
                        case 1:
                            {
                                switch (LabelE.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[0];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[0];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[0];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[0];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[0];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 2:
                            {
                                switch (LabelE.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[1];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[1];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[1];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[1];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[1];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 3:
                            {
                                switch (LabelE.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[2];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[2];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[2];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[2];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[2];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 4:
                            {
                                switch (LabelE.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[3];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[3];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[3];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[3];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[3];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 5:
                            {
                                switch (LabelE.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[4];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[4];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[4];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[4];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[4];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 6:
                            {
                                switch (LabelE.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[5];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[5];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[5];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[5];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[5];
                                            break;
                                        }
                                }

                                break;
                            }
                    }
                }

                // enable MasterButton
                MasterButton.Enabled = true;
            }
        }

        private void ButtonF_Click(object sender, EventArgs e)
        {
            // add one to button count
            buttonCount += 1;

            // check the button count
            if (buttonCount == 1)
            {
                Script.Text = "Let’s see what is behind Letter F.";
            }
            else
            {
                // hide button
                ButtonF.Visible = false;

                // transfer data
                My.MyProject.Forms.FirstHalfPlayerScreen.RightToStayF.Text = LabelF.Text;

                switch (LabelF.Text ?? "")
                {
                    case "1":
                        {
                            Script.Text = "It’s Number 1. You are the team captain. " + Environment.NewLine + "Your seat at position number 1 in the center.";
                            break;
                        }
                    case "2":
                        {
                            Script.Text = "It’s Number 2. Your seat at position number 2 on the left of center.";
                            break;
                        }
                    case "3":
                        {
                            Script.Text = "It’s Number 3. Your seat at position number 3 on the far left.";
                            break;
                        }
                    case "4":
                        {
                            Script.Text = "It’s Number 4. Your seat at position number 4 on the right of center.";
                            break;
                        }
                    case "5":
                        {
                            Script.Text = "It’s Number 5. Your seat at position number 5 on the far left.";
                            break;
                        }
                    case "6":
                        {
                            Script.Text = "It’s Number 6. You are out of this Right to Stay Game.";
                            break;
                        }
                }

                if (LabelF.Text != "6")
                {
                    switch (count)
                    {
                        case 1:
                            {
                                switch (LabelF.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[0];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[0];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[0];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[0];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[0];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 2:
                            {
                                switch (LabelF.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[1];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[1];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[1];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[1];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[1];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 3:
                            {
                                switch (LabelF.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[2];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[2];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[2];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[2];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[2];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 4:
                            {
                                switch (LabelF.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[3];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[3];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[3];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[3];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[3];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 5:
                            {
                                switch (LabelF.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[4];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[4];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[4];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[4];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[4];
                                            break;
                                        }
                                }

                                break;
                            }
                        case 6:
                            {
                                switch (LabelF.Text ?? "")
                                {
                                    case "1":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[0] = players[5];
                                            break;
                                        }
                                    case "2":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[1] = players[5];
                                            break;
                                        }
                                    case "3":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[2] = players[5];
                                            break;
                                        }
                                    case "4":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[3] = players[5];
                                            break;
                                        }
                                    case "5":
                                        {
                                            My.MyProject.Forms.FirstHalfPlayerScreen.team[4] = players[5];
                                            break;
                                        }
                                }

                                break;
                            }
                    }
                }

                // enable MasterButton
                MasterButton.Enabled = true;
            }
        }
    }
}