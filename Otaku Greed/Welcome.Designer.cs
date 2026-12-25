namespace Otaku_Greed
{
    partial class Welcome
    {
        /// <summary>
        /// Required by the Windows Form Designer
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Form overrides dispose to clean up the component list.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// NOTE: The following procedure is required by the Windows Form Designer
        /// It can be modified using the Windows Form Designer.
        /// Do not modify it using the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.EnterPlayers = new System.Windows.Forms.Button();
            this.Quit = new System.Windows.Forms.Button();
            this.EnterPlayersFile = new System.Windows.Forms.OpenFileDialog();
            this.InstallJoyToKeyProfile = new System.Windows.Forms.Button();
            this.PictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).BeginInit();
            this.SuspendLayout();
            //
            // EnterPlayers
            //
            this.EnterPlayers.Location = new System.Drawing.Point(869, 87);
            this.EnterPlayers.Name = "EnterPlayers";
            this.EnterPlayers.Size = new System.Drawing.Size(315, 268);
            this.EnterPlayers.TabIndex = 0;
            this.EnterPlayers.Text = "Enter Players";
            this.EnterPlayers.UseVisualStyleBackColor = true;
            this.EnterPlayers.Click += new System.EventHandler(this.EnterPlayers_Click);
            //
            // Quit
            //
            this.Quit.Location = new System.Drawing.Point(869, 361);
            this.Quit.Name = "Quit";
            this.Quit.Size = new System.Drawing.Size(315, 268);
            this.Quit.TabIndex = 1;
            this.Quit.Text = "Quit";
            this.Quit.UseVisualStyleBackColor = true;
            this.Quit.Click += new System.EventHandler(this.Quit_Click);
            //
            // EnterPlayersFile
            //
            this.EnterPlayersFile.FileName = "Players";
            this.EnterPlayersFile.FileOk += new System.ComponentModel.CancelEventHandler(this.EnterPlayersFile_FileOk);
            //
            // InstallJoyToKeyProfile
            //
            this.InstallJoyToKeyProfile.Location = new System.Drawing.Point(869, 635);
            this.InstallJoyToKeyProfile.Name = "InstallJoyToKeyProfile";
            this.InstallJoyToKeyProfile.Size = new System.Drawing.Size(315, 34);
            this.InstallJoyToKeyProfile.TabIndex = 3;
            this.InstallJoyToKeyProfile.Text = "Install JoyToKey Buzzer Profile";
            this.InstallJoyToKeyProfile.UseVisualStyleBackColor = true;
            this.InstallJoyToKeyProfile.Click += new System.EventHandler(this.InstallJoyToKeyProfile_Click);
            //
            // PictureBox1
            //
            this.PictureBox1.Image = global::Otaku_Greed.Properties.Resources.Otaku_Greed__Software_;
            this.PictureBox1.Location = new System.Drawing.Point(47, 60);
            this.PictureBox1.Name = "PictureBox1";
            this.PictureBox1.Size = new System.Drawing.Size(711, 569);
            this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.PictureBox1.TabIndex = 2;
            this.PictureBox1.TabStop = false;
            //
            // Welcome
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.InstallJoyToKeyProfile);
            this.Controls.Add(this.PictureBox1);
            this.Controls.Add(this.Quit);
            this.Controls.Add(this.EnterPlayers);
            this.Name = "Welcome";
            this.Text = "Welcome";
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Button EnterPlayers;
        internal System.Windows.Forms.Button Quit;
        internal System.Windows.Forms.OpenFileDialog EnterPlayersFile;
        internal System.Windows.Forms.PictureBox PictureBox1;
        internal System.Windows.Forms.Button InstallJoyToKeyProfile;
    }
}
