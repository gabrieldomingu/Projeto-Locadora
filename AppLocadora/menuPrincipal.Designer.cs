namespace AppLocadora
{
    partial class menuPrincipal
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
            this.BTNcliente = new System.Windows.Forms.Button();
            this.BTNdiaria = new System.Windows.Forms.Button();
            this.BTNreserva = new System.Windows.Forms.Button();
            this.BTNveiculo = new System.Windows.Forms.Button();
            this.BTNfechar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BTNcliente
            // 
            this.BTNcliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNcliente.Location = new System.Drawing.Point(34, 43);
            this.BTNcliente.Name = "BTNcliente";
            this.BTNcliente.Size = new System.Drawing.Size(125, 40);
            this.BTNcliente.TabIndex = 0;
            this.BTNcliente.Text = "Cliente";
            this.BTNcliente.UseVisualStyleBackColor = true;
            this.BTNcliente.Click += new System.EventHandler(this.BTNcliente_Click);
            // 
            // BTNdiaria
            // 
            this.BTNdiaria.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNdiaria.Location = new System.Drawing.Point(34, 104);
            this.BTNdiaria.Name = "BTNdiaria";
            this.BTNdiaria.Size = new System.Drawing.Size(125, 40);
            this.BTNdiaria.TabIndex = 1;
            this.BTNdiaria.Text = "Diaria";
            this.BTNdiaria.UseVisualStyleBackColor = true;
            this.BTNdiaria.Click += new System.EventHandler(this.BTNdiario_Click);
            // 
            // BTNreserva
            // 
            this.BTNreserva.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNreserva.Location = new System.Drawing.Point(34, 177);
            this.BTNreserva.Name = "BTNreserva";
            this.BTNreserva.Size = new System.Drawing.Size(125, 40);
            this.BTNreserva.TabIndex = 2;
            this.BTNreserva.Text = "Reserva";
            this.BTNreserva.UseVisualStyleBackColor = true;
            this.BTNreserva.Click += new System.EventHandler(this.BTNreserva_Click);
            // 
            // BTNveiculo
            // 
            this.BTNveiculo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNveiculo.Location = new System.Drawing.Point(34, 249);
            this.BTNveiculo.Name = "BTNveiculo";
            this.BTNveiculo.Size = new System.Drawing.Size(125, 41);
            this.BTNveiculo.TabIndex = 3;
            this.BTNveiculo.Text = "Veiculo";
            this.BTNveiculo.UseVisualStyleBackColor = true;
            this.BTNveiculo.Click += new System.EventHandler(this.BTNveiculo_Click);
            // 
            // BTNfechar
            // 
            this.BTNfechar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNfechar.Location = new System.Drawing.Point(34, 316);
            this.BTNfechar.Name = "BTNfechar";
            this.BTNfechar.Size = new System.Drawing.Size(125, 42);
            this.BTNfechar.TabIndex = 4;
            this.BTNfechar.Text = "Fechar";
            this.BTNfechar.UseVisualStyleBackColor = true;
            this.BTNfechar.Click += new System.EventHandler(this.BTNfechar_Click);
            // 
            // menuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTNfechar);
            this.Controls.Add(this.BTNveiculo);
            this.Controls.Add(this.BTNreserva);
            this.Controls.Add(this.BTNdiaria);
            this.Controls.Add(this.BTNcliente);
            this.Name = "menuPrincipal";
            this.Text = "menuPrincipal";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BTNcliente;
        private System.Windows.Forms.Button BTNdiaria;
        private System.Windows.Forms.Button BTNreserva;
        private System.Windows.Forms.Button BTNveiculo;
        private System.Windows.Forms.Button BTNfechar;
    }
}