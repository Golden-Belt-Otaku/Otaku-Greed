namespace Otaku_Greed
{
    partial class Question2
    {
        /// <summary>
        /// Required by the Windows Form Designer
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Form overrides dispose to clean up the component list.
        /// </summary>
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
            this.components = new System.ComponentModel.Container();
            this.Player1 = new System.Windows.Forms.Label();
            this.Reject = new System.Windows.Forms.Button();
            this.Accept = new System.Windows.Forms.Button();
            this.Choice4 = new System.Windows.Forms.CheckBox();
            this.Choice3 = new System.Windows.Forms.CheckBox();
            this.Choice2 = new System.Windows.Forms.CheckBox();
            this.Choice1 = new System.Windows.Forms.CheckBox();
            this.QuestionText3 = new System.Windows.Forms.Label();
            this.QuestionText2 = new System.Windows.Forms.Label();
            this.QuestionText1 = new System.Windows.Forms.Label();
            this.MasterButton = new System.Windows.Forms.Button();
            this.Money = new System.Windows.Forms.Label();
            this.Clock = new System.Windows.Forms.Label();
            this.QuestionClock = new System.Windows.Forms.Timer(this.components);
            this.Player4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // Player1
            //
            this.Player1.AutoSize = true;
            this.Player1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player1.Location = new System.Drawing.Point(435, 37);
            this.Player1.Name = "Player1";
            this.Player1.Size = new System.Drawing.Size(94, 29);
            this.Player1.TabIndex = 32;
            this.Player1.Text = "Player1";
            //
            // Reject
            //
            this.Reject.Location = new System.Drawing.Point(505, 445);
            this.Reject.Name = "Reject";
            this.Reject.Size = new System.Drawing.Size(75, 23);
            this.Reject.TabIndex = 44;
            this.Reject.Text = "Reject";
            this.Reject.UseVisualStyleBackColor = true;
            this.Reject.Click += new System.EventHandler(this.Reject_Click);
            //
            // Accept
            //
            this.Accept.Location = new System.Drawing.Point(237, 445);
            this.Accept.Name = "Accept";
            this.Accept.Size = new System.Drawing.Size(75, 23);
            this.Accept.TabIndex = 43;
            this.Accept.Text = "Accept";
            this.Accept.UseVisualStyleBackColor = true;
            this.Accept.Click += new System.EventHandler(this.Accept_Click);
            //
            // Choice4
            //
            this.Choice4.AutoSize = true;
            this.Choice4.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Choice4.Location = new System.Drawing.Point(573, 357);
            this.Choice4.Name = "Choice4";
            this.Choice4.Size = new System.Drawing.Size(163, 43);
            this.Choice4.TabIndex = 42;
            this.Choice4.Text = "Choice4";
            this.Choice4.UseVisualStyleBackColor = true;
            this.Choice4.Visible = false;
            this.Choice4.CheckedChanged += new System.EventHandler(this.Choice4_CheckedChanged);
            //
            // Choice3
            //
            this.Choice3.AutoSize = true;
            this.Choice3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Choice3.Location = new System.Drawing.Point(77, 357);
            this.Choice3.Name = "Choice3";
            this.Choice3.Size = new System.Drawing.Size(163, 43);
            this.Choice3.TabIndex = 41;
            this.Choice3.Text = "Choice3";
            this.Choice3.UseVisualStyleBackColor = true;
            this.Choice3.Visible = false;
            this.Choice3.CheckedChanged += new System.EventHandler(this.Choice3_CheckedChanged);
            //
            // Choice2
            //
            this.Choice2.AutoSize = true;
            this.Choice2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Choice2.Location = new System.Drawing.Point(573, 275);
            this.Choice2.Name = "Choice2";
            this.Choice2.Size = new System.Drawing.Size(163, 43);
            this.Choice2.TabIndex = 40;
            this.Choice2.Text = "Choice2";
            this.Choice2.UseVisualStyleBackColor = true;
            this.Choice2.Visible = false;
            this.Choice2.CheckedChanged += new System.EventHandler(this.Choice2_CheckedChanged);
            //
            // Choice1
            //
            this.Choice1.AutoSize = true;
            this.Choice1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Choice1.Location = new System.Drawing.Point(77, 275);
            this.Choice1.Name = "Choice1";
            this.Choice1.Size = new System.Drawing.Size(163, 43);
            this.Choice1.TabIndex = 39;
            this.Choice1.Text = "Choice1";
            this.Choice1.UseVisualStyleBackColor = true;
            this.Choice1.Visible = false;
            this.Choice1.CheckedChanged += new System.EventHandler(this.Choice1_CheckedChanged);
            //
            // QuestionText3
            //
            this.QuestionText3.AutoSize = true;
            this.QuestionText3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuestionText3.Location = new System.Drawing.Point(70, 205);
            this.QuestionText3.Name = "QuestionText3";
            this.QuestionText3.Size = new System.Drawing.Size(243, 39);
            this.QuestionText3.TabIndex = 38;
            this.QuestionText3.Text = "QuestionText3";
            this.QuestionText3.Visible = false;
            //
            // QuestionText2
            //
            this.QuestionText2.AutoSize = true;
            this.QuestionText2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuestionText2.Location = new System.Drawing.Point(70, 166);
            this.QuestionText2.Name = "QuestionText2";
            this.QuestionText2.Size = new System.Drawing.Size(243, 39);
            this.QuestionText2.TabIndex = 37;
            this.QuestionText2.Text = "QuestionText2";
            this.QuestionText2.Visible = false;
            //
            // QuestionText1
            //
            this.QuestionText1.AutoSize = true;
            this.QuestionText1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuestionText1.Location = new System.Drawing.Point(70, 127);
            this.QuestionText1.Name = "QuestionText1";
            this.QuestionText1.Size = new System.Drawing.Size(243, 39);
            this.QuestionText1.TabIndex = 36;
            this.QuestionText1.Text = "QuestionText1";
            this.QuestionText1.Visible = false;
            //
            // MasterButton
            //
            this.MasterButton.Location = new System.Drawing.Point(869, 445);
            this.MasterButton.Name = "MasterButton";
            this.MasterButton.Size = new System.Drawing.Size(134, 23);
            this.MasterButton.TabIndex = 35;
            this.MasterButton.Text = "Show Question";
            this.MasterButton.UseVisualStyleBackColor = true;
            this.MasterButton.Click += new System.EventHandler(this.MasterButton_Click);
            //
            // Money
            //
            this.Money.AutoSize = true;
            this.Money.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Money.Location = new System.Drawing.Point(264, 69);
            this.Money.Name = "Money";
            this.Money.Size = new System.Drawing.Size(163, 46);
            this.Money.TabIndex = 34;
            this.Money.Text = "¥50,000";
            //
            // Clock
            //
            this.Clock.AutoSize = true;
            this.Clock.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Clock.Location = new System.Drawing.Point(65, 69);
            this.Clock.Name = "Clock";
            this.Clock.Size = new System.Drawing.Size(64, 46);
            this.Clock.TabIndex = 33;
            this.Clock.Text = "30";
            //
            // QuestionClock
            //
            this.QuestionClock.Interval = 1000;
            this.QuestionClock.Tick += new System.EventHandler(this.QuestionClock_Tick);
            //
            // Player4
            //
            this.Player4.AutoSize = true;
            this.Player4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player4.Location = new System.Drawing.Point(259, 37);
            this.Player4.Name = "Player4";
            this.Player4.Size = new System.Drawing.Size(94, 29);
            this.Player4.TabIndex = 31;
            this.Player4.Text = "Player4";
            //
            // Question2
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1068, 537);
            this.Controls.Add(this.Reject);
            this.Controls.Add(this.Accept);
            this.Controls.Add(this.Choice4);
            this.Controls.Add(this.Choice3);
            this.Controls.Add(this.Choice2);
            this.Controls.Add(this.Choice1);
            this.Controls.Add(this.QuestionText3);
            this.Controls.Add(this.QuestionText2);
            this.Controls.Add(this.QuestionText1);
            this.Controls.Add(this.MasterButton);
            this.Controls.Add(this.Money);
            this.Controls.Add(this.Clock);
            this.Controls.Add(this.Player1);
            this.Controls.Add(this.Player4);
            this.Name = "Question2";
            this.Text = "Question 2";
            this.Load += new System.EventHandler(this.Question2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Player1;
        internal System.Windows.Forms.Button Reject;
        internal System.Windows.Forms.Button Accept;
        internal System.Windows.Forms.CheckBox Choice4;
        internal System.Windows.Forms.CheckBox Choice3;
        internal System.Windows.Forms.CheckBox Choice2;
        internal System.Windows.Forms.CheckBox Choice1;
        internal System.Windows.Forms.Label QuestionText3;
        internal System.Windows.Forms.Label QuestionText2;
        internal System.Windows.Forms.Label QuestionText1;
        internal System.Windows.Forms.Button MasterButton;
        internal System.Windows.Forms.Label Money;
        internal System.Windows.Forms.Label Clock;
        internal System.Windows.Forms.Timer QuestionClock;
        internal System.Windows.Forms.Label Player4;
    }
}
