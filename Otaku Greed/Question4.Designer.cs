using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class Question4 : Form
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
            Choice5 = new CheckBox();
            Choice5.CheckedChanged += new EventHandler(Choice5_CheckedChanged);
            Player1 = new Label();
            Reject = new Button();
            Reject.Click += new EventHandler(Reject_Click);
            Accept = new Button();
            Accept.Click += new EventHandler(Accept_Click);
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
            MasterButton = new Button();
            MasterButton.Click += new EventHandler(MasterButton_Click);
            Money = new Label();
            Clock = new Label();
            QuestionClock = new Timer(components);
            QuestionClock.Tick += new EventHandler(QuestionClock_Tick);
            Player2 = new Label();
            SuspendLayout();
            // 
            // Choice5
            // 
            Choice5.AutoSize = true;
            Choice5.Font = new Font("Microsoft Sans Serif", 24.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice5.Location = new Point(341, 402);
            Choice5.Name = "Choice5";
            Choice5.Size = new Size(153, 41);
            Choice5.TabIndex = 62;
            Choice5.Text = "Choice5";
            Choice5.UseVisualStyleBackColor = true;
            Choice5.Visible = false;
            // 
            // Player1
            // 
            Player1.AutoSize = true;
            Player1.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player1.Location = new Point(443, 32);
            Player1.Name = "Player1";
            Player1.Size = new Size(94, 29);
            Player1.TabIndex = 60;
            Player1.Text = "Player1";
            // 
            // Reject
            // 
            Reject.Location = new Point(505, 481);
            Reject.Name = "Reject";
            Reject.Size = new Size(75, 23);
            Reject.TabIndex = 59;
            Reject.Text = "Reject";
            Reject.UseVisualStyleBackColor = true;
            // 
            // Accept
            // 
            Accept.Location = new Point(238, 481);
            Accept.Name = "Accept";
            Accept.Size = new Size(75, 23);
            Accept.TabIndex = 58;
            Accept.Text = "Accept";
            Accept.UseVisualStyleBackColor = true;
            // 
            // Choice4
            // 
            Choice4.AutoSize = true;
            Choice4.Font = new Font("Microsoft Sans Serif", 24.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice4.Location = new Point(573, 350);
            Choice4.Name = "Choice4";
            Choice4.Size = new Size(153, 41);
            Choice4.TabIndex = 57;
            Choice4.Text = "Choice4";
            Choice4.UseVisualStyleBackColor = true;
            Choice4.Visible = false;
            // 
            // Choice3
            // 
            Choice3.AutoSize = true;
            Choice3.Font = new Font("Microsoft Sans Serif", 24.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice3.Location = new Point(77, 350);
            Choice3.Name = "Choice3";
            Choice3.Size = new Size(153, 41);
            Choice3.TabIndex = 56;
            Choice3.Text = "Choice3";
            Choice3.UseVisualStyleBackColor = true;
            Choice3.Visible = false;
            // 
            // Choice2
            // 
            Choice2.AutoSize = true;
            Choice2.Font = new Font("Microsoft Sans Serif", 24.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice2.Location = new Point(573, 289);
            Choice2.Name = "Choice2";
            Choice2.Size = new Size(153, 41);
            Choice2.TabIndex = 55;
            Choice2.Text = "Choice2";
            Choice2.UseVisualStyleBackColor = true;
            Choice2.Visible = false;
            // 
            // Choice1
            // 
            Choice1.AutoSize = true;
            Choice1.Font = new Font("Microsoft Sans Serif", 24.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Choice1.Location = new Point(77, 289);
            Choice1.Name = "Choice1";
            Choice1.Size = new Size(151, 41);
            Choice1.TabIndex = 54;
            Choice1.Text = "Choice1";
            Choice1.UseVisualStyleBackColor = true;
            Choice1.Visible = false;
            // 
            // QuestionText3
            // 
            QuestionText3.AutoSize = true;
            QuestionText3.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText3.Location = new Point(70, 219);
            QuestionText3.Name = "QuestionText3";
            QuestionText3.Size = new Size(243, 39);
            QuestionText3.TabIndex = 53;
            QuestionText3.Text = "QuestionText3";
            QuestionText3.Visible = false;
            // 
            // QuestionText2
            // 
            QuestionText2.AutoSize = true;
            QuestionText2.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText2.Location = new Point(70, 180);
            QuestionText2.Name = "QuestionText2";
            QuestionText2.Size = new Size(243, 39);
            QuestionText2.TabIndex = 52;
            QuestionText2.Text = "QuestionText2";
            QuestionText2.Visible = false;
            // 
            // QuestionText1
            // 
            QuestionText1.AutoSize = true;
            QuestionText1.Font = new Font("Microsoft Sans Serif", 26.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
            QuestionText1.Location = new Point(70, 141);
            QuestionText1.Name = "QuestionText1";
            QuestionText1.Size = new Size(243, 39);
            QuestionText1.TabIndex = 51;
            QuestionText1.Text = "QuestionText1";
            QuestionText1.Visible = false;
            // 
            // MasterButton
            // 
            MasterButton.Location = new Point(869, 481);
            MasterButton.Name = "MasterButton";
            MasterButton.Size = new Size(134, 23);
            MasterButton.TabIndex = 50;
            MasterButton.Text = "Show Question";
            MasterButton.UseVisualStyleBackColor = true;
            // 
            // Money
            // 
            Money.AutoSize = true;
            Money.Font = new Font("Microsoft Sans Serif", 30.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money.Location = new Point(264, 83);
            Money.Name = "Money";
            Money.Size = new Size(185, 46);
            Money.TabIndex = 49;
            Money.Text = "¥100,000";
            // 
            // Clock
            // 
            Clock.AutoSize = true;
            Clock.Font = new Font("Microsoft Sans Serif", 30.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Clock.Location = new Point(65, 83);
            Clock.Name = "Clock";
            Clock.Size = new Size(64, 46);
            Clock.TabIndex = 48;
            Clock.Text = "60";
            // 
            // QuestionClock
            // 
            QuestionClock.Interval = 1000;
            // 
            // Player2
            // 
            Player2.AutoSize = true;
            Player2.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player2.Location = new Point(632, 32);
            Player2.Name = "Player2";
            Player2.Size = new Size(94, 29);
            Player2.TabIndex = 63;
            Player2.Text = "Player2";
            // 
            // Question4
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 537);
            Controls.Add(Player2);
            Controls.Add(Choice5);
            Controls.Add(Player1);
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
            Controls.Add(Clock);
            Name = "Question4";
            Text = "Question4";
            Load += new EventHandler(Question3_Load);
            ResumeLayout(false);
            PerformLayout();

        }

        internal CheckBox Choice5;
        internal Label Player1;
        internal Button Reject;
        internal Button Accept;
        internal CheckBox Choice4;
        internal CheckBox Choice3;
        internal CheckBox Choice2;
        internal CheckBox Choice1;
        internal Label QuestionText3;
        internal Label QuestionText2;
        internal Label QuestionText1;
        internal Button MasterButton;
        internal Label Money;
        internal Label Clock;
        internal Timer QuestionClock;
        internal Label Player2;
    }
}