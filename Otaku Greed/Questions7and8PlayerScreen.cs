using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class Questions7and8PlayerScreen : Form
    {
        public Questions7and8PlayerScreen()
        {
            InitializeComponent();
        }

        private void Questions7and8PlayerScreen_Load(object sender, EventArgs e)
        {
            //transfer Player info
            Player1.Text = Forms.Questions5and6PlayerScreen.Player1.Text;
            Player2.Text = Forms.Questions5and6PlayerScreen.Player2.Text;
            Player3.Text = Forms.Questions5and6PlayerScreen.Player3.Text;
            Player4.Text = Forms.Questions5and6PlayerScreen.Player4.Text;
            Player5.Text = Forms.Questions5and6PlayerScreen.Player5.Text;

            //Hide Questions5and6PlayerScreen
            Forms.Questions5and6PlayerScreen.Hide();
        }
    }
}
