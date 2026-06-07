
namespace BeautyFashion
{
    partial class MenuEmpleados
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
            this.buttonRegistrarCliente = new System.Windows.Forms.Button();
            this.buttonRegistrarServicio = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // buttonRegistrarCliente
            // 
            this.buttonRegistrarCliente.Font = new System.Drawing.Font("Microsoft YaHei", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRegistrarCliente.Location = new System.Drawing.Point(76, 110);
            this.buttonRegistrarCliente.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonRegistrarCliente.Name = "buttonRegistrarCliente";
            this.buttonRegistrarCliente.Size = new System.Drawing.Size(267, 50);
            this.buttonRegistrarCliente.TabIndex = 0;
            this.buttonRegistrarCliente.Text = "Registrar cliente";
            this.buttonRegistrarCliente.UseVisualStyleBackColor = true;
            this.buttonRegistrarCliente.Click += new System.EventHandler(this.buttonRegistrarCliente_Click);
            // 
            // buttonRegistrarServicio
            // 
            this.buttonRegistrarServicio.Font = new System.Drawing.Font("Microsoft YaHei", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRegistrarServicio.Location = new System.Drawing.Point(76, 289);
            this.buttonRegistrarServicio.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonRegistrarServicio.Name = "buttonRegistrarServicio";
            this.buttonRegistrarServicio.Size = new System.Drawing.Size(267, 50);
            this.buttonRegistrarServicio.TabIndex = 1;
            this.buttonRegistrarServicio.Text = "Registrar servicio";
            this.buttonRegistrarServicio.UseVisualStyleBackColor = true;
            this.buttonRegistrarServicio.Click += new System.EventHandler(this.buttonRegistrarServicio_Click);
            // 
            // MenuEmpleados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(412, 492);
            this.Controls.Add(this.buttonRegistrarServicio);
            this.Controls.Add(this.buttonRegistrarCliente);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "MenuEmpleados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegistroCliente";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonRegistrarCliente;
        private System.Windows.Forms.Button buttonRegistrarServicio;
    }
}