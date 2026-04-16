namespace AppLocadora
{
    partial class FRMveiculo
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnlimpar = new System.Windows.Forms.Button();
            this.btnremover = new System.Windows.Forms.Button();
            this.btnadicionar = new System.Windows.Forms.Button();
            this.listBoxVeiculo = new System.Windows.Forms.ListBox();
            this.TXTnome = new System.Windows.Forms.TextBox();
            this.LBLnome = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btnvoltar = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Honeydew;
            this.panel1.Controls.Add(this.btnvoltar);
            this.panel1.Controls.Add(this.btnlimpar);
            this.panel1.Controls.Add(this.btnremover);
            this.panel1.Controls.Add(this.btnadicionar);
            this.panel1.Controls.Add(this.listBoxVeiculo);
            this.panel1.Controls.Add(this.TXTnome);
            this.panel1.Controls.Add(this.LBLnome);
            this.panel1.ForeColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel1.Location = new System.Drawing.Point(30, 28);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(727, 333);
            this.panel1.TabIndex = 0;
            // 
            // btnlimpar
            // 
            this.btnlimpar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnlimpar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnlimpar.Location = new System.Drawing.Point(348, 275);
            this.btnlimpar.Name = "btnlimpar";
            this.btnlimpar.Size = new System.Drawing.Size(108, 28);
            this.btnlimpar.TabIndex = 5;
            this.btnlimpar.Text = "Limpar";
            this.btnlimpar.UseVisualStyleBackColor = false;
            this.btnlimpar.Click += new System.EventHandler(this.btnlimpar_Click);
            // 
            // btnremover
            // 
            this.btnremover.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnremover.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnremover.Location = new System.Drawing.Point(227, 275);
            this.btnremover.Name = "btnremover";
            this.btnremover.Size = new System.Drawing.Size(108, 28);
            this.btnremover.TabIndex = 4;
            this.btnremover.Text = "Remover";
            this.btnremover.UseVisualStyleBackColor = false;
            this.btnremover.Click += new System.EventHandler(this.btnremover_Click);
            // 
            // btnadicionar
            // 
            this.btnadicionar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnadicionar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnadicionar.Location = new System.Drawing.Point(108, 275);
            this.btnadicionar.Name = "btnadicionar";
            this.btnadicionar.Size = new System.Drawing.Size(108, 28);
            this.btnadicionar.TabIndex = 3;
            this.btnadicionar.Text = "Adicionar";
            this.btnadicionar.UseVisualStyleBackColor = false;
            this.btnadicionar.Click += new System.EventHandler(this.btnadicionar_Click);
            // 
            // listBoxVeiculo
            // 
            this.listBoxVeiculo.FormattingEnabled = true;
            this.listBoxVeiculo.Location = new System.Drawing.Point(318, 30);
            this.listBoxVeiculo.Name = "listBoxVeiculo";
            this.listBoxVeiculo.Size = new System.Drawing.Size(379, 212);
            this.listBoxVeiculo.TabIndex = 2;
            // 
            // TXTnome
            // 
            this.TXTnome.Location = new System.Drawing.Point(74, 30);
            this.TXTnome.Name = "TXTnome";
            this.TXTnome.Size = new System.Drawing.Size(124, 20);
            this.TXTnome.TabIndex = 1;
            // 
            // LBLnome
            // 
            this.LBLnome.AutoSize = true;
            this.LBLnome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLnome.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.LBLnome.Location = new System.Drawing.Point(20, 30);
            this.LBLnome.Name = "LBLnome";
            this.LBLnome.Size = new System.Drawing.Size(48, 16);
            this.LBLnome.TabIndex = 0;
            this.LBLnome.Text = "Nome";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(283, 212);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(8, 8);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // btnvoltar
            // 
            this.btnvoltar.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnvoltar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnvoltar.Location = new System.Drawing.Point(467, 275);
            this.btnvoltar.Name = "btnvoltar";
            this.btnvoltar.Size = new System.Drawing.Size(108, 28);
            this.btnvoltar.TabIndex = 6;
            this.btnvoltar.Text = "Voltar";
            this.btnvoltar.UseVisualStyleBackColor = false;
            this.btnvoltar.Click += new System.EventHandler(this.btnvoltar_Click);
            // 
            // FRMveiculo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Name = "FRMveiculo";
            this.Text = "FRMveiculo";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox TXTnome;
        private System.Windows.Forms.Label LBLnome;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.ListBox listBoxVeiculo;
        private System.Windows.Forms.Button btnlimpar;
        private System.Windows.Forms.Button btnremover;
        private System.Windows.Forms.Button btnadicionar;
        private System.Windows.Forms.Button btnvoltar;
    }
}