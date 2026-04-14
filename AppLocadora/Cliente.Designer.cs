namespace AppLocadora
{
    partial class Cliente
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
            this.LBLcodigo = new System.Windows.Forms.Label();
            this.LBLnome = new System.Windows.Forms.Label();
            this.LBLcpf = new System.Windows.Forms.Label();
            this.TXTcodigo = new System.Windows.Forms.TextBox();
            this.TXTnome = new System.Windows.Forms.TextBox();
            this.TXTcpf = new System.Windows.Forms.TextBox();
            this.BTNnovo = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.BTNlimpar = new System.Windows.Forms.Button();
            this.BTNvoltar = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // LBLcodigo
            // 
            this.LBLcodigo.AutoSize = true;
            this.LBLcodigo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLcodigo.Location = new System.Drawing.Point(73, 43);
            this.LBLcodigo.Name = "LBLcodigo";
            this.LBLcodigo.Size = new System.Drawing.Size(52, 15);
            this.LBLcodigo.TabIndex = 0;
            this.LBLcodigo.Text = "Codigo";
            // 
            // LBLnome
            // 
            this.LBLnome.AutoSize = true;
            this.LBLnome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLnome.Location = new System.Drawing.Point(73, 96);
            this.LBLnome.Name = "LBLnome";
            this.LBLnome.Size = new System.Drawing.Size(45, 15);
            this.LBLnome.TabIndex = 1;
            this.LBLnome.Text = "Nome";
            // 
            // LBLcpf
            // 
            this.LBLcpf.AutoSize = true;
            this.LBLcpf.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLcpf.Location = new System.Drawing.Point(73, 153);
            this.LBLcpf.Name = "LBLcpf";
            this.LBLcpf.Size = new System.Drawing.Size(33, 15);
            this.LBLcpf.TabIndex = 2;
            this.LBLcpf.Text = "CPF";
            // 
            // TXTcodigo
            // 
            this.TXTcodigo.Location = new System.Drawing.Point(155, 43);
            this.TXTcodigo.Name = "TXTcodigo";
            this.TXTcodigo.Size = new System.Drawing.Size(192, 20);
            this.TXTcodigo.TabIndex = 3;
            // 
            // TXTnome
            // 
            this.TXTnome.Location = new System.Drawing.Point(155, 96);
            this.TXTnome.Name = "TXTnome";
            this.TXTnome.Size = new System.Drawing.Size(192, 20);
            this.TXTnome.TabIndex = 4;
            // 
            // TXTcpf
            // 
            this.TXTcpf.Location = new System.Drawing.Point(155, 152);
            this.TXTcpf.Name = "TXTcpf";
            this.TXTcpf.Size = new System.Drawing.Size(192, 20);
            this.TXTcpf.TabIndex = 5;
            // 
            // BTNnovo
            // 
            this.BTNnovo.BackColor = System.Drawing.Color.LimeGreen;
            this.BTNnovo.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BTNnovo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNnovo.Location = new System.Drawing.Point(23, 246);
            this.BTNnovo.Name = "BTNnovo";
            this.BTNnovo.Size = new System.Drawing.Size(117, 34);
            this.BTNnovo.TabIndex = 6;
            this.BTNnovo.Text = "Novo";
            this.BTNnovo.UseVisualStyleBackColor = false;
            this.BTNnovo.Click += new System.EventHandler(this.BTNnovo_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Honeydew;
            this.panel1.Controls.Add(this.BTNlimpar);
            this.panel1.Controls.Add(this.BTNnovo);
            this.panel1.Controls.Add(this.BTNvoltar);
            this.panel1.Controls.Add(this.TXTcpf);
            this.panel1.Controls.Add(this.TXTnome);
            this.panel1.Controls.Add(this.TXTcodigo);
            this.panel1.Controls.Add(this.LBLcpf);
            this.panel1.Controls.Add(this.LBLnome);
            this.panel1.Controls.Add(this.LBLcodigo);
            this.panel1.Location = new System.Drawing.Point(214, 45);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(427, 331);
            this.panel1.TabIndex = 7;
            // 
            // BTNlimpar
            // 
            this.BTNlimpar.BackColor = System.Drawing.Color.Azure;
            this.BTNlimpar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BTNlimpar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNlimpar.Location = new System.Drawing.Point(155, 246);
            this.BTNlimpar.Name = "BTNlimpar";
            this.BTNlimpar.Size = new System.Drawing.Size(117, 34);
            this.BTNlimpar.TabIndex = 8;
            this.BTNlimpar.Text = "Limpar";
            this.BTNlimpar.UseVisualStyleBackColor = false;
            this.BTNlimpar.Click += new System.EventHandler(this.BTNlimpar_Click);
            // 
            // BTNvoltar
            // 
            this.BTNvoltar.BackColor = System.Drawing.SystemColors.ControlDark;
            this.BTNvoltar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.BTNvoltar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNvoltar.Location = new System.Drawing.Point(288, 246);
            this.BTNvoltar.Name = "BTNvoltar";
            this.BTNvoltar.Size = new System.Drawing.Size(117, 34);
            this.BTNvoltar.TabIndex = 9;
            this.BTNvoltar.Text = "Voltar";
            this.BTNvoltar.UseVisualStyleBackColor = false;
            this.BTNvoltar.Click += new System.EventHandler(this.BTNvoltar_Click);
            // 
            // Cliente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Cliente";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cliente";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label LBLcodigo;
        private System.Windows.Forms.Label LBLnome;
        private System.Windows.Forms.Label LBLcpf;
        private System.Windows.Forms.TextBox TXTcodigo;
        private System.Windows.Forms.TextBox TXTnome;
        private System.Windows.Forms.TextBox TXTcpf;
        private System.Windows.Forms.Button BTNnovo;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button BTNlimpar;
        private System.Windows.Forms.Button BTNvoltar;
    }
}