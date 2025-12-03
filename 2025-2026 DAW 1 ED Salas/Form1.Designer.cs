namespace _2025_2026_DAW_1_ED_Salas
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbOpciones = new System.Windows.Forms.GroupBox();
            this.lblSala = new System.Windows.Forms.Label();
            this.cbSala = new System.Windows.Forms.ComboBox();
            this.btnTerminado = new System.Windows.Forms.Button();
            this.lblPelicula = new System.Windows.Forms.Label();
            this.lblAforo = new System.Windows.Forms.Label();
            this.lblOcupadas = new System.Windows.Forms.Label();
            this.lblEntrada = new System.Windows.Forms.Label();
            this.txtPelicula = new System.Windows.Forms.TextBox();
            this.nudAforo = new System.Windows.Forms.NumericUpDown();
            this.nudOcupadas = new System.Windows.Forms.NumericUpDown();
            this.rb5 = new System.Windows.Forms.RadioButton();
            this.rb65 = new System.Windows.Forms.RadioButton();
            this.rb8 = new System.Windows.Forms.RadioButton();
            this.gbOpciones.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAforo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOcupadas)).BeginInit();
            this.SuspendLayout();
            // 
            // gbOpciones
            // 
            this.gbOpciones.Controls.Add(this.rb8);
            this.gbOpciones.Controls.Add(this.rb65);
            this.gbOpciones.Controls.Add(this.rb5);
            this.gbOpciones.Controls.Add(this.nudOcupadas);
            this.gbOpciones.Controls.Add(this.nudAforo);
            this.gbOpciones.Controls.Add(this.txtPelicula);
            this.gbOpciones.Controls.Add(this.lblEntrada);
            this.gbOpciones.Controls.Add(this.lblOcupadas);
            this.gbOpciones.Controls.Add(this.lblAforo);
            this.gbOpciones.Controls.Add(this.lblPelicula);
            this.gbOpciones.Location = new System.Drawing.Point(12, 39);
            this.gbOpciones.Name = "gbOpciones";
            this.gbOpciones.Size = new System.Drawing.Size(776, 353);
            this.gbOpciones.TabIndex = 0;
            this.gbOpciones.TabStop = false;
            this.gbOpciones.Text = "OPCIONES";
            // 
            // lblSala
            // 
            this.lblSala.AutoSize = true;
            this.lblSala.Location = new System.Drawing.Point(12, 15);
            this.lblSala.Name = "lblSala";
            this.lblSala.Size = new System.Drawing.Size(28, 13);
            this.lblSala.TabIndex = 1;
            this.lblSala.Text = "Sala";
            // 
            // cbSala
            // 
            this.cbSala.FormattingEnabled = true;
            this.cbSala.Location = new System.Drawing.Point(46, 12);
            this.cbSala.Name = "cbSala";
            this.cbSala.Size = new System.Drawing.Size(742, 21);
            this.cbSala.TabIndex = 2;
            // 
            // btnTerminado
            // 
            this.btnTerminado.Location = new System.Drawing.Point(12, 398);
            this.btnTerminado.Name = "btnTerminado";
            this.btnTerminado.Size = new System.Drawing.Size(776, 40);
            this.btnTerminado.TabIndex = 3;
            this.btnTerminado.Text = "TERMINADO";
            this.btnTerminado.UseVisualStyleBackColor = true;
            this.btnTerminado.Click += new System.EventHandler(this.btnTerminado_Click);
            // 
            // lblPelicula
            // 
            this.lblPelicula.AutoSize = true;
            this.lblPelicula.Location = new System.Drawing.Point(6, 22);
            this.lblPelicula.Name = "lblPelicula";
            this.lblPelicula.Size = new System.Drawing.Size(46, 13);
            this.lblPelicula.TabIndex = 0;
            this.lblPelicula.Text = "Película";
            // 
            // lblAforo
            // 
            this.lblAforo.AutoSize = true;
            this.lblAforo.Location = new System.Drawing.Point(6, 47);
            this.lblAforo.Name = "lblAforo";
            this.lblAforo.Size = new System.Drawing.Size(32, 13);
            this.lblAforo.TabIndex = 1;
            this.lblAforo.Text = "Aforo";
            // 
            // lblOcupadas
            // 
            this.lblOcupadas.AutoSize = true;
            this.lblOcupadas.Location = new System.Drawing.Point(6, 73);
            this.lblOcupadas.Name = "lblOcupadas";
            this.lblOcupadas.Size = new System.Drawing.Size(56, 13);
            this.lblOcupadas.TabIndex = 2;
            this.lblOcupadas.Text = "Ocupadas";
            // 
            // lblEntrada
            // 
            this.lblEntrada.AutoSize = true;
            this.lblEntrada.Location = new System.Drawing.Point(671, 47);
            this.lblEntrada.Name = "lblEntrada";
            this.lblEntrada.Size = new System.Drawing.Size(44, 13);
            this.lblEntrada.TabIndex = 3;
            this.lblEntrada.Text = "Entrada";
            // 
            // txtPelicula
            // 
            this.txtPelicula.Location = new System.Drawing.Point(68, 19);
            this.txtPelicula.Name = "txtPelicula";
            this.txtPelicula.Size = new System.Drawing.Size(702, 20);
            this.txtPelicula.TabIndex = 4;
            // 
            // nudAforo
            // 
            this.nudAforo.Location = new System.Drawing.Point(68, 45);
            this.nudAforo.Name = "nudAforo";
            this.nudAforo.Size = new System.Drawing.Size(120, 20);
            this.nudAforo.TabIndex = 5;
            // 
            // nudOcupadas
            // 
            this.nudOcupadas.Location = new System.Drawing.Point(68, 71);
            this.nudOcupadas.Name = "nudOcupadas";
            this.nudOcupadas.Size = new System.Drawing.Size(120, 20);
            this.nudOcupadas.TabIndex = 6;
            // 
            // rb5
            // 
            this.rb5.AutoSize = true;
            this.rb5.Location = new System.Drawing.Point(721, 45);
            this.rb5.Name = "rb5";
            this.rb5.Size = new System.Drawing.Size(40, 17);
            this.rb5.TabIndex = 7;
            this.rb5.TabStop = true;
            this.rb5.Text = "5 €";
            this.rb5.UseVisualStyleBackColor = true;
            // 
            // rb65
            // 
            this.rb65.AutoSize = true;
            this.rb65.Location = new System.Drawing.Point(721, 68);
            this.rb65.Name = "rb65";
            this.rb65.Size = new System.Drawing.Size(49, 17);
            this.rb65.TabIndex = 8;
            this.rb65.TabStop = true;
            this.rb65.Text = "6,5 €";
            this.rb65.UseVisualStyleBackColor = true;
            // 
            // rb8
            // 
            this.rb8.AutoSize = true;
            this.rb8.Location = new System.Drawing.Point(721, 91);
            this.rb8.Name = "rb8";
            this.rb8.Size = new System.Drawing.Size(40, 17);
            this.rb8.TabIndex = 9;
            this.rb8.TabStop = true;
            this.rb8.Text = "8 €";
            this.rb8.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnTerminado);
            this.Controls.Add(this.cbSala);
            this.Controls.Add(this.lblSala);
            this.Controls.Add(this.gbOpciones);
            this.Name = "Form1";
            this.Text = "Form1";
            this.gbOpciones.ResumeLayout(false);
            this.gbOpciones.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAforo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudOcupadas)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbOpciones;
        private System.Windows.Forms.Label lblSala;
        private System.Windows.Forms.ComboBox cbSala;
        private System.Windows.Forms.Button btnTerminado;
        private System.Windows.Forms.Label lblEntrada;
        private System.Windows.Forms.Label lblOcupadas;
        private System.Windows.Forms.Label lblAforo;
        private System.Windows.Forms.Label lblPelicula;
        private System.Windows.Forms.RadioButton rb8;
        private System.Windows.Forms.RadioButton rb65;
        private System.Windows.Forms.RadioButton rb5;
        private System.Windows.Forms.NumericUpDown nudOcupadas;
        private System.Windows.Forms.NumericUpDown nudAforo;
        private System.Windows.Forms.TextBox txtPelicula;
    }
}

