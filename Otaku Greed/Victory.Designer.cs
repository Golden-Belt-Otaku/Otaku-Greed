using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class Victory : Form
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(Victory));
            PlayOn = new Button();
            PlayOn.Click += new EventHandler(PlayOn_Click);
            Money8 = new Label();
            Money7 = new Label();
            Money6 = new Label();
            Money5 = new Label();
            Money4 = new Label();
            Money3 = new Label();
            Money2 = new Label();
            Money1 = new Label();
            Player3 = new Label();
            Player2 = new Label();
            Player1 = new Label();
            Player4 = new Label();
            Player5 = new Label();
            Script = new Label();
            SuspendLayout();
            // 
            // PlayOn
            // 
            PlayOn.Location = new Point(480, 486);
            PlayOn.Name = "PlayOn";
            PlayOn.Size = new Size(138, 23);
            PlayOn.TabIndex = 137;
            PlayOn.Text = "Play On";
            PlayOn.UseVisualStyleBackColor = true;
            // 
            // Money8
            // 
            Money8.AutoSize = true;
            Money8.BackColor = Color.Green;
            Money8.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
            Money8.ForeColor = Color.White;
            Money8.Location = new Point(28, 134);
            Money8.Name = "Money8";
            Money8.Size = new Size(139, 29);
            Money8.TabIndex = 136;
            Money8.Text = "¥2,000,000";
            // 
            // Money7
            // 
            Money7.AutoSize = true;
            Money7.BackColor = Color.Green;
            Money7.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money7.ForeColor = Color.White;
            Money7.Location = new Point(28, 163);
            Money7.Name = "Money7";
            Money7.Size = new Size(129, 29);
            Money7.TabIndex = 135;
            Money7.Text = "¥1,000,000";
            // 
            // Money6
            // 
            Money6.AutoSize = true;
            Money6.BackColor = Color.Green;
            Money6.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money6.ForeColor = Color.White;
            Money6.Location = new Point(28, 192);
            Money6.Name = "Money6";
            Money6.Size = new Size(110, 29);
            Money6.TabIndex = 134;
            Money6.Text = "¥500,000";
            // 
            // Money5
            // 
            Money5.AutoSize = true;
            Money5.BackColor = Color.Green;
            Money5.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money5.ForeColor = Color.White;
            Money5.Location = new Point(28, 221);
            Money5.Name = "Money5";
            Money5.Size = new Size(110, 29);
            Money5.TabIndex = 133;
            Money5.Text = "¥200,000";
            // 
            // Money4
            // 
            Money4.AutoSize = true;
            Money4.BackColor = Color.Green;
            Money4.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money4.ForeColor = Color.White;
            Money4.Location = new Point(28, 250);
            Money4.Name = "Money4";
            Money4.Size = new Size(110, 29);
            Money4.TabIndex = 132;
            Money4.Text = "¥100,000";
            // 
            // Money3
            // 
            Money3.AutoSize = true;
            Money3.BackColor = Color.Green;
            Money3.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money3.ForeColor = Color.White;
            Money3.Location = new Point(28, 279);
            Money3.Name = "Money3";
            Money3.Size = new Size(97, 29);
            Money3.TabIndex = 131;
            Money3.Text = "¥75,000";
            // 
            // Money2
            // 
            Money2.AutoSize = true;
            Money2.BackColor = Color.Green;
            Money2.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money2.ForeColor = Color.White;
            Money2.Location = new Point(28, 308);
            Money2.Name = "Money2";
            Money2.Size = new Size(97, 29);
            Money2.TabIndex = 130;
            Money2.Text = "¥50,000";
            // 
            // Money1
            // 
            Money1.AutoSize = true;
            Money1.BackColor = Color.Green;
            Money1.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money1.ForeColor = Color.White;
            Money1.Location = new Point(28, 337);
            Money1.Name = "Money1";
            Money1.Size = new Size(97, 29);
            Money1.TabIndex = 129;
            Money1.Text = "¥25,000";
            // 
            // Player3
            // 
            Player3.AutoSize = true;
            Player3.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player3.Location = new Point(830, 28);
            Player3.Name = "Player3";
            Player3.Size = new Size(94, 29);
            Player3.TabIndex = 128;
            Player3.Text = "Player3";
            // 
            // Player2
            // 
            Player2.AutoSize = true;
            Player2.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player2.Location = new Point(655, 28);
            Player2.Name = "Player2";
            Player2.Size = new Size(94, 29);
            Player2.TabIndex = 127;
            Player2.Text = "Player2";
            // 
            // Player1
            // 
            Player1.AutoSize = true;
            Player1.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player1.Location = new Point(475, 28);
            Player1.Name = "Player1";
            Player1.Size = new Size(94, 29);
            Player1.TabIndex = 126;
            Player1.Text = "Player1";
            // 
            // Player4
            // 
            Player4.AutoSize = true;
            Player4.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player4.Location = new Point(299, 28);
            Player4.Name = "Player4";
            Player4.Size = new Size(94, 29);
            Player4.TabIndex = 125;
            Player4.Text = "Player4";
            // 
            // Player5
            // 
            Player5.AutoSize = true;
            Player5.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player5.Location = new Point(141, 28);
            Player5.Name = "Player5";
            Player5.Size = new Size(94, 29);
            Player5.TabIndex = 124;
            Player5.Text = "Player5";
            // 
            // Script
            // 
            Script.AutoSize = true;
            Script.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Script.Location = new Point(185, 105);
            Script.Name = "Script";
            Script.Size = new Size(465, 203);
            Script.TabIndex = 123;
            Script.Text = resources.GetString("Script.Text");
            // 
            // Victory
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 537);
            Controls.Add(PlayOn);
            Controls.Add(Money8);
            Controls.Add(Money7);
            Controls.Add(Money6);
            Controls.Add(Money5);
            Controls.Add(Money4);
            Controls.Add(Money3);
            Controls.Add(Money2);
            Controls.Add(Money1);
            Controls.Add(Player3);
            Controls.Add(Player2);
            Controls.Add(Player1);
            Controls.Add(Player4);
            Controls.Add(Player5);
            Controls.Add(Script);
            Name = "Victory";
            Text = "Victory";
            Load += new EventHandler(Victory_Load);
            ResumeLayout(false);
            PerformLayout();

        }

        internal Button PlayOn;
        internal Label Money8;
        internal Label Money7;
        internal Label Money6;
        internal Label Money5;
        internal Label Money4;
        internal Label Money3;
        internal Label Money2;
        internal Label Money1;
        internal Label Player3;
        internal Label Player2;
        internal Label Player1;
        internal Label Player4;
        internal Label Player5;
        internal Label Script;
    }
}