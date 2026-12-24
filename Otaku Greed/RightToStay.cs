using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class RightToStay : Form
    {
        internal string[] players = new string[7]; //set players as a string array
        private int count = 0; //declare count as Integer
        private int selection = 0; //declare selection as Integer
        private int buttonCount = 0; //declare buttonCount as Integer

        public RightToStay()
        {
            InitializeComponent();
        }

        private void RightToStay_Load(object sender, EventArgs e)
        {
            //Play Right to Stay Music
            Audio.Stop();
            Audio.Play(Properties.Resources.Right_to_Stay, AudioPlayMode.BackgroundLoop);

            //pool order
            Pool1.Text = players[0];
            Pool2.Text = players[1];
            Pool3.Text = players[2];
            Pool4.Text = players[3];
            Pool5.Text = players[4];
            Pool6.Text = players[5];

            //Close opening
            Forms.Opening.Close();
        }

        private void MasterButton_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            if (count == 1)
            {
                //show boxes
                ButtonA.Visible = true;
                ButtonB.Visible = true;
                ButtonC.Visible = true;
                ButtonD.Visible = true;
                ButtonE.Visible = true;
                ButtonF.Visible = true;

                //show Lables
                LabelA.Visible = true;
                LabelB.Visible = true;
                LabelC.Visible = true;
                LabelD.Visible = true;
                LabelE.Visible = true;
                LabelF.Visible = true;

                //show FirstHalfPlayerScreen Labels
                Forms.FirstHalfPlayerScreen.RightToStayA.Visible = true;
                Forms.FirstHalfPlayerScreen.RightToStayB.Visible = true;
                Forms.FirstHalfPlayerScreen.RightToStayC.Visible = true;
                Forms.FirstHalfPlayerScreen.RightToStayD.Visible = true;
                Forms.FirstHalfPlayerScreen.RightToStayE.Visible = true;
                Forms.FirstHalfPlayerScreen.RightToStayF.Visible = true;

                //disable MasterButton
                MasterButton.Enabled = false;
            }
            else
            {
                //reset buttonCount to Zero
                buttonCount = 0;
            }

            if (ButtonA.Visible == false)
            {
                //hide LabelA
                LabelA.Visible = false;
            }

            if (ButtonB.Visible == false)
            {
                //hide LabelB
                LabelB.Visible = false;
            }

            if (ButtonC.Visible == false)
            {
                //hide LabelC
                LabelC.Visible = false;
            }

            if (ButtonD.Visible == false)
            {
                //hide LabelD
                LabelD.Visible = false;
            }

            if (ButtonE.Visible == false)
            {
                //hide LabelE
                LabelE.Visible = false;
            }

            if (ButtonF.Visible == false)
            {
                //hide LabelF
                LabelF.Visible = false;
            }

            switch (count)
            {
                case 2:
                    //disable MasterButton
                    MasterButton.Enabled = false;
                    break;
                case 3:
                    //disable MasterButton
                    MasterButton.Enabled = false;
                    break;
                case 4:
                    //disable MasterButton
                    MasterButton.Enabled = false;
                    break;
                case 5:
                    //disable MasterButton
                    MasterButton.Enabled = false;
                    break;
                case 6:
                    //disable MasterButton
                    MasterButton.Enabled = false;
                    break;
                case 7:
                    //transfer data to Team Labels
                    Forms.FirstHalfPlayerScreen.Player1.Text = Forms.FirstHalfPlayerScreen.team[0];
                    Forms.FirstHalfPlayerScreen.Player2.Text = Forms.FirstHalfPlayerScreen.team[1];
                    Forms.FirstHalfPlayerScreen.Player3.Text = Forms.FirstHalfPlayerScreen.team[2];
                    Forms.FirstHalfPlayerScreen.Player4.Text = Forms.FirstHalfPlayerScreen.team[3];
                    Forms.FirstHalfPlayerScreen.Player5.Text = Forms.FirstHalfPlayerScreen.team[4];

                    //open mainrules
                    Forms.MainRules.Show();
                    break;
            }
        }

        private void ButtonA_Click(object sender, EventArgs e)
        {
            //add one to button count
            buttonCount += 1;

            //check the button count
            //hide button
            ButtonA.Visible = false;

            //transfer data
            Forms.FirstHalfPlayerScreen.RightToStayA.Text = LabelA.Text;

            if (LabelA.Text != "6")
            {
                switch (count)
                {
                    case 1:
                        switch (LabelA.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool1.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool1.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool1.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool1.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool1.Text;
                                break;
                        }
                        break;
                    case 2:
                        switch (LabelA.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool2.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool2.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool2.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool2.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool2.Text;
                                break;
                        }
                        break;
                    case 3:
                        switch (LabelA.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool3.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool3.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool3.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool3.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool3.Text;
                                break;
                        }
                        break;
                    case 4:
                        switch (LabelA.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool4.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool4.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool4.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool4.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool4.Text;
                                break;
                        }
                        break;
                    case 5:
                        switch (LabelA.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool5.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool5.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool5.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool5.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool5.Text;
                                break;
                        }
                        break;
                    case 6:
                        switch (LabelA.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool6.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool6.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool6.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool6.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool6.Text;
                                break;
                        }
                        break;
                }
            }

            //enable MasterButton
            MasterButton.Enabled = true;
        }

        private void ButtonB_Click(object sender, EventArgs e)
        {
            //add one to button count
            buttonCount += 1;

            //hide button
            ButtonB.Visible = false;

            //transfer data
            Forms.FirstHalfPlayerScreen.RightToStayB.Text = LabelB.Text;

            if (LabelB.Text != "6")
            {
                switch (count)
                {
                    case 1:
                        switch (LabelB.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool1.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool1.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool1.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool1.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool1.Text;
                                break;
                        }
                        break;
                    case 2:
                        switch (LabelB.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool2.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool2.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool2.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool2.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool2.Text;
                                break;
                        }
                        break;
                    case 3:
                        switch (LabelB.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool3.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool3.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool3.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool3.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool3.Text;
                                break;
                        }
                        break;
                    case 4:
                        switch (LabelB.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool4.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool4.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool4.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool4.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool4.Text;
                                break;
                        }
                        break;
                    case 5:
                        switch (LabelB.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool5.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool5.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool5.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool5.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool5.Text;
                                break;
                        }
                        break;
                    case 6:
                        switch (LabelB.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool6.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool6.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool6.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool6.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool6.Text;
                                break;
                        }
                        break;
                }
            }

            //enable MasterButton
            MasterButton.Enabled = true;
        }

        private void ButtonC_Click(object sender, EventArgs e)
        {
            //add one to button count
            buttonCount += 1;

            //hide button
            ButtonC.Visible = false;

            //transfer data
            Forms.FirstHalfPlayerScreen.RightToStayC.Text = LabelC.Text;

            if (LabelC.Text != "6")
            {
                switch (count)
                {
                    case 1:
                        switch (LabelC.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool1.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool1.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool1.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool1.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool1.Text;
                                break;
                        }
                        break;
                    case 2:
                        switch (LabelC.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool2.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool2.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool2.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool2.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool2.Text;
                                break;
                        }
                        break;
                    case 3:
                        switch (LabelC.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool3.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool3.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool3.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool3.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool3.Text;
                                break;
                        }
                        break;
                    case 4:
                        switch (LabelC.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool4.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool4.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool4.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool4.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool4.Text;
                                break;
                        }
                        break;
                    case 5:
                        switch (LabelC.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool5.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool5.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool5.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool5.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool5.Text;
                                break;
                        }
                        break;
                    case 6:
                        switch (LabelC.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool6.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool6.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool6.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool6.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool6.Text;
                                break;
                        }
                        break;
                }
            }

            //enable MasterButton
            MasterButton.Enabled = true;
        }

        private void ButtonD_Click(object sender, EventArgs e)
        {
            //add one to button count
            buttonCount += 1;

            //hide button
            ButtonD.Visible = false;

            //transfer data
            Forms.FirstHalfPlayerScreen.RightToStayD.Text = LabelD.Text;

            if (LabelD.Text != "6")
            {
                switch (count)
                {
                    case 1:
                        switch (LabelD.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool1.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool1.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool1.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool1.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool1.Text;
                                break;
                        }
                        break;
                    case 2:
                        switch (LabelD.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool2.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool2.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool2.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool2.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool2.Text;
                                break;
                        }
                        break;
                    case 3:
                        switch (LabelD.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool3.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool3.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool3.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool3.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool3.Text;
                                break;
                        }
                        break;
                    case 4:
                        switch (LabelD.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool4.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool4.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool4.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool4.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool4.Text;
                                break;
                        }
                        break;
                    case 5:
                        switch (LabelD.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool5.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool5.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool5.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool5.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool5.Text;
                                break;
                        }
                        break;
                    case 6:
                        switch (LabelD.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool6.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool6.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool6.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool6.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool6.Text;
                                break;
                        }
                        break;
                }
            }

            //enable MasterButton
            MasterButton.Enabled = true;
        }

        private void ButtonE_Click(object sender, EventArgs e)
        {
            //add one to button count
            buttonCount += 1;

            //hide button
            ButtonE.Visible = false;

            //transfer data
            Forms.FirstHalfPlayerScreen.RightToStayE.Text = LabelE.Text;

            if (LabelE.Text != "6")
            {
                switch (count)
                {
                    case 1:
                        switch (LabelE.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool1.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool1.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool1.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool1.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool1.Text;
                                break;
                        }
                        break;
                    case 2:
                        switch (LabelE.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool2.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool2.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool2.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool2.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool2.Text;
                                break;
                        }
                        break;
                    case 3:
                        switch (LabelE.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool3.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool3.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool3.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool3.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool3.Text;
                                break;
                        }
                        break;
                    case 4:
                        switch (LabelE.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool4.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool4.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool4.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool4.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool4.Text;
                                break;
                        }
                        break;
                    case 5:
                        switch (LabelE.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool5.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool5.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool5.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool5.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool5.Text;
                                break;
                        }
                        break;
                    case 6:
                        switch (LabelE.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool6.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool6.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool6.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool6.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool6.Text;
                                break;
                        }
                        break;
                }
            }

            //enable MasterButton
            MasterButton.Enabled = true;
        }

        private void ButtonF_Click(object sender, EventArgs e)
        {
            //add one to button count
            buttonCount += 1;

            //hide button
            ButtonF.Visible = false;

            //transfer data
            Forms.FirstHalfPlayerScreen.RightToStayF.Text = LabelF.Text;

            if (LabelF.Text != "6")
            {
                switch (count)
                {
                    case 1:
                        switch (LabelF.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool1.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool1.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool1.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool1.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool1.Text;
                                break;
                        }
                        break;
                    case 2:
                        switch (LabelF.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool2.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool2.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool2.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool2.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool2.Text;
                                break;
                        }
                        break;
                    case 3:
                        switch (LabelF.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool3.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool3.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool3.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool3.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool3.Text;
                                break;
                        }
                        break;
                    case 4:
                        switch (LabelF.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool4.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool4.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool4.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool4.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool4.Text;
                                break;
                        }
                        break;
                    case 5:
                        switch (LabelF.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool5.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool5.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool5.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool5.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool5.Text;
                                break;
                        }
                        break;
                    case 6:
                        switch (LabelF.Text)
                        {
                            case "1":
                                Forms.FirstHalfPlayerScreen.team[0] = Pool6.Text;
                                break;
                            case "2":
                                Forms.FirstHalfPlayerScreen.team[1] = Pool6.Text;
                                break;
                            case "3":
                                Forms.FirstHalfPlayerScreen.team[2] = Pool6.Text;
                                break;
                            case "4":
                                Forms.FirstHalfPlayerScreen.team[3] = Pool6.Text;
                                break;
                            case "5":
                                Forms.FirstHalfPlayerScreen.team[4] = Pool6.Text;
                                break;
                        }
                        break;
                }
            }

            //enable MasterButton
            MasterButton.Enabled = true;
        }
    }
}
