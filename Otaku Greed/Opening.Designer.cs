namespace Otaku_Greed
{
    partial class Opening
    {
        /// <summary>
        /// Required by the Windows Form Designer
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Form overrides dispose to clean up the component list.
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
        /// NOTE: The following procedure is required by the Windows Form Designer
        /// It can be modified using the Windows Form Designer.
        /// Do not modify it using the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Opening));
            this.Button1 = new System.Windows.Forms.Button();
            this.OpeningScript = new System.Windows.Forms.Label();
            this.SuspendLayout();
            //
            // Button1
            //
            this.Button1.Location = new System.Drawing.Point(819, 479);
            this.Button1.Name = "Button1";
            this.Button1.Size = new System.Drawing.Size(146, 23);
            this.Button1.TabIndex = 0;
            this.Button1.Text = "Next";
            this.Button1.UseVisualStyleBackColor = true;
            this.Button1.Click += new System.EventHandler(this.Button1_Click);
            //
            // OpeningScript
            //
            this.OpeningScript.AutoSize = true;
            this.OpeningScript.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OpeningScript.Location = new System.Drawing.Point(19, 26);
            this.OpeningScript.Name = "OpeningScript";
            this.OpeningScript.Size = new System.Drawing.Size(946, 336);
            this.OpeningScript.TabIndex = 1;
            this.OpeningScript.Text = resources.GetString("OpeningScript.Text");
            this.OpeningScript.Visible = false;
            //
            // Opening
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 537);
            this.Controls.Add(this.OpeningScript);
            this.Controls.Add(this.Button1);
            this.Name = "Opening";
            this.Text = "Opening";
            this.Load += new System.EventHandler(this.Opening_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button Button1;
        internal System.Windows.Forms.Label OpeningScript;
    }
}
