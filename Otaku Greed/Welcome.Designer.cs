using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Otaku_Greed.My.Resources;

namespace Otaku_Greed
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class Welcome : Form
    {

        // Form overrides dispose to clean up the component list.
        [DebuggerNonUserCode()]
        protected override void Dispose(bool disposing)
        {
            try
            {
                if (disposing && components is not null)
                {
                    components.Dispose();
                }
            }
            finally
            {
                base.Dispose(disposing);
            }
        }

        // Required by the Windows Form Designer
        private System.ComponentModel.IContainer components;

        // NOTE: The following procedure is required by the Windows Form Designer
        // It can be modified using the Windows Form Designer.  
        // Do not modify it using the code editor.
        [DebuggerStepThrough()]
        private void InitializeComponent()
        {
            EnterPlayers = new Button();
            Quit = new Button();
            EnterPlayersFile = new OpenFileDialog();
            ShowLogo = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)ShowLogo).BeginInit();
            SuspendLayout();
            // 
            // EnterPlayers
            // 
            EnterPlayers.Location = new Point(1014, 100);
            EnterPlayers.Margin = new Padding(4, 3, 4, 3);
            EnterPlayers.Name = "EnterPlayers";
            EnterPlayers.Size = new Size(368, 309);
            EnterPlayers.TabIndex = 0;
            EnterPlayers.Text = "Enter Players";
            EnterPlayers.UseVisualStyleBackColor = true;
            EnterPlayers.Click += EnterPlayers_Click;
            // 
            // Quit
            // 
            Quit.Location = new Point(1014, 417);
            Quit.Margin = new Padding(4, 3, 4, 3);
            Quit.Name = "Quit";
            Quit.Size = new Size(368, 309);
            Quit.TabIndex = 1;
            Quit.Text = "Quit";
            Quit.UseVisualStyleBackColor = true;
            Quit.Click += Quit_Click;
            // 
            // EnterPlayersFile
            // 
            EnterPlayersFile.FileName = "Players";
            EnterPlayersFile.FileOk += EnterPlayersFile_FileOk;
            // 
            // ShowLogo
            // 
            ShowLogo.Image = Resources.Otaku_Greed__Software_;
            ShowLogo.Location = new Point(55, 69);
            ShowLogo.Margin = new Padding(4, 3, 4, 3);
            ShowLogo.Name = "ShowLogo";
            ShowLogo.Size = new Size(830, 657);
            ShowLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            ShowLogo.TabIndex = 2;
            ShowLogo.TabStop = false;
            // 
            // Welcome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1475, 786);
            Controls.Add(ShowLogo);
            Controls.Add(Quit);
            Controls.Add(EnterPlayers);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Welcome";
            Text = "Welcome";
            ((System.ComponentModel.ISupportInitialize)ShowLogo).EndInit();
            ResumeLayout(false);
        }

        internal Button EnterPlayers;
        internal Button Quit;
        internal OpenFileDialog EnterPlayersFile;
        internal PictureBox ShowLogo;
    }
}