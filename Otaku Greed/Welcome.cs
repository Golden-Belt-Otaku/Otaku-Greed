using Otaku_Greed.My.Resources;
using System;
using System.Windows.Forms;

namespace Otaku_Greed
{
    public partial class Welcome
    {
        public Welcome()
        {
            InitializeComponent();
        }
        private void EnterPlayers_Click(object sender, EventArgs e)
        {
            EnterPlayersFile.Title = "Player File";
            EnterPlayersFile.Filter = "Text Files|*.txt";

            // show topic open file box
            EnterPlayersFile.ShowDialog();
        }

        private void Quit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void EnterPlayersFile_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
            // load up players array
            EnterPlayersFile.OpenFile();

            // read the topic file names
            My.MyProject.Forms.Opening.players = System.IO.File.ReadAllLines(EnterPlayersFile.FileName);

            // show the opening and player windows
            My.MyProject.Forms.Opening.Show();
            My.MyProject.Forms.FirstHalfPlayerScreen.Show();
        }
    }
}