using System;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class Welcome : Form
    {
        public Welcome()
        {
            InitializeComponent();
        }

        private void EnterPlayers_Click(object sender, EventArgs e)
        {
            EnterPlayersFile.Title = "Player File";
            EnterPlayersFile.Filter = "Text Files|*.txt";

            //show topic open file box
            EnterPlayersFile.ShowDialog();
        }

        private void Quit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void EnterPlayersFile_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            //load up players array
            EnterPlayersFile.OpenFile();

            //read the topic file names
            Forms.RightToStay.players = System.IO.File.ReadAllLines(EnterPlayersFile.FileName);

            //show the opening and player windows
            Forms.Opening.Show();
            Forms.FirstHalfPlayerScreen.Show();
        }
    }
}
