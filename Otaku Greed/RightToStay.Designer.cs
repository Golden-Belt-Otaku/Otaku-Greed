using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class RightToStay : Form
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(RightToStay));
            ButtonA = new Button();
            ButtonA.Click += new EventHandler(ButtonA_Click);
            ButtonB = new Button();
            ButtonB.Click += new EventHandler(ButtonB_Click);
            ButtonC = new Button();
            ButtonC.Click += new EventHandler(ButtonC_Click);
            ButtonD = new Button();
            ButtonD.Click += new EventHandler(ButtonD_Click);
            ButtonE = new Button();
            ButtonE.Click += new EventHandler(ButtonE_Click);
            ButtonF = new Button();
            ButtonF.Click += new EventHandler(ButtonF_Click);
            LabelA = new Label();
            LabelB = new Label();
            LabelC = new Label();
            LabelD = new Label();
            LabelE = new Label();
            LabelF = new Label();
            MasterButton = new Button();
            MasterButton.Click += new EventHandler(MasterButton_Click);
            Script = new Label();
            Script.Click += new EventHandler(Script_Click);
            SuspendLayout();
            // 
            // ButtonA
            // 
            ButtonA.Location = new Point(108, 364);
            ButtonA.Name = "ButtonA";
            ButtonA.Size = new Size(75, 23);
            ButtonA.TabIndex = 0;
            ButtonA.Text = "Button1";
            ButtonA.UseVisualStyleBackColor = true;
            ButtonA.Visible = false;
            // 
            // ButtonB
            // 
            ButtonB.Location = new Point(245, 364);
            ButtonB.Name = "ButtonB";
            ButtonB.Size = new Size(75, 23);
            ButtonB.TabIndex = 1;
            ButtonB.Text = "Button2";
            ButtonB.UseVisualStyleBackColor = true;
            ButtonB.Visible = false;
            // 
            // ButtonC
            // 
            ButtonC.Location = new Point(372, 364);
            ButtonC.Name = "ButtonC";
            ButtonC.Size = new Size(75, 23);
            ButtonC.TabIndex = 2;
            ButtonC.Text = "Button3";
            ButtonC.UseVisualStyleBackColor = true;
            ButtonC.Visible = false;
            // 
            // ButtonD
            // 
            ButtonD.Location = new Point(526, 364);
            ButtonD.Name = "ButtonD";
            ButtonD.Size = new Size(75, 23);
            ButtonD.TabIndex = 3;
            ButtonD.Text = "Button4";
            ButtonD.UseVisualStyleBackColor = true;
            ButtonD.Visible = false;
            // 
            // ButtonE
            // 
            ButtonE.Location = new Point(645, 364);
            ButtonE.Name = "ButtonE";
            ButtonE.Size = new Size(75, 23);
            ButtonE.TabIndex = 4;
            ButtonE.Text = "Button5";
            ButtonE.UseVisualStyleBackColor = true;
            ButtonE.Visible = false;
            // 
            // ButtonF
            // 
            ButtonF.Location = new Point(761, 364);
            ButtonF.Name = "ButtonF";
            ButtonF.Size = new Size(75, 23);
            ButtonF.TabIndex = 5;
            ButtonF.Text = "Button6";
            ButtonF.UseVisualStyleBackColor = true;
            ButtonF.Visible = false;
            // 
            // LabelA
            // 
            LabelA.AutoSize = true;
            LabelA.Location = new Point(129, 369);
            LabelA.Name = "LabelA";
            LabelA.Size = new Size(39, 13);
            LabelA.TabIndex = 6;
            LabelA.Text = "Label1";
            LabelA.Visible = false;
            // 
            // LabelB
            // 
            LabelB.AutoSize = true;
            LabelB.Location = new Point(264, 369);
            LabelB.Name = "LabelB";
            LabelB.Size = new Size(39, 13);
            LabelB.TabIndex = 7;
            LabelB.Text = "Label2";
            LabelB.Visible = false;
            // 
            // LabelC
            // 
            LabelC.AutoSize = true;
            LabelC.Location = new Point(390, 369);
            LabelC.Name = "LabelC";
            LabelC.Size = new Size(39, 13);
            LabelC.TabIndex = 8;
            LabelC.Text = "Label3";
            LabelC.Visible = false;
            // 
            // LabelD
            // 
            LabelD.AutoSize = true;
            LabelD.Location = new Point(544, 369);
            LabelD.Name = "LabelD";
            LabelD.Size = new Size(39, 13);
            LabelD.TabIndex = 9;
            LabelD.Text = "Label4";
            LabelD.Visible = false;
            // 
            // LabelE
            // 
            LabelE.AutoSize = true;
            LabelE.Location = new Point(662, 369);
            LabelE.Name = "LabelE";
            LabelE.Size = new Size(39, 13);
            LabelE.TabIndex = 10;
            LabelE.Text = "Label5";
            LabelE.Visible = false;
            // 
            // LabelF
            // 
            LabelF.AutoSize = true;
            LabelF.Location = new Point(779, 369);
            LabelF.Name = "LabelF";
            LabelF.Size = new Size(39, 13);
            LabelF.TabIndex = 11;
            LabelF.Text = "Label6";
            LabelF.Visible = false;
            // 
            // MasterButton
            // 
            MasterButton.Location = new Point(421, 442);
            MasterButton.Name = "MasterButton";
            MasterButton.Size = new Size(123, 23);
            MasterButton.TabIndex = 12;
            MasterButton.Text = "Load Right to Stay";
            MasterButton.UseVisualStyleBackColor = true;
            // 
            // Script
            // 
            Script.AutoSize = true;
            Script.Font = new Font("Microsoft Sans Serif", 18.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
            Script.Location = new Point(12, 9);
            Script.Name = "Script";
            Script.Size = new Size(999, 406);
            Script.TabIndex = 13;
            Script.Text = resources.GetString("Script.Text");
            // 
            // RightToStay
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 537);
            Controls.Add(Script);
            Controls.Add(MasterButton);
            Controls.Add(ButtonF);
            Controls.Add(ButtonE);
            Controls.Add(LabelF);
            Controls.Add(LabelE);
            Controls.Add(ButtonD);
            Controls.Add(LabelD);
            Controls.Add(ButtonC);
            Controls.Add(LabelC);
            Controls.Add(ButtonB);
            Controls.Add(LabelB);
            Controls.Add(ButtonA);
            Controls.Add(LabelA);
            Name = "RightToStay";
            Text = "Right To Stay";
            Load += new EventHandler(RightToStay_Load);
            ResumeLayout(false);
            PerformLayout();

        }

        internal Button ButtonA;
        internal Button ButtonB;
        internal Button ButtonC;
        internal Button ButtonD;
        internal Button ButtonE;
        internal Button ButtonF;
        internal Label LabelA;
        internal Label LabelB;
        internal Label LabelC;
        internal Label LabelD;
        internal Label LabelE;
        internal Label LabelF;
        internal Button MasterButton;
        internal Label Script;
    }
}