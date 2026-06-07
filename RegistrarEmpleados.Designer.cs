
namespace BeautyFashion
{
    partial class RegistrarEmpleado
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
            this.components = new System.ComponentModel.Container();
            this.buttonBuscar = new System.Windows.Forms.Button();
            this.textBoxBuscarRegistro = new System.Windows.Forms.TextBox();
            this.textBoxNombresEmergencia = new System.Windows.Forms.TextBox();
            this.textBoxDUI = new System.Windows.Forms.TextBox();
            this.textBoxParentesco = new System.Windows.Forms.TextBox();
            this.textBoxCorreoElectronica = new System.Windows.Forms.TextBox();
            this.textBoxApellidos = new System.Windows.Forms.TextBox();
            this.textBoxTelefonoEmergencia = new System.Windows.Forms.TextBox();
            this.textBoxNumeroTelefono = new System.Windows.Forms.TextBox();
            this.textBoxNombres = new System.Windows.Forms.TextBox();
            this.labelBuscarRegistro = new System.Windows.Forms.Label();
            this.labelParentesco = new System.Windows.Forms.Label();
            this.labelTelefonoEmergencia = new System.Windows.Forms.Label();
            this.labelNombresEmergencia = new System.Windows.Forms.Label();
            this.labelCorreoElectronico = new System.Windows.Forms.Label();
            this.labelNumeroTelefono = new System.Windows.Forms.Label();
            this.labelDUI = new System.Windows.Forms.Label();
            this.labelApellidos = new System.Windows.Forms.Label();
            this.labelNombres = new System.Windows.Forms.Label();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.buttonEliminar = new System.Windows.Forms.Button();
            this.buttonModificar = new System.Windows.Forms.Button();
            this.buttonRegistrar = new System.Windows.Forms.Button();
            this.buttonAtrás = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtIdempleado = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonBuscar
            // 
            this.buttonBuscar.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonBuscar.Location = new System.Drawing.Point(564, 371);
            this.buttonBuscar.Name = "buttonBuscar";
            this.buttonBuscar.Size = new System.Drawing.Size(81, 34);
            this.buttonBuscar.TabIndex = 42;
            this.buttonBuscar.Text = "Buscar";
            this.buttonBuscar.UseVisualStyleBackColor = true;
            this.buttonBuscar.Click += new System.EventHandler(this.buttonBuscar_Click);
            // 
            // textBoxBuscarRegistro
            // 
            this.textBoxBuscarRegistro.Location = new System.Drawing.Point(349, 378);
            this.textBoxBuscarRegistro.Multiline = true;
            this.textBoxBuscarRegistro.Name = "textBoxBuscarRegistro";
            this.textBoxBuscarRegistro.Size = new System.Drawing.Size(76, 27);
            this.textBoxBuscarRegistro.TabIndex = 41;
            this.textBoxBuscarRegistro.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxBuscarRegistro_KeyPress);
            // 
            // textBoxNombresEmergencia
            // 
            this.textBoxNombresEmergencia.Location = new System.Drawing.Point(573, 192);
            this.textBoxNombresEmergencia.Multiline = true;
            this.textBoxNombresEmergencia.Name = "textBoxNombresEmergencia";
            this.textBoxNombresEmergencia.Size = new System.Drawing.Size(187, 27);
            this.textBoxNombresEmergencia.TabIndex = 39;
            // 
            // textBoxDUI
            // 
            this.textBoxDUI.Location = new System.Drawing.Point(573, 76);
            this.textBoxDUI.Multiline = true;
            this.textBoxDUI.Name = "textBoxDUI";
            this.textBoxDUI.Size = new System.Drawing.Size(187, 27);
            this.textBoxDUI.TabIndex = 38;
            this.textBoxDUI.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxDUI_KeyPress);
            // 
            // textBoxParentesco
            // 
            this.textBoxParentesco.Location = new System.Drawing.Point(315, 285);
            this.textBoxParentesco.Multiline = true;
            this.textBoxParentesco.Name = "textBoxParentesco";
            this.textBoxParentesco.Size = new System.Drawing.Size(187, 27);
            this.textBoxParentesco.TabIndex = 37;
            // 
            // textBoxCorreoElectronica
            // 
            this.textBoxCorreoElectronica.Location = new System.Drawing.Point(315, 168);
            this.textBoxCorreoElectronica.Multiline = true;
            this.textBoxCorreoElectronica.Name = "textBoxCorreoElectronica";
            this.textBoxCorreoElectronica.Size = new System.Drawing.Size(187, 27);
            this.textBoxCorreoElectronica.TabIndex = 36;
            // 
            // textBoxApellidos
            // 
            this.textBoxApellidos.Location = new System.Drawing.Point(315, 76);
            this.textBoxApellidos.Multiline = true;
            this.textBoxApellidos.Name = "textBoxApellidos";
            this.textBoxApellidos.Size = new System.Drawing.Size(187, 27);
            this.textBoxApellidos.TabIndex = 35;
            // 
            // textBoxTelefonoEmergencia
            // 
            this.textBoxTelefonoEmergencia.Location = new System.Drawing.Point(48, 285);
            this.textBoxTelefonoEmergencia.Multiline = true;
            this.textBoxTelefonoEmergencia.Name = "textBoxTelefonoEmergencia";
            this.textBoxTelefonoEmergencia.Size = new System.Drawing.Size(187, 27);
            this.textBoxTelefonoEmergencia.TabIndex = 34;
            this.textBoxTelefonoEmergencia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxTelefonoEmergencia_KeyPress);
            // 
            // textBoxNumeroTelefono
            // 
            this.textBoxNumeroTelefono.Location = new System.Drawing.Point(48, 168);
            this.textBoxNumeroTelefono.Multiline = true;
            this.textBoxNumeroTelefono.Name = "textBoxNumeroTelefono";
            this.textBoxNumeroTelefono.Size = new System.Drawing.Size(187, 27);
            this.textBoxNumeroTelefono.TabIndex = 33;
            this.textBoxNumeroTelefono.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBoxNumeroTelefono_KeyPress);
            // 
            // textBoxNombres
            // 
            this.textBoxNombres.Location = new System.Drawing.Point(48, 76);
            this.textBoxNombres.Multiline = true;
            this.textBoxNombres.Name = "textBoxNombres";
            this.textBoxNombres.Size = new System.Drawing.Size(187, 27);
            this.textBoxNombres.TabIndex = 32;
            // 
            // labelBuscarRegistro
            // 
            this.labelBuscarRegistro.AutoSize = true;
            this.labelBuscarRegistro.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelBuscarRegistro.Location = new System.Drawing.Point(318, 339);
            this.labelBuscarRegistro.Name = "labelBuscarRegistro";
            this.labelBuscarRegistro.Size = new System.Drawing.Size(149, 25);
            this.labelBuscarRegistro.TabIndex = 31;
            this.labelBuscarRegistro.Text = "Buscar registro";
            // 
            // labelParentesco
            // 
            this.labelParentesco.AutoSize = true;
            this.labelParentesco.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelParentesco.Location = new System.Drawing.Point(357, 245);
            this.labelParentesco.Name = "labelParentesco";
            this.labelParentesco.Size = new System.Drawing.Size(114, 25);
            this.labelParentesco.TabIndex = 29;
            this.labelParentesco.Text = "Parentesco";
            // 
            // labelTelefonoEmergencia
            // 
            this.labelTelefonoEmergencia.AutoSize = true;
            this.labelTelefonoEmergencia.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTelefonoEmergencia.Location = new System.Drawing.Point(43, 220);
            this.labelTelefonoEmergencia.Name = "labelTelefonoEmergencia";
            this.labelTelefonoEmergencia.Size = new System.Drawing.Size(209, 50);
            this.labelTelefonoEmergencia.TabIndex = 28;
            this.labelTelefonoEmergencia.Text = "Teléfono contacto de\r\n         emergencia";
            // 
            // labelNombresEmergencia
            // 
            this.labelNombresEmergencia.AutoSize = true;
            this.labelNombresEmergencia.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNombresEmergencia.Location = new System.Drawing.Point(559, 128);
            this.labelNombresEmergencia.Name = "labelNombresEmergencia";
            this.labelNombresEmergencia.Size = new System.Drawing.Size(212, 50);
            this.labelNombresEmergencia.TabIndex = 27;
            this.labelNombresEmergencia.Text = "Nombres contacto de\r\n        emergencia";
            // 
            // labelCorreoElectronico
            // 
            this.labelCorreoElectronico.AutoSize = true;
            this.labelCorreoElectronico.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCorreoElectronico.Location = new System.Drawing.Point(310, 128);
            this.labelCorreoElectronico.Name = "labelCorreoElectronico";
            this.labelCorreoElectronico.Size = new System.Drawing.Size(182, 25);
            this.labelCorreoElectronico.TabIndex = 26;
            this.labelCorreoElectronico.Text = "Correo electrónico";
            // 
            // labelNumeroTelefono
            // 
            this.labelNumeroTelefono.AutoSize = true;
            this.labelNumeroTelefono.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNumeroTelefono.Location = new System.Drawing.Point(43, 128);
            this.labelNumeroTelefono.Name = "labelNumeroTelefono";
            this.labelNumeroTelefono.Size = new System.Drawing.Size(199, 25);
            this.labelNumeroTelefono.TabIndex = 25;
            this.labelNumeroTelefono.Text = "Numero de teléfono";
            // 
            // labelDUI
            // 
            this.labelDUI.AutoSize = true;
            this.labelDUI.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDUI.Location = new System.Drawing.Point(640, 36);
            this.labelDUI.Name = "labelDUI";
            this.labelDUI.Size = new System.Drawing.Size(46, 25);
            this.labelDUI.TabIndex = 24;
            this.labelDUI.Text = "DUI";
            // 
            // labelApellidos
            // 
            this.labelApellidos.AutoSize = true;
            this.labelApellidos.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelApellidos.Location = new System.Drawing.Point(357, 36);
            this.labelApellidos.Name = "labelApellidos";
            this.labelApellidos.Size = new System.Drawing.Size(96, 25);
            this.labelApellidos.TabIndex = 23;
            this.labelApellidos.Text = "Apellidos";
            // 
            // labelNombres
            // 
            this.labelNombres.AutoSize = true;
            this.labelNombres.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelNombres.Location = new System.Drawing.Point(90, 36);
            this.labelNombres.Name = "labelNombres";
            this.labelNombres.Size = new System.Drawing.Size(96, 25);
            this.labelNombres.TabIndex = 22;
            this.labelNombres.Text = "Nombres";
            // 
            // dgvEmpleados
            // 
            this.dgvEmpleados.AllowUserToAddRows = false;
            this.dgvEmpleados.AllowUserToDeleteRows = false;
            this.dgvEmpleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEmpleados.Location = new System.Drawing.Point(48, 426);
            this.dgvEmpleados.Name = "dgvEmpleados";
            this.dgvEmpleados.ReadOnly = true;
            this.dgvEmpleados.RowHeadersWidth = 51;
            this.dgvEmpleados.Size = new System.Drawing.Size(735, 150);
            this.dgvEmpleados.TabIndex = 43;
            // 
            // buttonEliminar
            // 
            this.buttonEliminar.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonEliminar.Location = new System.Drawing.Point(699, 616);
            this.buttonEliminar.Name = "buttonEliminar";
            this.buttonEliminar.Size = new System.Drawing.Size(108, 34);
            this.buttonEliminar.TabIndex = 47;
            this.buttonEliminar.Text = "Eliminar";
            this.buttonEliminar.UseVisualStyleBackColor = true;
            this.buttonEliminar.Click += new System.EventHandler(this.buttonEliminar_Click);
            // 
            // buttonModificar
            // 
            this.buttonModificar.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonModificar.Location = new System.Drawing.Point(553, 616);
            this.buttonModificar.Name = "buttonModificar";
            this.buttonModificar.Size = new System.Drawing.Size(108, 34);
            this.buttonModificar.TabIndex = 46;
            this.buttonModificar.Text = "Modificar";
            this.buttonModificar.UseVisualStyleBackColor = true;
            this.buttonModificar.Click += new System.EventHandler(this.buttonModificar_Click);
            // 
            // buttonRegistrar
            // 
            this.buttonRegistrar.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonRegistrar.Location = new System.Drawing.Point(416, 616);
            this.buttonRegistrar.Name = "buttonRegistrar";
            this.buttonRegistrar.Size = new System.Drawing.Size(102, 34);
            this.buttonRegistrar.TabIndex = 45;
            this.buttonRegistrar.Text = "Registrar";
            this.buttonRegistrar.UseVisualStyleBackColor = true;
            this.buttonRegistrar.Click += new System.EventHandler(this.buttonRegistrar_Click);
            // 
            // buttonAtrás
            // 
            this.buttonAtrás.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonAtrás.Location = new System.Drawing.Point(25, 616);
            this.buttonAtrás.Name = "buttonAtrás";
            this.buttonAtrás.Size = new System.Drawing.Size(81, 34);
            this.buttonAtrás.TabIndex = 44;
            this.buttonAtrás.Text = "Atrás";
            this.buttonAtrás.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(532, 245);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(325, 25);
            this.label1.TabIndex = 26;
            this.label1.Text = "Correo electrónico de emergencia";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(573, 285);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(187, 27);
            this.textBox1.TabIndex = 36;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtIdempleado);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(772, 313);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBox1.Size = new System.Drawing.Size(210, 111);
            this.groupBox1.TabIndex = 48;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Actualizar/Eliminar";
            // 
            // txtIdempleado
            // 
            this.txtIdempleado.Location = new System.Drawing.Point(70, 66);
            this.txtIdempleado.Multiline = true;
            this.txtIdempleado.Name = "txtIdempleado";
            this.txtIdempleado.Size = new System.Drawing.Size(53, 27);
            this.txtIdempleado.TabIndex = 34;
            this.txtIdempleado.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIdempleado_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(29, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(128, 25);
            this.label2.TabIndex = 33;
            this.label2.Text = "Id empleado";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // RegistrarEmpleado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1023, 684);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonEliminar);
            this.Controls.Add(this.buttonModificar);
            this.Controls.Add(this.buttonRegistrar);
            this.Controls.Add(this.buttonAtrás);
            this.Controls.Add(this.dgvEmpleados);
            this.Controls.Add(this.buttonBuscar);
            this.Controls.Add(this.textBoxBuscarRegistro);
            this.Controls.Add(this.textBoxNombresEmergencia);
            this.Controls.Add(this.textBoxDUI);
            this.Controls.Add(this.textBoxParentesco);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBoxCorreoElectronica);
            this.Controls.Add(this.textBoxApellidos);
            this.Controls.Add(this.textBoxTelefonoEmergencia);
            this.Controls.Add(this.textBoxNumeroTelefono);
            this.Controls.Add(this.textBoxNombres);
            this.Controls.Add(this.labelBuscarRegistro);
            this.Controls.Add(this.labelParentesco);
            this.Controls.Add(this.labelTelefonoEmergencia);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.labelNombresEmergencia);
            this.Controls.Add(this.labelCorreoElectronico);
            this.Controls.Add(this.labelNumeroTelefono);
            this.Controls.Add(this.labelDUI);
            this.Controls.Add(this.labelApellidos);
            this.Controls.Add(this.labelNombres);
            this.Name = "RegistrarEmpleado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegistrarEmpleados";
            this.Load += new System.EventHandler(this.labbleTelefonoEmergencia_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonBuscar;
        private System.Windows.Forms.TextBox textBoxBuscarRegistro;
        private System.Windows.Forms.TextBox textBoxNombresEmergencia;
        private System.Windows.Forms.TextBox textBoxDUI;
        private System.Windows.Forms.TextBox textBoxParentesco;
        private System.Windows.Forms.TextBox textBoxCorreoElectronica;
        private System.Windows.Forms.TextBox textBoxApellidos;
        private System.Windows.Forms.TextBox textBoxTelefonoEmergencia;
        private System.Windows.Forms.TextBox textBoxNumeroTelefono;
        private System.Windows.Forms.TextBox textBoxNombres;
        private System.Windows.Forms.Label labelBuscarRegistro;
        private System.Windows.Forms.Label labelParentesco;
        private System.Windows.Forms.Label labelTelefonoEmergencia;
        private System.Windows.Forms.Label labelNombresEmergencia;
        private System.Windows.Forms.Label labelCorreoElectronico;
        private System.Windows.Forms.Label labelNumeroTelefono;
        private System.Windows.Forms.Label labelDUI;
        private System.Windows.Forms.Label labelApellidos;
        private System.Windows.Forms.Label labelNombres;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.Button buttonEliminar;
        private System.Windows.Forms.Button buttonModificar;
        private System.Windows.Forms.Button buttonRegistrar;
        private System.Windows.Forms.Button buttonAtrás;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtIdempleado;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}