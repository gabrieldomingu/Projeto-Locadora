namespace AppLocadora
{
    partial class frmSplash
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSplash));
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.PGBsplash = new System.Windows.Forms.ProgressBar();
            this.TMTsplash = new System.Windows.Forms.Timer(this.components);
            this.LBLnumero = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(173, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(437, 204);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // PGBsplash
            // 
            this.PGBsplash.ForeColor = System.Drawing.SystemColors.MenuHighlight;
            this.PGBsplash.Location = new System.Drawing.Point(173, 287);
            this.PGBsplash.Name = "PGBsplash";
            this.PGBsplash.Size = new System.Drawing.Size(437, 20);
            this.PGBsplash.TabIndex = 1;
            this.PGBsplash.Click += new System.EventHandler(this.PGBsplash_Click);
            // 
            // TMTsplash
            // 
            this.TMTsplash.Enabled = true;
            this.TMTsplash.Interval = 15;
            this.TMTsplash.Tick += new System.EventHandler(this.TMTsplash_Tick);
            // 
            // LBLnumero
            // 
            this.LBLnumero.AutoSize = true;
            this.LBLnumero.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLnumero.Location = new System.Drawing.Point(392, 310);
            this.LBLnumero.Name = "LBLnumero";
            this.LBLnumero.Size = new System.Drawing.Size(15, 16);
            this.LBLnumero.TabIndex = 2;
            this.LBLnumero.Text = "0";
            // 
            // frmSplash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.LBLnumero);
            this.Controls.Add(this.PGBsplash);
            this.Controls.Add(this.pictureBox1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSplash";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PGBsplash";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ProgressBar PGBsplash;
        private System.Windows.Forms.Timer TMTsplash;
        private System.Windows.Forms.Label LBLnumero;
    }
}

