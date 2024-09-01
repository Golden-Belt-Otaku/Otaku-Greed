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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(Opening));
            Button1 = new Button();
            Button1.Click += new EventHandler(Button1_Click);
            OpeningScript = new Label();
            SuspendLayout();
            // 
            // Button1
            // 
            Button1.Location = new Point(819, 479);
            Button1.Name = "Button1";
            Button1.Size = new Size(146, 23);
            Button1.TabIndex = 0;
            Button1.Text = "Next";
            Button1.UseVisualStyleBackColor = true;
            // 
            // OpeningScript
            // 
            OpeningScript.AutoSize = true;
            OpeningScript.Font = new Font("Microsoft Sans Serif", 27.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
            OpeningScript.Location = new Point(-7, 26);
            OpeningScript.Name = "OpeningScript";
            OpeningScript.Size = new Size(946, 336);
            OpeningScript.TabIndex = 1;
            OpeningScript.Text = resources.GetString("OpeningScript.Text");
            OpeningScript.Visible = false;
            // 
            // Opening
            // 
            AutoScaleDimensions = new SizeF(6.0f, 13.0f);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1008, 537);
            Controls.Add(OpeningScript);
            Controls.Add(Button1);
            Name = "Opening";
            Text = "Opening";
            ResumeLayout(false);
            PerformLayout();

        }

        internal Button Button1;
        internal Label OpeningScript;
    }
}