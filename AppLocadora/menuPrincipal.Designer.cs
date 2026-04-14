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
            this.BTNvoltar = new System.Windows.Forms.Button();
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
            // 
            // BTNvoltar
            // 
            this.BTNvoltar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNvoltar.Location = new System.Drawing.Point(34, 245);
            this.BTNvoltar.Name = "BTNvoltar";
            this.BTNvoltar.Size = new System.Drawing.Size(125, 40);
            this.BTNvoltar.TabIndex = 3;
            this.BTNvoltar.Text = "Voltar";
            this.BTNvoltar.UseVisualStyleBackColor = true;
            // 
            // menuPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Honeydew;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.BTNvoltar);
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
        private System.Windows.Forms.Button BTNvoltar;
    }
}