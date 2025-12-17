namespace _2025_2026_DAW_1_ED_Salas
{
    partial class Form2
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
            this.cbSala = new System.Windows.Forms.ComboBox();
            this.btnVender = new System.Windows.Forms.Button();
            this.btnVaciar = new System.Windows.Forms.Button();
            this.lblButacasLibres = new System.Windows.Forms.Label();
            this.lblIngresosSala = new System.Windows.Forms.Label();
            this.lblPorcentajeOcupacion = new System.Windows.Forms.Label();
            this.lblIngresosTotales = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // cbSala
            // 
            this.cbSala.FormattingEnabled = true;
            this.cbSala.Location = new System.Drawing.Point(272, 44);
            this.cbSala.Name = "cbSala";
            this.cbSala.Size = new System.Drawing.Size(121, 21);
            this.cbSala.TabIndex = 0;
            this.cbSala.SelectedIndexChanged += new System.EventHandler(this.cbSala_SelectedIndexChanged);
            // 
            // btnVender
            // 
            this.btnVender.Location = new System.Drawing.Point(132, 130);
            this.btnVender.Name = "btnVender";
            this.btnVender.Size = new System.Drawing.Size(194, 23);
            this.btnVender.TabIndex = 1;
            this.btnVender.Text = "VENDER ENTRADA";
            this.btnVender.UseVisualStyleBackColor = true;
            this.btnVender.Click += new System.EventHandler(this.btnVender_Click);
            // 
            // btnVaciar
            // 
            this.btnVaciar.Location = new System.Drawing.Point(474, 130);
            this.btnVaciar.Name = "btnVaciar";
            this.btnVaciar.Size = new System.Drawing.Size(188, 23);
            this.btnVaciar.TabIndex = 2;
            this.btnVaciar.Text = "VACIAR SALA";
            this.btnVaciar.UseVisualStyleBackColor = true;
            this.btnVaciar.Click += new System.EventHandler(this.btnVaciar_Click);
            // 
            // lblButacasLibres
            // 
            this.lblButacasLibres.AutoSize = true;
            this.lblButacasLibres.Location = new System.Drawing.Point(188, 217);
            this.lblButacasLibres.Name = "lblButacasLibres";
            this.lblButacasLibres.Size = new System.Drawing.Size(73, 13);
            this.lblButacasLibres.TabIndex = 3;
            this.lblButacasLibres.Text = "Butacas libres";
            // 
            // lblIngresosSala
            // 
            this.lblIngresosSala.AutoSize = true;
            this.lblIngresosSala.Location = new System.Drawing.Point(471, 217);
            this.lblIngresosSala.Name = "lblIngresosSala";
            this.lblIngresosSala.Size = new System.Drawing.Size(69, 13);
            this.lblIngresosSala.TabIndex = 4;
            this.lblIngresosSala.Text = "Ingresos sala";
            // 
            // lblPorcentajeOcupacion
            // 
            this.lblPorcentajeOcupacion.AutoSize = true;
            this.lblPorcentajeOcupacion.Location = new System.Drawing.Point(188, 327);
            this.lblPorcentajeOcupacion.Name = "lblPorcentajeOcupacion";
            this.lblPorcentajeOcupacion.Size = new System.Drawing.Size(111, 13);
            this.lblPorcentajeOcupacion.TabIndex = 5;
            this.lblPorcentajeOcupacion.Text = "Porcentaje ocupación";
            // 
            // lblIngresosTotales
            // 
            this.lblIngresosTotales.AutoSize = true;
            this.lblIngresosTotales.Location = new System.Drawing.Point(483, 343);
            this.lblIngresosTotales.Name = "lblIngresosTotales";
            this.lblIngresosTotales.Size = new System.Drawing.Size(81, 13);
            this.lblIngresosTotales.TabIndex = 6;
            this.lblIngresosTotales.Text = "Ingresos totales";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblIngresosTotales);
            this.Controls.Add(this.lblPorcentajeOcupacion);
            this.Controls.Add(this.lblIngresosSala);
            this.Controls.Add(this.lblButacasLibres);
            this.Controls.Add(this.btnVaciar);
            this.Controls.Add(this.btnVender);
            this.Controls.Add(this.cbSala);
            this.Name = "Form2";
            this.Text = "Form2";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbSala;
        private System.Windows.Forms.Button btnVender;
        private System.Windows.Forms.Button btnVaciar;
        private System.Windows.Forms.Label lblButacasLibres;
        private System.Windows.Forms.Label lblIngresosSala;
        private System.Windows.Forms.Label lblPorcentajeOcupacion;
        private System.Windows.Forms.Label lblIngresosTotales;
    }
}