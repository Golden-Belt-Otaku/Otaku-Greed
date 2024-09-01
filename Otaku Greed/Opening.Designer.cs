using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Otaku_Greed
{
    [Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
    public partial class Opening : Form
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Opening));
            Button1 = new Button();
            OpeningScript = new Label();
            SuspendLayout();
            // 
            // Button1
            // 
            Button1.Location = new Point(955, 553);
            Button1.Margin = new Padding(4, 3, 4, 3);
            Button1.Name = "Button1";
            Button1.Size = new Size(170, 27);
            Button1.TabIndex = 0;
            Button1.Text = "Next";
            Button1.UseVisualStyleBackColor = true;
            Button1.Click += Button1_Click;
            // 
            // OpeningScript
            // 
            OpeningScript.AutoSize = true;
            OpeningScript.Font = new Font("Microsoft Sans Serif", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            OpeningScript.Location = new Point(13, 30);
            OpeningScript.Margin = new Padding(4, 0, 4, 0);
            OpeningScript.Name = "OpeningScript";
            OpeningScript.Size = new Size(946, 336);
            OpeningScript.TabIndex = 1;
            OpeningScript.Text = resources.GetString("OpeningScript.Text");
            OpeningScript.Visible = false;
            // 
            // Opening
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1176, 620);
            Controls.Add(OpeningScript);
            Controls.Add(Button1);
            Margin = new Padding(4, 3, 4, 3);
            Name = "Opening";
            Text = "Opening";
            ResumeLayout(false);
            PerformLayout();
        }

        internal Button Button1;
        internal Label OpeningScript;
    }
}