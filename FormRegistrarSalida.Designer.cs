namespace Parqueo_Feliz
{
    partial class FormRegistrarSalida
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
            this.btnRegresar = new System.Windows.Forms.Button();
            this.txtPlacaSalida = new System.Windows.Forms.TextBox();
            this.lblPlacaSalida = new System.Windows.Forms.Label();
            this.lblHoraEntrada = new System.Windows.Forms.Label();
            this.lblHoraSalida = new System.Windows.Forms.Label();
            this.btnConfirmarSalida = new System.Windows.Forms.Button();
            this.lblHoraDeEntrada = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnRegresar
            // 
            this.btnRegresar.BackColor = System.Drawing.SystemColors.Info;
            this.btnRegresar.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRegresar.Location = new System.Drawing.Point(574, 352);
            this.btnRegresar.Name = "btnRegresar";
            this.btnRegresar.Size = new System.Drawing.Size(123, 35);
            this.btnRegresar.TabIndex = 0;
            this.btnRegresar.Text = "Regresar";
            this.btnRegresar.UseVisualStyleBackColor = false;
            this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
            // 
            // txtPlacaSalida
            // 
            this.txtPlacaSalida.Location = new System.Drawing.Point(376, 51);
            this.txtPlacaSalida.Name = "txtPlacaSalida";
            this.txtPlacaSalida.Size = new System.Drawing.Size(127, 26);
            this.txtPlacaSalida.TabIndex = 1;
            this.txtPlacaSalida.TextChanged += new System.EventHandler(this.txtPlacaSalida_TextChanged);
            // 
            // lblPlacaSalida
            // 
            this.lblPlacaSalida.AutoSize = true;
            this.lblPlacaSalida.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPlacaSalida.Location = new System.Drawing.Point(106, 54);
            this.lblPlacaSalida.Name = "lblPlacaSalida";
            this.lblPlacaSalida.Size = new System.Drawing.Size(195, 23);
            this.lblPlacaSalida.TabIndex = 2;
            this.lblPlacaSalida.Text = "🔍 Placa del vehículo:";
            this.lblPlacaSalida.Click += new System.EventHandler(this.lblPlacaSalida_Click);
            // 
            // lblHoraEntrada
            // 
            this.lblHoraEntrada.AutoSize = true;
            this.lblHoraEntrada.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoraEntrada.Location = new System.Drawing.Point(194, 145);
            this.lblHoraEntrada.Name = "lblHoraEntrada";
            this.lblHoraEntrada.Size = new System.Drawing.Size(0, 23);
            this.lblHoraEntrada.TabIndex = 3;
            // 
            // lblHoraSalida
            // 
            this.lblHoraSalida.AutoSize = true;
            this.lblHoraSalida.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoraSalida.Location = new System.Drawing.Point(372, 145);
            this.lblHoraSalida.Name = "lblHoraSalida";
            this.lblHoraSalida.Size = new System.Drawing.Size(61, 23);
            this.lblHoraSalida.TabIndex = 4;
            this.lblHoraSalida.Text = "Salida";
            this.lblHoraSalida.Click += new System.EventHandler(this.lblHoraSalida_Click);
            // 
            // btnConfirmarSalida
            // 
            this.btnConfirmarSalida.BackColor = System.Drawing.SystemColors.Info;
            this.btnConfirmarSalida.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmarSalida.ForeColor = System.Drawing.SystemColors.InfoText;
            this.btnConfirmarSalida.Location = new System.Drawing.Point(270, 236);
            this.btnConfirmarSalida.Name = "btnConfirmarSalida";
            this.btnConfirmarSalida.Size = new System.Drawing.Size(127, 34);
            this.btnConfirmarSalida.TabIndex = 5;
            this.btnConfirmarSalida.Text = "Confirmar";
            this.btnConfirmarSalida.UseVisualStyleBackColor = false;
            this.btnConfirmarSalida.Click += new System.EventHandler(this.btnConfirmarSalida_Click);
            // 
            // lblHoraDeEntrada
            // 
            this.lblHoraDeEntrada.AutoSize = true;
            this.lblHoraDeEntrada.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHoraDeEntrada.Location = new System.Drawing.Point(200, 148);
            this.lblHoraDeEntrada.Name = "lblHoraDeEntrada";
            this.lblHoraDeEntrada.Size = new System.Drawing.Size(78, 23);
            this.lblHoraDeEntrada.TabIndex = 6;
            this.lblHoraDeEntrada.Text = "Entrada";
            this.lblHoraDeEntrada.Click += new System.EventHandler(this.lblHoraDeEntrada_Click);
            // 
            // FormRegistrarSalida
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblHoraDeEntrada);
            this.Controls.Add(this.btnConfirmarSalida);
            this.Controls.Add(this.lblHoraSalida);
            this.Controls.Add(this.lblHoraEntrada);
            this.Controls.Add(this.lblPlacaSalida);
            this.Controls.Add(this.txtPlacaSalida);
            this.Controls.Add(this.btnRegresar);
            this.Name = "FormRegistrarSalida";
            this.Text = "FormRegistrarSalida";
            this.Load += new System.EventHandler(this.FormRegistrarSalida_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRegresar;
        private System.Windows.Forms.TextBox txtPlacaSalida;
        private System.Windows.Forms.Label lblPlacaSalida;
        private System.Windows.Forms.Label lblHoraEntrada;
        private System.Windows.Forms.Label lblHoraSalida;
        private System.Windows.Forms.Button btnConfirmarSalida;
        private System.Windows.Forms.Label lblHoraDeEntrada;
    }
}