using System;
using Microsoft.VisualBasic;

namespace Otaku_Greed
{
    public partial class TwoHundrandWon
    {
        public TwoHundrandWon()
        {
            InitializeComponent();
        }
        private void TwoHundrandWon_Load(object sender, EventArgs e)
        {
            // transfer players
            Player1.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player5.Text;

            // play background music
            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.BackgroundLoop);
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            // stop music
            My.MyProject.Computer.Audio.Stop();

            // terminator2
            My.MyProject.Forms.Terminator2.Show();

            // hide
            Hide();
        }

        private void EndGame_Click(object sender, EventArgs e)
        {
            // PostScript
            Environment.Exit(0);

            // hide
            Hide();
        }
    }
}