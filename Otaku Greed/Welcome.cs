using System;
using System.Drawing;
using System.IO;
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

        /// <summary>
        /// Copies the JoyToKey buzzer profile to Documents\JoyToKey, where JoyToKey looks
        /// for profiles. A profile of the same name that is already there is left alone.
        /// </summary>
        private void InstallJoyToKeyProfile_Click(object sender, EventArgs e)
        {
            const string caption = "JoyToKey Buzzer Profile";

            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "JoyToKey");
            string file = Path.Combine(folder, "Otaku Greed.cfg");

            try
            {
                if (File.Exists(file))
                {
                    MessageBox.Show(this, "The profile is already installed, so it was not replaced:" + Environment.NewLine + file, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Directory.CreateDirectory(folder);

                // the profile is embedded in the exe (Installer\JoyToKey\Otaku Greed.cfg)
                using (Stream profile = typeof(Welcome).Assembly.GetManifestResourceStream("Otaku_Greed.JoyToKey.cfg"))
                using (FileStream copy = new FileStream(file, FileMode.CreateNew))
                {
                    profile.CopyTo(copy);
                }

                MessageBox.Show(this, "The profile was copied to:" + Environment.NewLine + file + Environment.NewLine + Environment.NewLine + "Start JoyToKey and select the \"Otaku Greed\" profile before the game begins.", caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                MessageBox.Show(this, "The profile could not be copied to:" + Environment.NewLine + file + Environment.NewLine + Environment.NewLine + ex.Message, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
