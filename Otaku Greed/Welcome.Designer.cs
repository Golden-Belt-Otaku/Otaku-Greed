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
            this.QuestionList = new System.Windows.Forms.ListView();
            this.ColumnQuestion = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnPrize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnLayout = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnFile = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnTopic = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ColumnStatus = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.BrowseFile = new System.Windows.Forms.Button();
            this.RemoveFile = new System.Windows.Forms.Button();
            this.MoveUp = new System.Windows.Forms.Button();
            this.MoveDown = new System.Windows.Forms.Button();
            this.ClearAll = new System.Windows.Forms.Button();
            this.Remarks = new System.Windows.Forms.Label();
            this.Details = new System.Windows.Forms.Label();
            this.PictureBox1 = new System.Windows.Forms.PictureBox();
            this.ImportFiles = new System.Windows.Forms.Button();
            this.PlayersCaption = new System.Windows.Forms.Label();
            this.PlayerLabel1 = new System.Windows.Forms.Label();
            this.PlayerLabel2 = new System.Windows.Forms.Label();
            this.PlayerLabel3 = new System.Windows.Forms.Label();
            this.PlayerLabel4 = new System.Windows.Forms.Label();
            this.PlayerLabel5 = new System.Windows.Forms.Label();
            this.PlayerLabel6 = new System.Windows.Forms.Label();
            this.PlayerName1 = new System.Windows.Forms.TextBox();
            this.PlayerName2 = new System.Windows.Forms.TextBox();
            this.PlayerName3 = new System.Windows.Forms.TextBox();
            this.PlayerName4 = new System.Windows.Forms.TextBox();
            this.PlayerName5 = new System.Windows.Forms.TextBox();
            this.PlayerName6 = new System.Windows.Forms.TextBox();
            this.ReadyLine = new System.Windows.Forms.Label();
            this.StartShow = new System.Windows.Forms.Button();
            this.Quit = new System.Windows.Forms.Button();
            this.InstallJoyToKeyProfile = new System.Windows.Forms.Button();
            this.ImportDialog = new System.Windows.Forms.OpenFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).BeginInit();
            this.SuspendLayout();
            //
            // QuestionList
            //
            this.QuestionList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.ColumnQuestion,
            this.ColumnPrize,
            this.ColumnLayout,
            this.ColumnFile,
            this.ColumnTopic,
            this.ColumnStatus});
            this.QuestionList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuestionList.FullRowSelect = true;
            this.QuestionList.GridLines = true;
            this.QuestionList.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.QuestionList.HideSelection = false;
            this.QuestionList.Location = new System.Drawing.Point(16, 16);
            this.QuestionList.MultiSelect = false;
            this.QuestionList.Name = "QuestionList";
            this.QuestionList.ShowItemToolTips = true;
            this.QuestionList.Size = new System.Drawing.Size(924, 212);
            this.QuestionList.TabIndex = 9;
            this.QuestionList.UseCompatibleStateImageBehavior = false;
            this.QuestionList.View = System.Windows.Forms.View.Details;
            this.QuestionList.SelectedIndexChanged += new System.EventHandler(this.QuestionList_SelectedIndexChanged);
            this.QuestionList.DoubleClick += new System.EventHandler(this.BrowseFile_Click);
            //
            // ColumnQuestion
            //
            this.ColumnQuestion.Text = "Question";
            this.ColumnQuestion.Width = 86;
            //
            // ColumnPrize
            //
            this.ColumnPrize.Text = "Played for";
            this.ColumnPrize.Width = 92;
            //
            // ColumnLayout
            //
            this.ColumnLayout.Text = "Layout";
            this.ColumnLayout.Width = 146;
            //
            // ColumnFile
            //
            this.ColumnFile.Text = "File";
            this.ColumnFile.Width = 220;
            //
            // ColumnTopic
            //
            this.ColumnTopic.Text = "Topic";
            this.ColumnTopic.Width = 220;
            //
            // ColumnStatus
            //
            this.ColumnStatus.Text = "Status";
            this.ColumnStatus.Width = 150;
            //
            // BrowseFile
            //
            this.BrowseFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BrowseFile.Location = new System.Drawing.Point(16, 236);
            this.BrowseFile.Name = "BrowseFile";
            this.BrowseFile.Size = new System.Drawing.Size(104, 30);
            this.BrowseFile.TabIndex = 10;
            this.BrowseFile.Text = "Browse...";
            this.BrowseFile.UseVisualStyleBackColor = true;
            this.BrowseFile.Click += new System.EventHandler(this.BrowseFile_Click);
            //
            // RemoveFile
            //
            this.RemoveFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RemoveFile.Location = new System.Drawing.Point(126, 236);
            this.RemoveFile.Name = "RemoveFile";
            this.RemoveFile.Size = new System.Drawing.Size(104, 30);
            this.RemoveFile.TabIndex = 11;
            this.RemoveFile.Text = "Remove";
            this.RemoveFile.UseVisualStyleBackColor = true;
            this.RemoveFile.Click += new System.EventHandler(this.RemoveFile_Click);
            //
            // MoveUp
            //
            this.MoveUp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MoveUp.Location = new System.Drawing.Point(256, 236);
            this.MoveUp.Name = "MoveUp";
            this.MoveUp.Size = new System.Drawing.Size(104, 30);
            this.MoveUp.TabIndex = 12;
            this.MoveUp.Text = "Move Up";
            this.MoveUp.UseVisualStyleBackColor = true;
            this.MoveUp.Click += new System.EventHandler(this.MoveUp_Click);
            //
            // MoveDown
            //
            this.MoveDown.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MoveDown.Location = new System.Drawing.Point(366, 236);
            this.MoveDown.Name = "MoveDown";
            this.MoveDown.Size = new System.Drawing.Size(104, 30);
            this.MoveDown.TabIndex = 13;
            this.MoveDown.Text = "Move Down";
            this.MoveDown.UseVisualStyleBackColor = true;
            this.MoveDown.Click += new System.EventHandler(this.MoveDown_Click);
            //
            // ClearAll
            //
            this.ClearAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearAll.Location = new System.Drawing.Point(836, 236);
            this.ClearAll.Name = "ClearAll";
            this.ClearAll.Size = new System.Drawing.Size(104, 30);
            this.ClearAll.TabIndex = 14;
            this.ClearAll.Text = "Clear All";
            this.ClearAll.UseVisualStyleBackColor = true;
            this.ClearAll.Click += new System.EventHandler(this.ClearAll_Click);
            //
            // Remarks
            //
            this.Remarks.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Remarks.Location = new System.Drawing.Point(16, 278);
            this.Remarks.Name = "Remarks";
            this.Remarks.Size = new System.Drawing.Size(924, 150);
            this.Remarks.TabIndex = 15;
            this.Remarks.UseMnemonic = false;
            //
            // Details
            //
            this.Details.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Details.Location = new System.Drawing.Point(16, 436);
            this.Details.Name = "Details";
            this.Details.Size = new System.Drawing.Size(924, 233);
            this.Details.TabIndex = 16;
            this.Details.UseMnemonic = false;
            //
            // PictureBox1
            //
            this.PictureBox1.Image = global::Otaku_Greed.Properties.Resources.Otaku_Greed__Software_;
            this.PictureBox1.Location = new System.Drawing.Point(986, 12);
            this.PictureBox1.Name = "PictureBox1";
            this.PictureBox1.Size = new System.Drawing.Size(230, 184);
            this.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.PictureBox1.TabIndex = 2;
            this.PictureBox1.TabStop = false;
            //
            // ImportFiles
            //
            this.ImportFiles.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImportFiles.Location = new System.Drawing.Point(962, 204);
            this.ImportFiles.Name = "ImportFiles";
            this.ImportFiles.Size = new System.Drawing.Size(286, 44);
            this.ImportFiles.TabIndex = 0;
            this.ImportFiles.Text = "Import Question Files...";
            this.ImportFiles.UseVisualStyleBackColor = true;
            this.ImportFiles.Click += new System.EventHandler(this.ImportFiles_Click);
            //
            // PlayersCaption
            //
            this.PlayersCaption.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayersCaption.Location = new System.Drawing.Point(962, 256);
            this.PlayersCaption.Name = "PlayersCaption";
            this.PlayersCaption.Size = new System.Drawing.Size(286, 40);
            this.PlayersCaption.TabIndex = 17;
            this.PlayersCaption.Text = "Players\' names (optional). Player 1 chooses first in the Right to Stay.";
            //
            // PlayerLabel1
            //
            this.PlayerLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerLabel1.Location = new System.Drawing.Point(962, 302);
            this.PlayerLabel1.Name = "PlayerLabel1";
            this.PlayerLabel1.Size = new System.Drawing.Size(64, 24);
            this.PlayerLabel1.TabIndex = 18;
            this.PlayerLabel1.Text = "Player 1";
            this.PlayerLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PlayerLabel2
            //
            this.PlayerLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerLabel2.Location = new System.Drawing.Point(962, 331);
            this.PlayerLabel2.Name = "PlayerLabel2";
            this.PlayerLabel2.Size = new System.Drawing.Size(64, 24);
            this.PlayerLabel2.TabIndex = 19;
            this.PlayerLabel2.Text = "Player 2";
            this.PlayerLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PlayerLabel3
            //
            this.PlayerLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerLabel3.Location = new System.Drawing.Point(962, 360);
            this.PlayerLabel3.Name = "PlayerLabel3";
            this.PlayerLabel3.Size = new System.Drawing.Size(64, 24);
            this.PlayerLabel3.TabIndex = 20;
            this.PlayerLabel3.Text = "Player 3";
            this.PlayerLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PlayerLabel4
            //
            this.PlayerLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerLabel4.Location = new System.Drawing.Point(962, 389);
            this.PlayerLabel4.Name = "PlayerLabel4";
            this.PlayerLabel4.Size = new System.Drawing.Size(64, 24);
            this.PlayerLabel4.TabIndex = 21;
            this.PlayerLabel4.Text = "Player 4";
            this.PlayerLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PlayerLabel5
            //
            this.PlayerLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerLabel5.Location = new System.Drawing.Point(962, 418);
            this.PlayerLabel5.Name = "PlayerLabel5";
            this.PlayerLabel5.Size = new System.Drawing.Size(64, 24);
            this.PlayerLabel5.TabIndex = 22;
            this.PlayerLabel5.Text = "Player 5";
            this.PlayerLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PlayerLabel6
            //
            this.PlayerLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerLabel6.Location = new System.Drawing.Point(962, 447);
            this.PlayerLabel6.Name = "PlayerLabel6";
            this.PlayerLabel6.Size = new System.Drawing.Size(64, 24);
            this.PlayerLabel6.TabIndex = 23;
            this.PlayerLabel6.Text = "Player 6";
            this.PlayerLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // PlayerName1
            //
            this.PlayerName1.AccessibleName = "Name of Player 1";
            this.PlayerName1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerName1.Location = new System.Drawing.Point(1030, 302);
            this.PlayerName1.MaxLength = 24;
            this.PlayerName1.Name = "PlayerName1";
            this.PlayerName1.Size = new System.Drawing.Size(218, 22);
            this.PlayerName1.TabIndex = 1;
            this.PlayerName1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PlayerName_KeyDown);
            //
            // PlayerName2
            //
            this.PlayerName2.AccessibleName = "Name of Player 2";
            this.PlayerName2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerName2.Location = new System.Drawing.Point(1030, 331);
            this.PlayerName2.MaxLength = 24;
            this.PlayerName2.Name = "PlayerName2";
            this.PlayerName2.Size = new System.Drawing.Size(218, 22);
            this.PlayerName2.TabIndex = 2;
            this.PlayerName2.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PlayerName_KeyDown);
            //
            // PlayerName3
            //
            this.PlayerName3.AccessibleName = "Name of Player 3";
            this.PlayerName3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerName3.Location = new System.Drawing.Point(1030, 360);
            this.PlayerName3.MaxLength = 24;
            this.PlayerName3.Name = "PlayerName3";
            this.PlayerName3.Size = new System.Drawing.Size(218, 22);
            this.PlayerName3.TabIndex = 3;
            this.PlayerName3.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PlayerName_KeyDown);
            //
            // PlayerName4
            //
            this.PlayerName4.AccessibleName = "Name of Player 4";
            this.PlayerName4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerName4.Location = new System.Drawing.Point(1030, 389);
            this.PlayerName4.MaxLength = 24;
            this.PlayerName4.Name = "PlayerName4";
            this.PlayerName4.Size = new System.Drawing.Size(218, 22);
            this.PlayerName4.TabIndex = 4;
            this.PlayerName4.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PlayerName_KeyDown);
            //
            // PlayerName5
            //
            this.PlayerName5.AccessibleName = "Name of Player 5";
            this.PlayerName5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerName5.Location = new System.Drawing.Point(1030, 418);
            this.PlayerName5.MaxLength = 24;
            this.PlayerName5.Name = "PlayerName5";
            this.PlayerName5.Size = new System.Drawing.Size(218, 22);
            this.PlayerName5.TabIndex = 5;
            this.PlayerName5.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PlayerName_KeyDown);
            //
            // PlayerName6
            //
            this.PlayerName6.AccessibleName = "Name of Player 6";
            this.PlayerName6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PlayerName6.Location = new System.Drawing.Point(1030, 447);
            this.PlayerName6.MaxLength = 24;
            this.PlayerName6.Name = "PlayerName6";
            this.PlayerName6.Size = new System.Drawing.Size(218, 22);
            this.PlayerName6.TabIndex = 6;
            this.PlayerName6.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PlayerName_KeyDown);
            //
            // ReadyLine
            //
            this.ReadyLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReadyLine.Location = new System.Drawing.Point(962, 478);
            this.ReadyLine.Name = "ReadyLine";
            this.ReadyLine.Size = new System.Drawing.Size(286, 52);
            this.ReadyLine.TabIndex = 24;
            this.ReadyLine.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            //
            // StartShow
            //
            this.StartShow.Enabled = false;
            this.StartShow.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StartShow.Location = new System.Drawing.Point(962, 536);
            this.StartShow.Name = "StartShow";
            this.StartShow.Size = new System.Drawing.Size(286, 78);
            this.StartShow.TabIndex = 7;
            this.StartShow.Text = "Start The Show";
            this.StartShow.UseVisualStyleBackColor = true;
            this.StartShow.Click += new System.EventHandler(this.StartShow_Click);
            //
            // Quit
            //
            this.Quit.Location = new System.Drawing.Point(962, 622);
            this.Quit.Name = "Quit";
            this.Quit.Size = new System.Drawing.Size(90, 47);
            this.Quit.TabIndex = 8;
            this.Quit.Text = "Quit";
            this.Quit.UseVisualStyleBackColor = true;
            this.Quit.Click += new System.EventHandler(this.Quit_Click);
            //
            // InstallJoyToKeyProfile
            //
            this.InstallJoyToKeyProfile.Location = new System.Drawing.Point(1058, 622);
            this.InstallJoyToKeyProfile.Name = "InstallJoyToKeyProfile";
            this.InstallJoyToKeyProfile.Size = new System.Drawing.Size(190, 47);
            this.InstallJoyToKeyProfile.TabIndex = 25;
            this.InstallJoyToKeyProfile.Text = "Install JoyToKey Buzzer Profile";
            this.InstallJoyToKeyProfile.UseVisualStyleBackColor = true;
            this.InstallJoyToKeyProfile.Click += new System.EventHandler(this.InstallJoyToKeyProfile_Click);
            //
            // ImportDialog
            //
            this.ImportDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            this.ImportDialog.RestoreDirectory = true;
            //
            // Welcome
            //
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.InstallJoyToKeyProfile);
            this.Controls.Add(this.Quit);
            this.Controls.Add(this.StartShow);
            this.Controls.Add(this.ReadyLine);
            this.Controls.Add(this.PlayerName6);
            this.Controls.Add(this.PlayerName5);
            this.Controls.Add(this.PlayerName4);
            this.Controls.Add(this.PlayerName3);
            this.Controls.Add(this.PlayerName2);
            this.Controls.Add(this.PlayerName1);
            this.Controls.Add(this.PlayerLabel6);
            this.Controls.Add(this.PlayerLabel5);
            this.Controls.Add(this.PlayerLabel4);
            this.Controls.Add(this.PlayerLabel3);
            this.Controls.Add(this.PlayerLabel2);
            this.Controls.Add(this.PlayerLabel1);
            this.Controls.Add(this.PlayersCaption);
            this.Controls.Add(this.ImportFiles);
            this.Controls.Add(this.PictureBox1);
            this.Controls.Add(this.Details);
            this.Controls.Add(this.Remarks);
            this.Controls.Add(this.ClearAll);
            this.Controls.Add(this.MoveDown);
            this.Controls.Add(this.MoveUp);
            this.Controls.Add(this.RemoveFile);
            this.Controls.Add(this.BrowseFile);
            this.Controls.Add(this.QuestionList);
            this.Name = "Welcome";
            this.Text = "Welcome";
            this.Load += new System.EventHandler(this.Welcome_Load);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.Welcome_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.Welcome_DragEnter);
            ((System.ComponentModel.ISupportInitialize)(this.PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.ListView QuestionList;
        internal System.Windows.Forms.ColumnHeader ColumnQuestion;
        internal System.Windows.Forms.ColumnHeader ColumnPrize;
        internal System.Windows.Forms.ColumnHeader ColumnLayout;
        internal System.Windows.Forms.ColumnHeader ColumnFile;
        internal System.Windows.Forms.ColumnHeader ColumnTopic;
        internal System.Windows.Forms.ColumnHeader ColumnStatus;
        internal System.Windows.Forms.Button BrowseFile;
        internal System.Windows.Forms.Button RemoveFile;
        internal System.Windows.Forms.Button MoveUp;
        internal System.Windows.Forms.Button MoveDown;
        internal System.Windows.Forms.Button ClearAll;
        internal System.Windows.Forms.Label Remarks;
        internal System.Windows.Forms.Label Details;
        internal System.Windows.Forms.PictureBox PictureBox1;
        internal System.Windows.Forms.Button ImportFiles;
        internal System.Windows.Forms.Label PlayersCaption;
        internal System.Windows.Forms.Label PlayerLabel1;
        internal System.Windows.Forms.Label PlayerLabel2;
        internal System.Windows.Forms.Label PlayerLabel3;
        internal System.Windows.Forms.Label PlayerLabel4;
        internal System.Windows.Forms.Label PlayerLabel5;
        internal System.Windows.Forms.Label PlayerLabel6;
        internal System.Windows.Forms.TextBox PlayerName1;
        internal System.Windows.Forms.TextBox PlayerName2;
        internal System.Windows.Forms.TextBox PlayerName3;
        internal System.Windows.Forms.TextBox PlayerName4;
        internal System.Windows.Forms.TextBox PlayerName5;
        internal System.Windows.Forms.TextBox PlayerName6;
        internal System.Windows.Forms.Label ReadyLine;
        internal System.Windows.Forms.Button StartShow;
        internal System.Windows.Forms.Button Quit;
        internal System.Windows.Forms.Button InstallJoyToKeyProfile;
        internal System.Windows.Forms.OpenFileDialog ImportDialog;
    }
}
