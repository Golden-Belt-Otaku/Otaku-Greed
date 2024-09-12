using System;
using System.Media;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    public partial class SecondSafeHaven
    {
        private SoundPlayer player;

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
            player.Stop();
            player = new SoundPlayer(Resources.Background_Music);
            player.PlayLooping();

            // show Questions7and8PlayerScreen
            My.MyProject.Forms.Questions7and8PlayerScreen.Show();
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            // stop audio
            player.Stop();

            // terminator3
            My.MyProject.Forms.Terminator3.Show();

            // hide
            Hide();
        }

        private void EndGame_Click(object sender, EventArgs e)
        {
            //play end theme
            player.Stop();
            player = new SoundPlayer(Resources.Ending_Theme);
            player.PlaySync();


            // PostScript
            Environment.Exit(0);

            // hide
            Hide();
        }
    }
}