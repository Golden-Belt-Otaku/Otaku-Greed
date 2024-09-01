using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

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
            EnterPlayers.Click += new EventHandler(EnterPlayers_Click);
            Quit = new Button();
            Quit.Click += new EventHandler(Quit_Click);
            EnterPlayersFile = new OpenFileDialog();
            EnterPlayersFile.FileOk += new System.ComponentModel.CancelEventHandler(EnterPlayersFile_FileOk);
            PictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)PictureBox1).BeginInit();
            SuspendLayout();
            // 
            // EnterPlayers
            // 
            EnterPlayers.Location = new Point(869, 87);
            EnterPlayers.Name = "EnterPlayers";
            EnterPlayers.Size = new Size(315, 268);
            EnterPlayers.TabIndex = 0;
            EnterPlayers.Text = "Enter Players";
            EnterPlayers.UseVisualStyleBackColor = true;
            // 
            // Quit
            // 
            Quit.Location = new Point(869, 361);
            Quit.Name = "Quit";
            Quit.Size = new Size(315, 268);
            Quit.TabIndex = 1;
            Quit.Text = "Quit";
            Quit.UseVisualStyleBackColor = true;
            // 
            // EnterPlayersFile
            // 
            EnterPlayersFile.FileName = "Players";
            // 
            // PictureBox1
            // 
            PictureBox1.Image = My.Resources.Resources.Otaku_Greed__Software_;
            PictureBox1.Location = new Point(47, 60);
            PictureBox1.Name = "PictureBox1";
            PictureBox1.Size = new Size(711, 569);
            PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            PictureBox1.TabIndex = 2;
            PictureBox1.TabStop = false;
            // 
            // Welcome
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1264, 681);
            Controls.Add(PictureBox1);
            Controls.Add(Quit);
            Controls.Add(EnterPlayers);
            Name = "Welcome";
            Text = "Welcome";
            ((System.ComponentModel.ISupportInitialize)PictureBox1).EndInit();
            ResumeLayout(false);

        }

        internal Button EnterPlayers;
        internal Button Quit;
        internal OpenFileDialog EnterPlayersFile;
        internal PictureBox PictureBox1;
    }
}