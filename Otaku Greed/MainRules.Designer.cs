using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class MainRules : Form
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
            Script = new Label();
            Player3 = new Label();
            Player2 = new Label();
            Player1 = new Label();
            Player4 = new Label();
            Player5 = new Label();
            Money1 = new Label();
            Money2 = new Label();
            Money3 = new Label();
            Money4 = new Label();
            Money5 = new Label();
            Money6 = new Label();
            Money7 = new Label();
            Money8 = new Label();
            MasterButton = new Button();
            MasterButton.Click += new EventHandler(MasterButton_Click);
            SuspendLayout();
            // 
            // Script
            // 
            Script.AutoSize = true;
            Script.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Script.Location = new Point(279, 102);
            Script.Name = "Script";
            Script.Size = new Size(457, 29);
            Script.TabIndex = 0;
            Script.Text = "Every Otaku Team has a common enemy.";
            // 
            // Player3
            // 
            Player3.AutoSize = true;
            Player3.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player3.Location = new Point(828, 20);
            Player3.Name = "Player3";
            Player3.Size = new Size(94, 29);
            Player3.TabIndex = 15;
            Player3.Text = "Player3";
            // 
            // Player2
            // 
            Player2.AutoSize = true;
            Player2.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player2.Location = new Point(653, 20);
            Player2.Name = "Player2";
            Player2.Size = new Size(94, 29);
            Player2.TabIndex = 14;
            Player2.Text = "Player2";
            // 
            // Player1
            // 
            Player1.AutoSize = true;
            Player1.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player1.Location = new Point(473, 20);
            Player1.Name = "Player1";
            Player1.Size = new Size(94, 29);
            Player1.TabIndex = 13;
            Player1.Text = "Player1";
            // 
            // Player4
            // 
            Player4.AutoSize = true;
            Player4.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player4.Location = new Point(297, 20);
            Player4.Name = "Player4";
            Player4.Size = new Size(94, 29);
            Player4.TabIndex = 12;
            Player4.Text = "Player4";
            // 
            // Player5
            // 
            Player5.AutoSize = true;
            Player5.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Player5.Location = new Point(139, 20);
            Player5.Name = "Player5";
            Player5.Size = new Size(94, 29);
            Player5.TabIndex = 11;
            Player5.Text = "Player5";
            // 
            // Money1
            // 
            Money1.AutoSize = true;
            Money1.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money1.Location = new Point(31, 377);
            Money1.Name = "Money1";
            Money1.Size = new Size(97, 29);
            Money1.TabIndex = 16;
            Money1.Text = "¥25,000";
            // 
            // Money2
            // 
            Money2.AutoSize = true;
            Money2.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money2.Location = new Point(31, 348);
            Money2.Name = "Money2";
            Money2.Size = new Size(97, 29);
            Money2.TabIndex = 17;
            Money2.Text = "¥50,000";
            // 
            // Money3
            // 
            Money3.AutoSize = true;
            Money3.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money3.Location = new Point(31, 319);
            Money3.Name = "Money3";
            Money3.Size = new Size(97, 29);
            Money3.TabIndex = 18;
            Money3.Text = "¥75,000";
            // 
            // Money4
            // 
            Money4.AutoSize = true;
            Money4.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money4.Location = new Point(31, 290);
            Money4.Name = "Money4";
            Money4.Size = new Size(110, 29);
            Money4.TabIndex = 19;
            Money4.Text = "¥100,000";
            // 
            // Money5
            // 
            Money5.AutoSize = true;
            Money5.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money5.Location = new Point(31, 261);
            Money5.Name = "Money5";
            Money5.Size = new Size(110, 29);
            Money5.TabIndex = 20;
            Money5.Text = "¥200,000";
            // 
            // Money6
            // 
            Money6.AutoSize = true;
            Money6.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money6.Location = new Point(31, 232);
            Money6.Name = "Money6";
            Money6.Size = new Size(110, 29);
            Money6.TabIndex = 21;
            Money6.Text = "¥500,000";
            // 
            // Money7
            // 
            Money7.AutoSize = true;
            Money7.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money7.Location = new Point(31, 203);
            Money7.Name = "Money7";
            Money7.Size = new Size(129, 29);
            Money7.TabIndex = 22;
            Money7.Text = "¥1,000,000";
            // 
            // Money8
            // 
            Money8.AutoSize = true;
            Money8.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Money8.Location = new Point(31, 174);
            Money8.Name = "Money8";
            Money8.Size = new Size(129, 29);
            Money8.TabIndex = 23;
            Money8.Text = "¥2,000,000";
            // 
            // MasterButton
            // 
            MasterButton.Location = new Point(805, 464);
            MasterButton.Name = "MasterButton";
            MasterButton.Size = new Size(75, 23);
            MasterButton.TabIndex = 24;
            MasterButton.Text = "Next";
            MasterButton.UseVisualStyleBackColor = true;
            // 
            // MainRules
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1068, 537);
            Controls.Add(MasterButton);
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
            Name = "MainRules";
            Text = "Main Rules";
            Load += new EventHandler(MainRules_Load);
            ResumeLayout(false);
            PerformLayout();

        }

        internal Label Script;
        internal Label Player3;
        internal Label Player2;
        internal Label Player1;
        internal Label Player4;
        internal Label Player5;
        internal Label Money1;
        internal Label Money2;
        internal Label Money3;
        internal Label Money4;
        internal Label Money5;
        internal Label Money6;
        internal Label Money7;
        internal Label Money8;
        internal Button MasterButton;
    }
}