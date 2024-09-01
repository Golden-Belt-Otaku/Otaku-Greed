using System;

namespace Otaku_Greed
{
    public partial class Questions7and8PlayerScreen
    {
        public Questions7and8PlayerScreen()
        {
            InitializeComponent();
        }
        private void Questions7and8PlayerScreen_Load(object sender, EventArgs e)
        {
            // transfer Player info
            Player1.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.Questions5and6PlayerScreen.Player5.Text;

            // Hide Questions5and6PlayerScreen
            My.MyProject.Forms.Questions5and6PlayerScreen.Hide();
        }
    }
}