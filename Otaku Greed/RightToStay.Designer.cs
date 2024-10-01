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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RightToStay));
            ButtonA = new Button();
            ButtonB = new Button();
            ButtonC = new Button();
            ButtonD = new Button();
            ButtonE = new Button();
            ButtonF = new Button();
            LabelA = new Label();
            LabelB = new Label();
            LabelC = new Label();
            LabelD = new Label();
            LabelE = new Label();
            LabelF = new Label();
            MasterButton = new Button();
            Script = new Label();
            SuspendLayout();
            // 
            // ButtonA
            // 
            ButtonA.Location = new Point(126, 420);
            ButtonA.Margin = new Padding(4, 3, 4, 3);
            ButtonA.Name = "ButtonA";
            ButtonA.Size = new Size(88, 27);
            ButtonA.TabIndex = 0;
            ButtonA.Text = "Button1";
            ButtonA.UseVisualStyleBackColor = true;
            ButtonA.Visible = false;
            ButtonA.Click += ButtonA_Click;
            // 
            // ButtonB
            // 
            ButtonB.Location = new Point(286, 420);
            ButtonB.Margin = new Padding(4, 3, 4, 3);
            ButtonB.Name = "ButtonB";
            ButtonB.Size = new Size(88, 27);
            ButtonB.TabIndex = 1;
            ButtonB.Text = "Button2";
            ButtonB.UseVisualStyleBackColor = true;
            ButtonB.Visible = false;
            ButtonB.Click += ButtonB_Click;
            // 
            // ButtonC
            // 
            ButtonC.Location = new Point(434, 420);
            ButtonC.Margin = new Padding(4, 3, 4, 3);
            ButtonC.Name = "ButtonC";
            ButtonC.Size = new Size(88, 27);
            ButtonC.TabIndex = 2;
            ButtonC.Text = "Button3";
            ButtonC.UseVisualStyleBackColor = true;
            ButtonC.Visible = false;
            ButtonC.Click += ButtonC_Click;
            // 
            // ButtonD
            // 
            ButtonD.Location = new Point(614, 420);
            ButtonD.Margin = new Padding(4, 3, 4, 3);
            ButtonD.Name = "ButtonD";
            ButtonD.Size = new Size(88, 27);
            ButtonD.TabIndex = 3;
            ButtonD.Text = "Button4";
            ButtonD.UseVisualStyleBackColor = true;
            ButtonD.Visible = false;
            ButtonD.Click += ButtonD_Click;
            // 
            // ButtonE
            // 
            ButtonE.Location = new Point(752, 420);
            ButtonE.Margin = new Padding(4, 3, 4, 3);
            ButtonE.Name = "ButtonE";
            ButtonE.Size = new Size(88, 27);
            ButtonE.TabIndex = 4;
            ButtonE.Text = "Button5";
            ButtonE.UseVisualStyleBackColor = true;
            ButtonE.Visible = false;
            ButtonE.Click += ButtonE_Click;
            // 
            // ButtonF
            // 
            ButtonF.Location = new Point(888, 420);
            ButtonF.Margin = new Padding(4, 3, 4, 3);
            ButtonF.Name = "ButtonF";
            ButtonF.Size = new Size(88, 27);
            ButtonF.TabIndex = 5;
            ButtonF.Text = "Button6";
            ButtonF.UseVisualStyleBackColor = true;
            ButtonF.Visible = false;
            ButtonF.Click += ButtonF_Click;
            // 
            // LabelA
            // 
            LabelA.AutoSize = true;
            LabelA.Location = new Point(150, 426);
            LabelA.Margin = new Padding(4, 0, 4, 0);
            LabelA.Name = "LabelA";
            LabelA.Size = new Size(41, 15);
            LabelA.TabIndex = 6;
            LabelA.Text = "Label1";
            LabelA.Visible = false;
            // 
            // LabelB
            // 
            LabelB.AutoSize = true;
            LabelB.Location = new Point(308, 426);
            LabelB.Margin = new Padding(4, 0, 4, 0);
            LabelB.Name = "LabelB";
            LabelB.Size = new Size(41, 15);
            LabelB.TabIndex = 7;
            LabelB.Text = "Label2";
            LabelB.Visible = false;
            // 
            // LabelC
            // 
            LabelC.AutoSize = true;
            LabelC.Location = new Point(455, 426);
            LabelC.Margin = new Padding(4, 0, 4, 0);
            LabelC.Name = "LabelC";
            LabelC.Size = new Size(41, 15);
            LabelC.TabIndex = 8;
            LabelC.Text = "Label3";
            LabelC.Visible = false;
            // 
            // LabelD
            // 
            LabelD.AutoSize = true;
            LabelD.Location = new Point(635, 426);
            LabelD.Margin = new Padding(4, 0, 4, 0);
            LabelD.Name = "LabelD";
            LabelD.Size = new Size(41, 15);
            LabelD.TabIndex = 9;
            LabelD.Text = "Label4";
            LabelD.Visible = false;
            // 
            // LabelE
            // 
            LabelE.AutoSize = true;
            LabelE.Location = new Point(772, 426);
            LabelE.Margin = new Padding(4, 0, 4, 0);
            LabelE.Name = "LabelE";
            LabelE.Size = new Size(41, 15);
            LabelE.TabIndex = 10;
            LabelE.Text = "Label5";
            LabelE.Visible = false;
            // 
            // LabelF
            // 
            LabelF.AutoSize = true;
            LabelF.Location = new Point(909, 426);
            LabelF.Margin = new Padding(4, 0, 4, 0);
            LabelF.Name = "LabelF";
            LabelF.Size = new Size(41, 15);
            LabelF.TabIndex = 11;
            LabelF.Text = "Label6";
            LabelF.Visible = false;
            // 
            // MasterButton
            // 
            MasterButton.Location = new Point(491, 510);
            MasterButton.Margin = new Padding(4, 3, 4, 3);
            MasterButton.Name = "MasterButton";
            MasterButton.Size = new Size(144, 27);
            MasterButton.TabIndex = 12;
            MasterButton.Text = "Load Right to Stay";
            MasterButton.UseVisualStyleBackColor = true;
            MasterButton.Click += MasterButton_Click;
            // 
            // Script
            // 
            Script.AutoSize = true;
            Script.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Script.Location = new Point(13, 9);
            Script.Margin = new Padding(4, 0, 4, 0);
            Script.Name = "Script";
            Script.Size = new Size(1169, 377);
            Script.TabIndex = 13;
            Script.Text = resources.GetString("Script.Text");
            Script.Click += Script_Click;
            // 
            // RightToStay
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1176, 620);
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
            Margin = new Padding(4, 3, 4, 3);
            Name = "RightToStay";
            Text = "Right To Stay";
            Load += RightToStay_Load;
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