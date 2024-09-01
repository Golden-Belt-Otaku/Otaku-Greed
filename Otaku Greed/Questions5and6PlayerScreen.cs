using System;

namespace Otaku_Greed
{
    public partial class Questions5and6PlayerScreen
    {
        public Questions5and6PlayerScreen()
        {
            InitializeComponent();
        }
        private void Questions5and6PlayerScreen_Load(object sender, EventArgs e)
        {
            // transfer Player info
            Player1.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player1.Text;
            Player2.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player2.Text;
            Player3.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player3.Text;
            Player4.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player4.Text;
            Player5.Text = My.MyProject.Forms.FirstHalfPlayerScreen.Player5.Text;

            // Hide FirstHalfPlayerScreen
            My.MyProject.Forms.FirstHalfPlayerScreen.Hide();
        }
    }
}