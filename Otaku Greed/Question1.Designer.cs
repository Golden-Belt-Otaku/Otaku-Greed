using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class Question1 : Form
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
            components = new System.ComponentModel.Container();
            Clock = new Label();
            Player1 = new Label();
            Player5 = new Label();
            Money = new Label();
            MasterButton = new Button();
            MasterButton.Click += new EventHandler(MasterButton_Click);
            QuestionText1 = new Label();
            QuestionText2 = new Label();
            QuestionText3 = new Label();
            Choice1 = new CheckBox();
            Choice1.CheckedChanged += new EventHandler(Choice1_CheckedChanged);
            Choice2 = new CheckBox();
            Choice2.CheckedChanged += new EventHandler(Choice2_CheckedChanged);
            Choice3 = new CheckBox();
            Choice3.CheckedChanged += new EventHandler(Choice3_CheckedChanged);
            Choice4 = new CheckBox();
            Choice4.CheckedChanged += new EventHandler(Choice4_CheckedChanged);
            QuestionClock = new Timer(components);
            QuestionClock.Tick += new EventHandler(QuestionClock_Tick);
            Accept = new Button();
            Accept.Click += new EventHandler(Accept_Click);
            Reject = new Button();
            Reject.Click += new EventHandler(Reject_Click);
            SuspendLayout();
            // 
            // Clock
            // 
            Clock.AutoSize = true;
            Clock.Font = new Font("Microsoft Sans Serif", 30.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Clock.Location = new Point(49, 86);
            Clock.Name = "Clock";
            Clock.Size = new Size(64, 46);
            Clock.TabIndex = 0;
            Clock.Text = "30";
            // 
            // Player1
            // 
            Player1.AutoSize = true;
            Player1.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player1.Location = new Point(459, 25);
            Player1.Name = "Player1";
            Player1.Size = new Size(94, 29);
            Player1.TabIndex = 18;
            Player1.Text = "Player1";
            // 
            // Player5
            // 
            Player5.AutoSize = true;
            Player5.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player5.Location = new Point(125, 25);
            Player5.Name = "Player5";
            Player5.Size = new Size(94, 29);
            Player5.TabIndex = 16;
            Player5.Text = "Player5";
            // 
            // Money
            // 
            Money.AutoSize = true;
            Money.Font = new Font("Microsoft Sans Serif", 30.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money.Location = new Point(248, 86);
            Money.Name = "Money";
            Money.Size = new Size(163, 46);
            Money.TabIndex = 21;
            Money.Text = "¥25,000";
            // 
            // MasterButton
            // 
            MasterButton.Location = new Point(853, 462);
            MasterButton.Name = "MasterButton";
            MasterButton.Size = new Size(134, 23);
            MasterButton.TabIndex = 22;
            MasterButton.Text = "Show Question";
            MasterButton.UseVisualStyleBackColor = true;
            // 
            // QuestionText1
            // 
            QuestionText1.AutoSize = true;
            QuestionText1.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText1.Location = new Point(54, 144);
            QuestionText1.Name = "QuestionText1";
            QuestionText1.Size = new Size(243, 39);
            QuestionText1.TabIndex = 23;
            QuestionText1.Text = "QuestionText1";
            QuestionText1.Visible = false;
            // 
            // QuestionText2
            // 
            QuestionText2.AutoSize = true;
            QuestionText2.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText2.Location = new Point(54, 183);
            QuestionText2.Name = "QuestionText2";
            QuestionText2.Size = new Size(243, 39);
            QuestionText2.TabIndex = 24;
            QuestionText2.Text = "QuestionText2";
            QuestionText2.Visible = false;
            // 
            // QuestionText3
            // 
            QuestionText3.AutoSize = true;
            QuestionText3.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText3.Location = new Point(54, 222);
            QuestionText3.Name = "QuestionText3";
            QuestionText3.Size = new Size(243, 39);
            QuestionText3.TabIndex = 25;
            QuestionText3.Text = "QuestionText3";
            QuestionText3.Visible = false;
            // 
            // Choice1
            // 
            Choice1.AutoSize = true;
            Choice1.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice1.Location = new Point(61, 292);
            Choice1.Name = "Choice1";
            Choice1.Size = new Size(163, 43);
            Choice1.TabIndex = 26;
            Choice1.Text = "Choice1";
            Choice1.UseVisualStyleBackColor = true;
            Choice1.Visible = false;
            // 
            // Choice2
            // 
            Choice2.AutoSize = true;
            Choice2.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice2.Location = new Point(557, 292);
            Choice2.Name = "Choice2";
            Choice2.Size = new Size(163, 43);
            Choice2.TabIndex = 27;
            Choice2.Text = "Choice2";
            Choice2.UseVisualStyleBackColor = true;
            Choice2.Visible = false;
            // 
            // Choice3
            // 
            Choice3.AutoSize = true;
            Choice3.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice3.Location = new Point(61, 374);
            Choice3.Name = "Choice3";
            Choice3.Size = new Size(163, 43);
            Choice3.TabIndex = 28;
            Choice3.Text = "Choice3";
            Choice3.UseVisualStyleBackColor = true;
            Choice3.Visible = false;
            // 
            // Choice4
            // 
            Choice4.AutoSize = true;
            Choice4.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice4.Location = new Point(557, 374);
            Choice4.Name = "Choice4";
            Choice4.Size = new Size(163, 43);
            Choice4.TabIndex = 29;
            Choice4.Text = "Choice4";
            Choice4.UseVisualStyleBackColor = true;
            Choice4.Visible = false;
            // 
            // QuestionClock
            // 
            QuestionClock.Interval = 1000;
            // 
            // Accept
            // 
            Accept.Location = new Point(221, 462);
            Accept.Name = "Accept";
            Accept.Size = new Size(75, 23);
            Accept.TabIndex = 30;
            Accept.Text = "Accept";
            Accept.UseVisualStyleBackColor = true;
            // 
            // Reject
            // 
            Reject.Location = new Point(489, 462);
            Reject.Name = "Reject";
            Reject.Size = new Size(75, 23);
            Reject.TabIndex = 31;
            Reject.Text = "Reject";
            Reject.UseVisualStyleBackColor = true;
            // 
            // Question1
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 537);
            Controls.Add(Reject);
            Controls.Add(Accept);
            Controls.Add(Choice4);
            Controls.Add(Choice3);
            Controls.Add(Choice2);
            Controls.Add(Choice1);
            Controls.Add(QuestionText3);
            Controls.Add(QuestionText2);
            Controls.Add(QuestionText1);
            Controls.Add(MasterButton);
            Controls.Add(Money);
            Controls.Add(Player1);
            Controls.Add(Player5);
            Controls.Add(Clock);
            Name = "Question1";
            Text = "Question 1";
            Load += new EventHandler(Question1_Load);
            ResumeLayout(false);
            PerformLayout();

        }

        internal Label Clock;
        internal Label Player1;
        internal Label Player5;
        internal Label Money;
        internal Button MasterButton;
        internal Label QuestionText1;
        internal Label QuestionText2;
        internal Label QuestionText3;
        internal CheckBox Choice1;
        internal CheckBox Choice2;
        internal CheckBox Choice3;
        internal CheckBox Choice4;
        internal Timer QuestionClock;
        internal Button Accept;
        internal Button Reject;
    }
}