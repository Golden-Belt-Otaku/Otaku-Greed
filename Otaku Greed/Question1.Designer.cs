namespace Otaku_Greed
{
    partial class Question1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.Clock = new System.Windows.Forms.Label();
            this.Money = new System.Windows.Forms.Label();
            this.MasterButton = new System.Windows.Forms.Button();
            this.QuestionText1 = new System.Windows.Forms.Label();
            this.QuestionText2 = new System.Windows.Forms.Label();
            this.QuestionText3 = new System.Windows.Forms.Label();
            this.Choice1 = new System.Windows.Forms.CheckBox();
            this.Choice2 = new System.Windows.Forms.CheckBox();
            this.Choice3 = new System.Windows.Forms.CheckBox();
            this.Choice4 = new System.Windows.Forms.CheckBox();
            this.QuestionClock = new System.Windows.Forms.Timer(this.components);
            this.Accept = new System.Windows.Forms.Button();
            this.Reject = new System.Windows.Forms.Button();
            this.Player1 = new System.Windows.Forms.Label();
            this.Player5 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // Clock
            //
            this.Clock.AutoSize = true;
            this.Clock.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Clock.Location = new System.Drawing.Point(49, 86);
            this.Clock.Name = "Clock";
            this.Clock.Size = new System.Drawing.Size(64, 46);
            this.Clock.TabIndex = 0;
            this.Clock.Text = "30";
            //
            // Money
            //
            this.Money.AutoSize = true;
            this.Money.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Money.Location = new System.Drawing.Point(248, 86);
            this.Money.Name = "Money";
            this.Money.Size = new System.Drawing.Size(163, 46);
            this.Money.TabIndex = 21;
            this.Money.Text = "¥25,000";
            //
            // MasterButton
            //
            this.MasterButton.Location = new System.Drawing.Point(853, 462);
            this.MasterButton.Name = "MasterButton";
            this.MasterButton.Size = new System.Drawing.Size(134, 23);
            this.MasterButton.TabIndex = 22;
            this.MasterButton.Text = "Show Question";
            this.MasterButton.UseVisualStyleBackColor = true;
            this.MasterButton.Click += new System.EventHandler(this.MasterButton_Click);
            //
            // QuestionText1
            //
            this.QuestionText1.AutoSize = true;
            this.QuestionText1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuestionText1.Location = new System.Drawing.Point(54, 144);
            this.QuestionText1.Name = "QuestionText1";
            this.QuestionText1.Size = new System.Drawing.Size(243, 39);
            this.QuestionText1.TabIndex = 23;
            this.QuestionText1.Text = "QuestionText1";
            this.QuestionText1.Visible = false;
            //
            // QuestionText2
            //
            this.QuestionText2.AutoSize = true;
            this.QuestionText2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuestionText2.Location = new System.Drawing.Point(54, 183);
            this.QuestionText2.Name = "QuestionText2";
            this.QuestionText2.Size = new System.Drawing.Size(243, 39);
            this.QuestionText2.TabIndex = 24;
            this.QuestionText2.Text = "QuestionText2";
            this.QuestionText2.Visible = false;
            //
            // QuestionText3
            //
            this.QuestionText3.AutoSize = true;
            this.QuestionText3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.QuestionText3.Location = new System.Drawing.Point(54, 222);
            this.QuestionText3.Name = "QuestionText3";
            this.QuestionText3.Size = new System.Drawing.Size(243, 39);
            this.QuestionText3.TabIndex = 25;
            this.QuestionText3.Text = "QuestionText3";
            this.QuestionText3.Visible = false;
            //
            // Choice1
            //
            this.Choice1.AutoSize = true;
            this.Choice1.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Choice1.Location = new System.Drawing.Point(61, 292);
            this.Choice1.Name = "Choice1";
            this.Choice1.Size = new System.Drawing.Size(163, 43);
            this.Choice1.TabIndex = 26;
            this.Choice1.Text = "Choice1";
            this.Choice1.UseVisualStyleBackColor = true;
            this.Choice1.Visible = false;
            this.Choice1.CheckedChanged += new System.EventHandler(this.Choice1_CheckedChanged);
            //
            // Choice2
            //
            this.Choice2.AutoSize = true;
            this.Choice2.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Choice2.Location = new System.Drawing.Point(557, 292);
            this.Choice2.Name = "Choice2";
            this.Choice2.Size = new System.Drawing.Size(163, 43);
            this.Choice2.TabIndex = 27;
            this.Choice2.Text = "Choice2";
            this.Choice2.UseVisualStyleBackColor = true;
            this.Choice2.Visible = false;
            this.Choice2.CheckedChanged += new System.EventHandler(this.Choice2_CheckedChanged);
            //
            // Choice3
            //
            this.Choice3.AutoSize = true;
            this.Choice3.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Choice3.Location = new System.Drawing.Point(61, 374);
            this.Choice3.Name = "Choice3";
            this.Choice3.Size = new System.Drawing.Size(163, 43);
            this.Choice3.TabIndex = 28;
            this.Choice3.Text = "Choice3";
            this.Choice3.UseVisualStyleBackColor = true;
            this.Choice3.Visible = false;
            this.Choice3.CheckedChanged += new System.EventHandler(this.Choice3_CheckedChanged);
            //
            // Choice4
            //
            this.Choice4.AutoSize = true;
            this.Choice4.Font = new System.Drawing.Font("Microsoft Sans Serif", 26.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Choice4.Location = new System.Drawing.Point(557, 374);
            this.Choice4.Name = "Choice4";
            this.Choice4.Size = new System.Drawing.Size(163, 43);
            this.Choice4.TabIndex = 29;
            this.Choice4.Text = "Choice4";
            this.Choice4.UseVisualStyleBackColor = true;
            this.Choice4.Visible = false;
            this.Choice4.CheckedChanged += new System.EventHandler(this.Choice4_CheckedChanged);
            //
            // QuestionClock
            //
            this.QuestionClock.Interval = 1000;
            this.QuestionClock.Tick += new System.EventHandler(this.QuestionClock_Tick);
            //
            // Accept
            //
            this.Accept.Location = new System.Drawing.Point(221, 462);
            this.Accept.Name = "Accept";
            this.Accept.Size = new System.Drawing.Size(75, 23);
            this.Accept.TabIndex = 30;
            this.Accept.Text = "Accept";
            this.Accept.UseVisualStyleBackColor = true;
            this.Accept.Click += new System.EventHandler(this.Accept_Click);
            //
            // Reject
            //
            this.Reject.Location = new System.Drawing.Point(489, 462);
            this.Reject.Name = "Reject";
            this.Reject.Size = new System.Drawing.Size(75, 23);
            this.Reject.TabIndex = 31;
            this.Reject.Text = "Reject";
            this.Reject.UseVisualStyleBackColor = true;
            this.Reject.Click += new System.EventHandler(this.Reject_Click);
            //
            // Player1
            //
            this.Player1.AutoSize = true;
            this.Player1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player1.Location = new System.Drawing.Point(459, 25);
            this.Player1.Name = "Player1";
            this.Player1.Size = new System.Drawing.Size(94, 29);
            this.Player1.TabIndex = 18;
            this.Player1.Text = "Player1";
            //
            // Player5
            //
            this.Player5.AutoSize = true;
            this.Player5.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Player5.Location = new System.Drawing.Point(125, 25);
            this.Player5.Name = "Player5";
            this.Player5.Size = new System.Drawing.Size(94, 29);
            this.Player5.TabIndex = 16;
            this.Player5.Text = "Player5";
            //
            // Question1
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
            this.Controls.Add(this.Player1);
            this.Controls.Add(this.Player5);
            this.Controls.Add(this.Clock);
            this.Name = "Question1";
            this.Text = "Question 1";
            this.Load += new System.EventHandler(this.Question1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Clock;
        internal System.Windows.Forms.Label Money;
        internal System.Windows.Forms.Button MasterButton;
        internal System.Windows.Forms.Label QuestionText1;
        internal System.Windows.Forms.Label QuestionText2;
        internal System.Windows.Forms.Label QuestionText3;
        internal System.Windows.Forms.CheckBox Choice1;
        internal System.Windows.Forms.CheckBox Choice2;
        internal System.Windows.Forms.CheckBox Choice3;
        internal System.Windows.Forms.CheckBox Choice4;
        internal System.Windows.Forms.Timer QuestionClock;
        internal System.Windows.Forms.Button Accept;
        internal System.Windows.Forms.Button Reject;
        internal System.Windows.Forms.Label Player1;
        internal System.Windows.Forms.Label Player5;
    }
}
