namespace BeautyFashion
{
    partial class frmInicioApp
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
            this.BTInicio = new System.Windows.Forms.Button();
            this.BTRegistro = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // BTInicio
            // 
            this.BTInicio.Location = new System.Drawing.Point(133, 94);
            this.BTInicio.Name = "BTInicio";
            this.BTInicio.Size = new System.Drawing.Size(204, 103);
            this.BTInicio.TabIndex = 0;
            this.BTInicio.Text = "Iniciar Sesion";
            this.BTInicio.UseVisualStyleBackColor = true;
            this.BTInicio.Click += new System.EventHandler(this.button1_Click);
            // 
            // BTRegistro
            // 
            this.BTRegistro.Location = new System.Drawing.Point(121, 234);
            this.BTRegistro.Name = "BTRegistro";
            this.BTRegistro.Size = new System.Drawing.Size(216, 100);
            this.BTRegistro.TabIndex = 1;
            this.BTRegistro.Text = "Registrar Usuario";
            this.BTRegistro.UseVisualStyleBackColor = true;
            this.BTRegistro.Click += new System.EventHandler(this.button2_Click);
            // 
            // frmInicioApp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 35F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.ClientSize = new System.Drawing.Size(450, 457);
            this.Controls.Add(this.BTRegistro);
            this.Controls.Add(this.BTInicio);
            this.Font = new System.Drawing.Font("Microsoft YaHei", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "frmInicioApp";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bienvenido/a";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button BTInicio;
        private System.Windows.Forms.Button BTRegistro;
    }
}

