namespace BeautyFashion
{
    partial class RegistroUsuario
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
            this.lbusuario = new System.Windows.Forms.Label();
            this.lbContra = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtPass = new System.Windows.Forms.TextBox();
            this.BTRegistrar = new System.Windows.Forms.Button();
            this.BTLimpiar = new System.Windows.Forms.Button();
            this.btnAtras = new System.Windows.Forms.Button();
            this.lbId = new System.Windows.Forms.Label();
            this.txtIdEmpleado = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView_Empleados = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btn_Mostrar = new System.Windows.Forms.Button();
            this.btn_BuscarIDEmpleado = new System.Windows.Forms.Button();
            this.comboBoxTipos = new System.Windows.Forms.ComboBox();
            this.lbTipo = new System.Windows.Forms.Label();
            this.dataGridView_Usuario = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Empleados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Usuario)).BeginInit();
            this.SuspendLayout();
            // 
            // lbusuario
            // 
            this.lbusuario.AutoSize = true;
            this.lbusuario.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbusuario.Location = new System.Drawing.Point(201, 14);
            this.lbusuario.Name = "lbusuario";
            this.lbusuario.Size = new System.Drawing.Size(56, 19);
            this.lbusuario.TabIndex = 0;
            this.lbusuario.Text = "Usuario";
            // 
            // lbContra
            // 
            this.lbContra.AutoSize = true;
            this.lbContra.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbContra.Location = new System.Drawing.Point(361, 14);
            this.lbContra.Name = "lbContra";
            this.lbContra.Size = new System.Drawing.Size(79, 19);
            this.lbContra.TabIndex = 1;
            this.lbContra.Text = "Contraseña";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuario.Location = new System.Drawing.Point(174, 36);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(115, 21);
            this.txtUsuario.TabIndex = 2;
            // 
            // txtPass
            // 
            this.txtPass.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPass.Location = new System.Drawing.Point(343, 36);
            this.txtPass.Name = "txtPass";
            this.txtPass.Size = new System.Drawing.Size(107, 21);
            this.txtPass.TabIndex = 3;
            // 
            // BTRegistrar
            // 
            this.BTRegistrar.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTRegistrar.Location = new System.Drawing.Point(263, 80);
            this.BTRegistrar.Name = "BTRegistrar";
            this.BTRegistrar.Size = new System.Drawing.Size(144, 28);
            this.BTRegistrar.TabIndex = 4;
            this.BTRegistrar.Text = "Guardar Usuario";
            this.BTRegistrar.UseVisualStyleBackColor = true;
            this.BTRegistrar.Click += new System.EventHandler(this.BTRegistrar_Click);
            // 
            // BTLimpiar
            // 
            this.BTLimpiar.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTLimpiar.Location = new System.Drawing.Point(318, 490);
            this.BTLimpiar.Name = "BTLimpiar";
            this.BTLimpiar.Size = new System.Drawing.Size(79, 38);
            this.BTLimpiar.TabIndex = 6;
            this.BTLimpiar.Text = "Limpiar";
            this.BTLimpiar.UseVisualStyleBackColor = true;
            this.BTLimpiar.Click += new System.EventHandler(this.BTLimpiar_Click);
            // 
            // btnAtras
            // 
            this.btnAtras.Location = new System.Drawing.Point(20, 490);
            this.btnAtras.Margin = new System.Windows.Forms.Padding(2);
            this.btnAtras.Name = "btnAtras";
            this.btnAtras.Size = new System.Drawing.Size(69, 38);
            this.btnAtras.TabIndex = 7;
            this.btnAtras.Text = "Atrás";
            this.btnAtras.UseVisualStyleBackColor = true;
            this.btnAtras.Click += new System.EventHandler(this.btnAtras_Click);
            // 
            // lbId
            // 
            this.lbId.AutoSize = true;
            this.lbId.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbId.Location = new System.Drawing.Point(32, 14);
            this.lbId.Name = "lbId";
            this.lbId.Size = new System.Drawing.Size(87, 19);
            this.lbId.TabIndex = 8;
            this.lbId.Text = "ID Empleado";
            // 
            // txtIdEmpleado
            // 
            this.txtIdEmpleado.Font = new System.Drawing.Font("Microsoft Tai Le", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIdEmpleado.Location = new System.Drawing.Point(22, 36);
            this.txtIdEmpleado.Name = "txtIdEmpleado";
            this.txtIdEmpleado.Size = new System.Drawing.Size(97, 21);
            this.txtIdEmpleado.TabIndex = 9;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dataGridView_Empleados);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btn_Mostrar);
            this.panel1.Controls.Add(this.btn_BuscarIDEmpleado);
            this.panel1.Controls.Add(this.comboBoxTipos);
            this.panel1.Controls.Add(this.lbTipo);
            this.panel1.Controls.Add(this.dataGridView_Usuario);
            this.panel1.Controls.Add(this.lbId);
            this.panel1.Controls.Add(this.txtIdEmpleado);
            this.panel1.Controls.Add(this.lbusuario);
            this.panel1.Controls.Add(this.BTRegistrar);
            this.panel1.Controls.Add(this.txtUsuario);
            this.panel1.Controls.Add(this.txtPass);
            this.panel1.Controls.Add(this.lbContra);
            this.panel1.Location = new System.Drawing.Point(20, 11);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(686, 469);
            this.panel1.TabIndex = 10;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(70, 161);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(197, 22);
            this.label2.TabIndex = 16;
            this.label2.Text = "Listado de Empleados";
            // 
            // dataGridView_Empleados
            // 
            this.dataGridView_Empleados.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Empleados.Location = new System.Drawing.Point(0, 198);
            this.dataGridView_Empleados.Name = "dataGridView_Empleados";
            this.dataGridView_Empleados.Size = new System.Drawing.Size(323, 229);
            this.dataGridView_Empleados.TabIndex = 15;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Montserrat", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(413, 161);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 22);
            this.label1.TabIndex = 13;
            this.label1.Text = "Listado de Usuarios";
            // 
            // btn_Mostrar
            // 
            this.btn_Mostrar.Location = new System.Drawing.Point(417, 433);
            this.btn_Mostrar.Name = "btn_Mostrar";
            this.btn_Mostrar.Size = new System.Drawing.Size(173, 30);
            this.btn_Mostrar.TabIndex = 14;
            this.btn_Mostrar.Text = "Mostrar todos los Usuarios";
            this.btn_Mostrar.UseVisualStyleBackColor = true;
            this.btn_Mostrar.Click += new System.EventHandler(this.btn_Mostrar_Click);
            // 
            // btn_BuscarIDEmpleado
            // 
            this.btn_BuscarIDEmpleado.Location = new System.Drawing.Point(112, 432);
            this.btn_BuscarIDEmpleado.Margin = new System.Windows.Forms.Padding(2);
            this.btn_BuscarIDEmpleado.Name = "btn_BuscarIDEmpleado";
            this.btn_BuscarIDEmpleado.Size = new System.Drawing.Size(108, 28);
            this.btn_BuscarIDEmpleado.TabIndex = 13;
            this.btn_BuscarIDEmpleado.Text = "Buscar Empleado";
            this.btn_BuscarIDEmpleado.UseVisualStyleBackColor = true;
            this.btn_BuscarIDEmpleado.Click += new System.EventHandler(this.btn_BuscarIDEmpleado_Click);
            // 
            // comboBoxTipos
            // 
            this.comboBoxTipos.FormattingEnabled = true;
            this.comboBoxTipos.Items.AddRange(new object[] {
            "Empleado",
            "Admin"});
            this.comboBoxTipos.Location = new System.Drawing.Point(509, 35);
            this.comboBoxTipos.Margin = new System.Windows.Forms.Padding(2);
            this.comboBoxTipos.Name = "comboBoxTipos";
            this.comboBoxTipos.Size = new System.Drawing.Size(102, 21);
            this.comboBoxTipos.TabIndex = 11;
            this.comboBoxTipos.Text = "Seleccionar...";
            // 
            // lbTipo
            // 
            this.lbTipo.AutoSize = true;
            this.lbTipo.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTipo.Location = new System.Drawing.Point(508, 14);
            this.lbTipo.Name = "lbTipo";
            this.lbTipo.Size = new System.Drawing.Size(103, 19);
            this.lbTipo.TabIndex = 10;
            this.lbTipo.Text = "Tipo de usuario";
            // 
            // dataGridView_Usuario
            // 
            this.dataGridView_Usuario.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Usuario.Location = new System.Drawing.Point(329, 198);
            this.dataGridView_Usuario.Name = "dataGridView_Usuario";
            this.dataGridView_Usuario.Size = new System.Drawing.Size(345, 229);
            this.dataGridView_Usuario.TabIndex = 12;
            // 
            // RegistroUsuario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(732, 533);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnAtras);
            this.Controls.Add(this.BTLimpiar);
            this.Name = "RegistroUsuario";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RegistroUsuario";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Empleados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Usuario)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbusuario;
        private System.Windows.Forms.Label lbContra;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.TextBox txtPass;
        private System.Windows.Forms.Button BTRegistrar;
        private System.Windows.Forms.Button BTLimpiar;
        private System.Windows.Forms.Button btnAtras;
        private System.Windows.Forms.Label lbId;
        private System.Windows.Forms.TextBox txtIdEmpleado;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox comboBoxTipos;
        private System.Windows.Forms.Label lbTipo;
        private System.Windows.Forms.Button btn_BuscarIDEmpleado;
        private System.Windows.Forms.DataGridView dataGridView_Usuario;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_Mostrar;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView_Empleados;
    }
}