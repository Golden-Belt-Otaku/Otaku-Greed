using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class Opening : Form
    {
        internal string[] players = new string[7]; //set players as a string array
        private int count = 0; //declare count as Integer

        public Opening()
        {
            InitializeComponent();
        }

        private void Opening_Load(object sender, EventArgs e)
        {
            //close welcome
            Forms.Welcome.Close();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            //add one to count
            count += 1;

            //check if count is at 7
            if (count == 8)
            {
                Forms.RightToStay.Show();
            }
            else
            {
                //perform annouce player
                annoucePlayer();
            }
        }

        public void annoucePlayer()
        {
            switch (count)
            {
                case 0:
                    //play opeining theme
                    Audio.Play(Properties.Resources.Ending_Theme, AudioPlayMode.Background);
                    break;
                case 1:
                    //play theme song
                    Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.BackgroundLoop);

                    //show opening script
                    OpeningScript.Visible = true;
                    break;
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                    //show openingscript
                    OpeningScript.Visible = true;
                    break;
            }
        }

    }
}
