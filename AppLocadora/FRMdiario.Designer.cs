namespace AppLocadora
{
    partial class FRMdiario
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
            this.button1 = new System.Windows.Forms.Button();
            this.TXTdata = new System.Windows.Forms.TextBox();
            this.TXTcodigo = new System.Windows.Forms.TextBox();
            this.LBLdata = new System.Windows.Forms.Label();
            this.LBLcodigo = new System.Windows.Forms.Label();
            this.BTNnovo = new System.Windows.Forms.Button();
            this.BTNlimpar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(273, 294);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(163, 36);
            this.button1.TabIndex = 0;
            this.button1.Text = "Voltar";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TXTdata
            // 
            this.TXTdata.Location = new System.Drawing.Point(107, 85);
            this.TXTdata.Name = "TXTdata";
            this.TXTdata.Size = new System.Drawing.Size(192, 20);
            this.TXTdata.TabIndex = 8;
            // 
            // TXTcodigo
            // 
            this.TXTcodigo.Location = new System.Drawing.Point(107, 32);
            this.TXTcodigo.Name = "TXTcodigo";
            this.TXTcodigo.Size = new System.Drawing.Size(192, 20);
            this.TXTcodigo.TabIndex = 7;
            // 
            // LBLdata
            // 
            this.LBLdata.AutoSize = true;
            this.LBLdata.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLdata.Location = new System.Drawing.Point(25, 85);
            this.LBLdata.Name = "LBLdata";
            this.LBLdata.Size = new System.Drawing.Size(37, 15);
            this.LBLdata.TabIndex = 6;
            this.LBLdata.Text = "Data";
            // 
            // LBLcodigo
            // 
            this.LBLcodigo.AutoSize = true;
            this.LBLcodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLcodigo.Location = new System.Drawing.Point(25, 32);
            this.LBLcodigo.Name = "LBLcodigo";
            this.LBLcodigo.Size = new System.Drawing.Size(52, 15);
            this.LBLcodigo.TabIndex = 5;
            this.LBLcodigo.Text = "Codigo";
            // 
            // BTNnovo
            // 
            this.BTNnovo.Location = new System.Drawing.Point(28, 294);
            this.BTNnovo.Name = "BTNnovo";
            this.BTNnovo.Size = new System.Drawing.Size(178, 36);
            this.BTNnovo.TabIndex = 9;
            this.BTNnovo.Text = "Novo";
            this.BTNnovo.UseVisualStyleBackColor = true;
            this.BTNnovo.Click += new System.EventHandler(this.BTNnovo_Click);
            // 
            // BTNlimpar
            // 
            this.BTNlimpar.Location = new System.Drawing.Point(502, 294);
            this.BTNlimpar.Name = "BTNlimpar";
            this.BTNlimpar.Size = new System.Drawing.Size(163, 36);
            this.BTNlimpar.TabIndex = 10;
            this.BTNlimpar.Text = "Limpar";
            this.BTNlimpar.UseVisualStyleBackColor = true;
            this.BTNlimpar.Click += new System.EventHandler(this.BTNlimpar_Click);
            // 
            // FRMdiario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTNlimpar);
            this.Controls.Add(this.BTNnovo);
            this.Controls.Add(this.TXTdata);
            this.Controls.Add(this.TXTcodigo);
            this.Controls.Add(this.LBLdata);
            this.Controls.Add(this.LBLcodigo);
            this.Controls.Add(this.button1);
            this.Name = "FRMdiario";
            this.Text = "FRMdiario";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox TXTdata;
        private System.Windows.Forms.TextBox TXTcodigo;
        private System.Windows.Forms.Label LBLdata;
        private System.Windows.Forms.Label LBLcodigo;
        private System.Windows.Forms.Button BTNnovo;
        private System.Windows.Forms.Button BTNlimpar;
    }
}