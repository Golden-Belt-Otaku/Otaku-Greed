using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class SecondSafeHaven : Form
    {
        public SecondSafeHaven()
        {
            InitializeComponent();
        }

        private void SecondSafeHaven_Load(object sender, EventArgs e)
        {
            //transfer players
            Player1.Text = Forms.Questions5and6PlayerScreen.Player1.Text;
            Player2.Text = Forms.Questions5and6PlayerScreen.Player2.Text;
            Player3.Text = Forms.Questions5and6PlayerScreen.Player3.Text;
            Player4.Text = Forms.Questions5and6PlayerScreen.Player4.Text;
            Player5.Text = Forms.Questions5and6PlayerScreen.Player5.Text;

            //play background music
            Audio.Play(Properties.Resources.Background_Music, AudioPlayMode.BackgroundLoop);

            //show Questions7and8PlayerScreen
            Forms.Questions7and8PlayerScreen.Show();
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            //stop audio
            Audio.Stop();

            //terminator3
            Forms.Terminator3.Show();

            //hide
            Hide();
        }

        private void EndGame_Click(object sender, EventArgs e)
        {
            //PostScript
            Environment.Exit(0);

            //hide
            Hide();
        }
    }
}
