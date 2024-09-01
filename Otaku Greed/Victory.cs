using System;
using Microsoft.VisualBasic;

namespace Otaku_Greed
{
    public partial class Victory
    {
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
            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Background_Music, AudioPlayMode.Background);
        }

        private void PlayOn_Click(object sender, EventArgs e)
        {
            // play ending theme
            My.MyProject.Computer.Audio.Play(My.Resources.Resources.Ending_Theme, AudioPlayMode.WaitToComplete);

            // end  the game
            Environment.Exit(0);
        }
    }
}