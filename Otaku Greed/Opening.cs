using System;
using Microsoft.VisualBasic;

namespace Otaku_Greed
{
    public partial class Opening
    {
        internal string[] players = new string[7]; // set players as a string array
        private int count = 0; // declare count as Integer

        public Opening()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            // add one to count
            count += 1;

            // check if count is at 7
            if (count == 8)
            {
                My.MyProject.Forms.RightToStay.Show();
            }
            else
            {
                // perform annouce player
                annoucePlayer();
            }
        }

        public void annoucePlayer()
        {
            switch (count)
            {
                case 0:
                    {
                        // play opeining theme
                        My.MyProject.Computer.Audio.Play(My.Resources.Resources.Ending_Theme, AudioPlayMode.Background);
                        break;
                    }
                case 1:
                    {
                        // play theme song
                        My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.BackgroundLoop);

                        // show opening script
                        OpeningScript.Visible = true;
                        break;
                    }
                case var @case when 2 <= @case && @case <= 7:
                    {
                        // show openingscript
                        OpeningScript.Visible = true;
                        break;
                    }
            }
        }
    }
}