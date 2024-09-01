using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class Question6 : Form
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
            QuestionClock = new Timer(components);
            QuestionClock.Tick += new EventHandler(QuestionClock_Tick);
            btnFreebie = new Button();
            btnFreebie.Click += new EventHandler(btnFreebie_Click);
            MasterButton = new Button();
            MasterButton.Click += new EventHandler(MasterButton_Click);
            Choice6 = new CheckBox();
            Choice6.CheckedChanged += new EventHandler(Choice6_CheckedChanged);
            Choice5 = new CheckBox();
            Choice5.CheckedChanged += new EventHandler(Choice5_CheckedChanged);
            Choice4 = new CheckBox();
            Choice4.CheckedChanged += new EventHandler(Choice4_CheckedChanged);
            Choice3 = new CheckBox();
            Choice3.CheckedChanged += new EventHandler(Choice3_CheckedChanged);
            Choice2 = new CheckBox();
            Choice2.CheckedChanged += new EventHandler(Choice2_CheckedChanged);
            Choice1 = new CheckBox();
            Choice1.CheckedChanged += new EventHandler(Choice1_CheckedChanged);
            QuestionText3 = new Label();
            QuestionText2 = new Label();
            QuestionText1 = new Label();
            Money = new Label();
            Clock = new Label();
            Player3 = new Label();
            Player2 = new Label();
            Player1 = new Label();
            Player4 = new Label();
            Player5 = new Label();
            Choice7 = new CheckBox();
            Choice7.CheckedChanged += new EventHandler(Choice7_CheckedChanged);
            SuspendLayout();
            // 
            // QuestionClock
            // 
            QuestionClock.Interval = 1000;
            // 
            // btnFreebie
            // 
            btnFreebie.Location = new Point(417, 502);
            btnFreebie.Name = "btnFreebie";
            btnFreebie.Size = new Size(75, 23);
            btnFreebie.TabIndex = 143;
            btnFreebie.Text = "Freebie";
            btnFreebie.UseVisualStyleBackColor = true;
            // 
            // MasterButton
            // 
            MasterButton.Location = new Point(703, 502);
            MasterButton.Name = "MasterButton";
            MasterButton.Size = new Size(252, 23);
            MasterButton.TabIndex = 141;
            MasterButton.Text = "Show Question";
            MasterButton.UseVisualStyleBackColor = true;
            // 
            // Choice6
            // 
            Choice6.AutoSize = true;
            Choice6.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice6.Location = new Point(511, 357);
            Choice6.Name = "Choice6";
            Choice6.Size = new Size(141, 37);
            Choice6.TabIndex = 140;
            Choice6.Text = "Choice6";
            Choice6.UseVisualStyleBackColor = true;
            Choice6.Visible = false;
            // 
            // Choice5
            // 
            Choice5.AutoSize = true;
            Choice5.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice5.Location = new Point(69, 357);
            Choice5.Name = "Choice5";
            Choice5.Size = new Size(141, 37);
            Choice5.TabIndex = 139;
            Choice5.Text = "Choice5";
            Choice5.UseVisualStyleBackColor = true;
            Choice5.Visible = false;
            // 
            // Choice4
            // 
            Choice4.AutoSize = true;
            Choice4.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice4.Location = new Point(511, 304);
            Choice4.Name = "Choice4";
            Choice4.Size = new Size(141, 37);
            Choice4.TabIndex = 138;
            Choice4.Text = "Choice4";
            Choice4.UseVisualStyleBackColor = true;
            Choice4.Visible = false;
            // 
            // Choice3
            // 
            Choice3.AutoSize = true;
            Choice3.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice3.Location = new Point(69, 304);
            Choice3.Name = "Choice3";
            Choice3.Size = new Size(141, 37);
            Choice3.TabIndex = 137;
            Choice3.Text = "Choice3";
            Choice3.UseVisualStyleBackColor = true;
            Choice3.Visible = false;
            // 
            // Choice2
            // 
            Choice2.AutoSize = true;
            Choice2.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice2.Location = new Point(511, 243);
            Choice2.Name = "Choice2";
            Choice2.Size = new Size(141, 37);
            Choice2.TabIndex = 136;
            Choice2.Text = "Choice2";
            Choice2.UseVisualStyleBackColor = true;
            Choice2.Visible = false;
            // 
            // Choice1
            // 
            Choice1.AutoSize = true;
            Choice1.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice1.Location = new Point(69, 243);
            Choice1.Name = "Choice1";
            Choice1.Size = new Size(141, 37);
            Choice1.TabIndex = 135;
            Choice1.Text = "Choice1";
            Choice1.UseVisualStyleBackColor = true;
            Choice1.Visible = false;
            // 
            // QuestionText3
            // 
            QuestionText3.AutoSize = true;
            QuestionText3.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText3.Location = new Point(63, 185);
            QuestionText3.Name = "QuestionText3";
            QuestionText3.Size = new Size(205, 33);
            QuestionText3.TabIndex = 134;
            QuestionText3.Text = "QuestionText3";
            QuestionText3.Visible = false;
            // 
            // QuestionText2
            // 
            QuestionText2.AutoSize = true;
            QuestionText2.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText2.Location = new Point(63, 146);
            QuestionText2.Name = "QuestionText2";
            QuestionText2.Size = new Size(205, 33);
            QuestionText2.TabIndex = 133;
            QuestionText2.Text = "QuestionText2";
            QuestionText2.Visible = false;
            // 
            // QuestionText1
            // 
            QuestionText1.AutoSize = true;
            QuestionText1.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText1.Location = new Point(63, 107);
            QuestionText1.Name = "QuestionText1";
            QuestionText1.Size = new Size(205, 33);
            QuestionText1.TabIndex = 132;
            QuestionText1.Text = "QuestionText1";
            QuestionText1.Visible = false;
            // 
            // Money
            // 
            Money.AutoSize = true;
            Money.Font = new Font("Microsoft Sans Serif", 20.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money.Location = new Point(252, 64);
            Money.Name = "Money";
            Money.Size = new Size(127, 31);
            Money.TabIndex = 131;
            Money.Text = "¥500,000";
            // 
            // Clock
            // 
            Clock.AutoSize = true;
            Clock.Font = new Font("Microsoft Sans Serif", 20.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Clock.Location = new Point(53, 64);
            Clock.Name = "Clock";
            Clock.Size = new Size(59, 31);
            Clock.TabIndex = 130;
            Clock.Text = "180";
            // 
            // Player3
            // 
            Player3.AutoSize = true;
            Player3.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player3.Location = new Point(807, 24);
            Player3.Name = "Player3";
            Player3.Size = new Size(94, 29);
            Player3.TabIndex = 129;
            Player3.Text = "Player3";
            // 
            // Player2
            // 
            Player2.AutoSize = true;
            Player2.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player2.Location = new Point(632, 24);
            Player2.Name = "Player2";
            Player2.Size = new Size(94, 29);
            Player2.TabIndex = 128;
            Player2.Text = "Player2";
            // 
            // Player1
            // 
            Player1.AutoSize = true;
            Player1.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player1.Location = new Point(452, 24);
            Player1.Name = "Player1";
            Player1.Size = new Size(94, 29);
            Player1.TabIndex = 127;
            Player1.Text = "Player1";
            // 
            // Player4
            // 
            Player4.AutoSize = true;
            Player4.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player4.Location = new Point(276, 24);
            Player4.Name = "Player4";
            Player4.Size = new Size(94, 29);
            Player4.TabIndex = 126;
            Player4.Text = "Player4";
            // 
            // Player5
            // 
            Player5.AutoSize = true;
            Player5.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player5.Location = new Point(118, 24);
            Player5.Name = "Player5";
            Player5.Size = new Size(94, 29);
            Player5.TabIndex = 125;
            Player5.Text = "Player5";
            // 
            // Choice7
            // 
            Choice7.AutoSize = true;
            Choice7.Font = new Font("Microsoft Sans Serif", 21.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice7.Location = new Point(309, 419);
            Choice7.Name = "Choice7";
            Choice7.Size = new Size(141, 37);
            Choice7.TabIndex = 144;
            Choice7.Text = "Choice7";
            Choice7.UseVisualStyleBackColor = true;
            Choice7.Visible = false;
            // 
            // Question6
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 537);
            Controls.Add(Choice7);
            Controls.Add(btnFreebie);
            Controls.Add(MasterButton);
            Controls.Add(Choice6);
            Controls.Add(Choice5);
            Controls.Add(Choice4);
            Controls.Add(Choice3);
            Controls.Add(Choice2);
            Controls.Add(Choice1);
            Controls.Add(QuestionText3);
            Controls.Add(QuestionText2);
            Controls.Add(QuestionText1);
            Controls.Add(Money);
            Controls.Add(Clock);
            Controls.Add(Player3);
            Controls.Add(Player2);
            Controls.Add(Player1);
            Controls.Add(Player4);
            Controls.Add(Player5);
            Name = "Question6";
            Text = "Question6";
            Load += new EventHandler(Question6_Load);
            ResumeLayout(false);
            PerformLayout();

        }

        internal Timer QuestionClock;
        internal Button btnFreebie;
        internal Button MasterButton;
        internal CheckBox Choice6;
        internal CheckBox Choice5;
        internal CheckBox Choice4;
        internal CheckBox Choice3;
        internal CheckBox Choice2;
        internal CheckBox Choice1;
        internal Label QuestionText3;
        internal Label QuestionText2;
        internal Label QuestionText1;
        internal Label Money;
        internal Label Clock;
        internal Label Player3;
        internal Label Player2;
        internal Label Player1;
        internal Label Player4;
        internal Label Player5;
        internal CheckBox Choice7;
    }
}