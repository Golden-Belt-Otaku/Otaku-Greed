using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class Questions5and6PlayerScreen : Form
    {
        public Questions5and6PlayerScreen()
        {
            InitializeComponent();
        }

        private void Questions5and6PlayerScreen_Load(object sender, EventArgs e)
        {
            //transfer Player info
            Player1.Text = Forms.FirstHalfPlayerScreen.Player1.Text;
            Player2.Text = Forms.FirstHalfPlayerScreen.Player2.Text;
            Player3.Text = Forms.FirstHalfPlayerScreen.Player3.Text;
            Player4.Text = Forms.FirstHalfPlayerScreen.Player4.Text;
            Player5.Text = Forms.FirstHalfPlayerScreen.Player5.Text;

            //Hide FirstHalfPlayerScreen
            Forms.FirstHalfPlayerScreen.Hide();
        }
    }
}
