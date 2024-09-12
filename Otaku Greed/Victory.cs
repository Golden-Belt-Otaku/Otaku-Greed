using System;
using System.Media;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    public partial class Victory
    {
        private SoundPlayer player;

        public Victory()
        {
            InitializeComponent();
        }
        private void Victory_Load(object sender, EventArgs e)
        {
            // transfer players
            Player1.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.Questions7and8PlayerScreen.Player5.Text;

            // play background music
            player.Stop();
            player = new SoundPlayer(Resources.Background_Music);
            player.Play();
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            //play end theme
            player.Stop();
            player = new SoundPlayer(Resources.Ending_Theme);
            player.PlaySync();

            // end  the game
            Environment.Exit(0);
        }
    }
}