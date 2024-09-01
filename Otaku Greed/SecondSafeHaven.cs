using System;
using Microsoft.VisualBasic;

namespace Otaku_Greed
{
    public partial class SecondSafeHaven
    {
        public SecondSafeHaven()
        {
            InitializeComponent();
        }
        private void SecondSafeHaven_Load(object sender, EventArgs e)
        {
            // transfer players
            Player1.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player5.Text;

            // play background music
            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.BackgroundLoop);

            // show Questions7and8PlayerScreen
            My.MyProject.Forms.Questions7and8PlayerScreen.Show();
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            // stop audio
            My.MyProject.Computer.Audio.Stop();

            // terminator3
            My.MyProject.Forms.Terminator3.Show();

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