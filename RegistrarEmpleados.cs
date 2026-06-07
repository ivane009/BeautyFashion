using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BeautyFashion
{
    public partial class RegistrarEmpleado : Form
    {
        // Definimos una variable para manejar el registro actual
        public static string RegActual;

        // Tabla de datos que almacenará la estructura de la tabla "Autores"
        DataTable Tabla;

        // Adaptador para manejar datos de la tabla
        SqlDataAdapter dataAdaptador;

        public RegistrarEmpleado()
        {
            InitializeComponent();        
           
            mostrar();
        }
        private void labbleTelefonoEmergencia_Load(object sender, EventArgs e)
        {

        }



        private void buttonRegistrar_Click(object sender, EventArgs e)
        {
            // Limpiar el mensaje de error existente
            errorProvider1.Clear(); 

            // Definimos un constructor de instrucciones SQL
            SqlCommandBuilder ejecutaSql = new SqlCommandBuilder(dataAdaptador);

            string sql = @"insert into Empleados (Nombres, Apellidos, DUI, NumTelEmpleado, CorreoElec, NomCompletoConEm, NumTelConEmer, Parentesco, CorreoElecConEmergencia)values(@Nombre, @Apellido, @DUI, @NumTel, @Correo, @NomEmergencia, @NumEmergencia, @Parentesco, @CorreoEmergencia)";

            // Creamos un objeto de tipo "SqlCommand"
            SqlCommand comando = new SqlCommand(sql, Conexion.getCon());
            comando.Connection = Conexion.getCon(); // Realizamos la conexión a la BD

            //varibles que almacenan lo digitado por el usuario
            string nombre = textBoxNombres.Text;
            string apellido = textBoxApellidos.Text;
            string dui = textBoxDUI.Text;
            string numTel = textBoxNumeroTelefono.Text;
            string correo = textBoxCorreoElectronica.Text;
            string nomEmergencia = textBoxNombresEmergencia.Text;
            string numEmergencia = textBoxTelefonoEmergencia.Text;
            string parentesco = textBoxParentesco.Text;
            string correoEmergencia = textBox1.Text;

            // Verificar si algún campo está vacío
            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(apellido) || string.IsNullOrEmpty(dui) ||
                string.IsNullOrEmpty(numTel) || string.IsNullOrEmpty(correo) || string.IsNullOrEmpty(nomEmergencia) ||
                string.IsNullOrEmpty(numEmergencia) || string.IsNullOrEmpty(parentesco) || string.IsNullOrEmpty(correoEmergencia))
            {
                MessageBox.Show("Debe completar todos los campos antes de agregar el registro", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Verificar la longitud de cada campo antes de asignar los parámetros
            if (nombre.Length > 50)
            {
                MessageBox.Show("La longitud del campo Nombre excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxNombres, "La longitud del campo Nombre excede el límite permitido");
                return;
            }
            else
            {
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@Nombre", nombre);

            }

            if (apellido.Length > 50)
            {
                MessageBox.Show("La longitud del campo Apellido excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxApellidos, "La longitud del campo Apellido excede el límite permitido");
                return;
            }
            else
            {
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@Apellido", apellido);

            }

            if (dui.Length > 10)
            {
                MessageBox.Show("La longitud del campo DUI excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxDUI, "La longitud del campo DUI excede el límite permitido");  // Mostrar el mensaje de error utilizando el ErrorProvider
                return;
            }
            else
            {
                // Consultar si ya existe un registro con ese DUI
                string consultaDuiExistente = "SELECT COUNT(*) FROM Empleados WHERE DUI = @DUI";
                SqlCommand comandoConsultaDuiExistente = new SqlCommand(consultaDuiExistente, Conexion.getCon());

                comandoConsultaDuiExistente.Parameters.AddWithValue("@DUI", dui);

                int count = (int)comandoConsultaDuiExistente.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Ya existe un empleado registrado con ese DUI", "DUI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBoxDUI, "Ya existe un empleado registrado con ese DUI");  // Mostrar el mensaje de error utilizando el ErrorProvider
                    return;
                }
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@DUI", dui);

            }
            // Verificar la longitud de los campos
            if (numTel.Length > 9)
            {
                MessageBox.Show("La longitud del campo NumTel excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxNumeroTelefono, "La longitud del campo NumTel excede el límite permitido");
                return;
            }
            else
            {
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@NumTel", numTel);

            }

            if (correo.Length > 100)
            {
                MessageBox.Show("La longitud del campo Correo excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxCorreoElectronica, "La longitud del campo Correo excede el límite permitido");
                return;
            }
            else
            {
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@Correo", correo);

            }
            
            if (nomEmergencia.Length > 100)
            {
                MessageBox.Show("La longitud del campo NomEmergencia excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxNombresEmergencia, "La longitud del campo NomEmergencia excede el límite permitido");
                return;
            }
            else
            {
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@NomEmergencia", nomEmergencia);

            }

            if (numEmergencia.Length > 9)
            {
                MessageBox.Show("La longitud del campo NumEmergencia excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxTelefonoEmergencia, "La longitud del campo NumEmergencia excede el límite permitido");
                return;
            }
            else
            {
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@NumEmergencia", numEmergencia);

            }

            if (parentesco.Length > 20)
            {
                MessageBox.Show("La longitud del campo Parentesco excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxParentesco, "La longitud del campo Parentesco excede el límite permitido");
                return;
            }
            else
            {
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@Parentesco", parentesco);

            }

            if (correoEmergencia.Length > 50)
            {
                MessageBox.Show("La longitud del campo CorreoEmergencia excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBox1, "La longitud del campo CorreoEmergencia excede el límite permitido");
                return;
            }
            else
            {
                // Asignamos el contenido de los TextBox a los parámetros
                comando.Parameters.AddWithValue("@CorreoEmergencia", correoEmergencia);

            }

            comando.ExecuteNonQuery(); // Ejecutamos la instrucción

            // Limpiamos todos los Textbox
            textBoxNombres.Text = textBoxApellidos.Text = textBoxDUI.Text = textBoxNumeroTelefono.Text = textBoxCorreoElectronica.Text =
            textBoxNombresEmergencia.Text = textBoxTelefonoEmergencia.Text = textBoxParentesco.Text = textBox1.Text = "";

            MessageBox.Show("Registro Agregado Exitosamente!!", "Agregar nuevo registro", MessageBoxButtons.OK, MessageBoxIcon.Information);

            mostrar();//llamamos al metodo mostrar
        }
        
     
         void mostrar()
         {
            // Se crea el SqlDataAdapter y se especifica la consulta SQL
            SqlDataAdapter datos = new SqlDataAdapter("Select * from Empleados", Conexion.getCon());

            // Se crea un DataSet para almacenar los datos
            DataSet ds = new DataSet();

            // Llenar el DataSet con los resultados de la consulta
            datos.Fill(ds, "Empleados");

            // Establecer la tabla del DataSet como el origen de datos del DataGridView
            this.dgvEmpleados.DataSource = ds.Tables[0];

         }


        private void buttonModificar_Click(object sender, EventArgs e)
        {
            // Limpiar el mensaje de error existente
            errorProvider1.Clear();

            string sql = @"update Empleados set";

            // Creamos un objeto de tipo "SqlCommand"
            SqlCommand comando = new SqlCommand(sql, Conexion.getCon());

            comando.Connection = Conexion.getCon(); // Realizamos la conexión a la BD

            // Verificar y agregar los campos a actualizar con sus respectivos valores
            bool seActualizoAlMenosUnCampo = false;

            // Verificar si se ha ingresado el IdEmpleado
            if (string.IsNullOrWhiteSpace(txtIdempleado.Text))
            {
                MessageBox.Show("Debe ingresar un IdEmpleado antes de realizar la actualización", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(txtIdempleado, "El Id de servicio ingresado no existe.");  // Mostrar el mensaje de error utilizando el ErrorProvider

                return;
            }

            // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBoxNombres.Text)){
                
                if (textBoxNombres.Text.Length > 50)
                {
                    MessageBox.Show("La longitud del campo Nombre excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBoxNombres, "La longitud del campo Nombre excede el límite permitido"); // Mostrar el mensaje de error utilizando el ErrorProvider
                    return;
                }
                // Agregar el campo Nombres a la consulta de actualización
                sql += " Nombres = @Nombre,";

                comando.Parameters.AddWithValue("@Nombre", textBoxNombres.Text);

                // Indicar que se ha actualizado al menos un campo
                seActualizoAlMenosUnCampo = true;
            }
  
            // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBoxApellidos.Text))
            {
                if (textBoxApellidos.Text.Length > 50)
                {
                    MessageBox.Show("La longitud del campo Apellido excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBoxApellidos, "La longitud del campo Apellido excede el límite permitido"); // Mostrar el mensaje de error utilizando el ErrorProvider
                    return;
                }
                // Agregar el campo Apellido a la consulta de actualización
                sql += " Apellido = @Apellido,";

                comando.Parameters.AddWithValue("@Apellido", textBoxApellidos.Text);

                // Indicar que se ha actualizado al menos un campo
                seActualizoAlMenosUnCampo = true;
            }

           // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBoxDUI.Text))
            {
                string nuevoDUI = textBoxDUI.Text.Trim();

                // Consultar el DUI existente del empleado actual
                string consultaDuiExistente = "SELECT DUI FROM Empleados WHERE IdEmpleado = @IdEmpleado";

                SqlCommand comandoConsultaDuiExistente = new SqlCommand(consultaDuiExistente, Conexion.getCon());

                comandoConsultaDuiExistente.Parameters.AddWithValue("@IdEmpleado", Convert.ToInt32(txtIdempleado.Text));

                string duiExistente = comandoConsultaDuiExistente.ExecuteScalar()?.ToString();

                // Verificar si el nuevo DUI es diferente del DUI existente
                if (!string.Equals(nuevoDUI, duiExistente, StringComparison.OrdinalIgnoreCase))
                {
                    // Agregar el campo DUI a la consulta de actualización
                    sql += " DUI = @NuevoDUI,";

                    comando.Parameters.AddWithValue("@NuevoDUI", nuevoDUI);

                    // Indicar que se ha actualizado al menos un campo
                    seActualizoAlMenosUnCampo = true;
                }
            }
            if (textBoxDUI.Text.Length > 10)
            {
                MessageBox.Show("La longitud del campo DUI excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                errorProvider1.SetError(textBoxDUI, "La longitud del campo DUI excede el límite permitido"); // Mostrar el mensaje de error utilizando el ErrorProvider
                return;
            }

            // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBoxNumeroTelefono.Text))
            {
                if (textBoxNumeroTelefono.Text.Length > 9)
                {
                    MessageBox.Show("La longitud del campo NumTel excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBoxNumeroTelefono, "La longitud del campo NumTel excede el límite permitido"); // Establecer el mensaje de error utilizando el ErrorProvider
                    return;
                }
                // Agregar el campo NumTel a la consulta de actualización
                sql += " NumTel = @NumTel,";

                comando.Parameters.AddWithValue("@NumTel", textBoxNumeroTelefono.Text);

                // Indicar que se ha actualizado al menos un campo
                seActualizoAlMenosUnCampo = true;
            }
          
            // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBoxCorreoElectronica.Text))
            {
                if (textBoxCorreoElectronica.Text.Length > 100)
                {
                    MessageBox.Show("La longitud del campo Correo excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBoxCorreoElectronica, "La longitud del campo Correo excede el límite permitido"); // Establecer el mensaje de error utilizando el ErrorProvider
                    return;
                }

                // Agregar el campo Correo a la consulta de actualización
                sql += " Correo = @Correo,";

                comando.Parameters.AddWithValue("@Correo", textBoxCorreoElectronica.Text);

                // Indicar que se ha actualizado al menos un campo
                seActualizoAlMenosUnCampo = true;
            }
            

            // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBoxNombresEmergencia.Text))
            {
                if (textBoxNombresEmergencia.Text.Length > 100)
                {
                    MessageBox.Show("La longitud del campo NomEmergencia excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBoxNombresEmergencia, "La longitud del campo NomEmergencia excede el límite permitido"); // Establecer el mensaje de error utilizando el ErrorProvider
                    return;
                }
                // Agregar el campo NomEmergencia a la consulta de actualización
                sql += " NomEmergencia = @NomEmergencia,";

                comando.Parameters.AddWithValue("@NomEmergencia", textBoxNombresEmergencia.Text);

                // Indicar que se ha actualizado al menos un campo
                seActualizoAlMenosUnCampo = true;
            }
            

            // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBoxTelefonoEmergencia.Text))
            {
                if (textBoxTelefonoEmergencia.Text.Length > 9)
                {
                    MessageBox.Show("La longitud del campo NumEmergencia excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBoxTelefonoEmergencia, "La longitud del campo NumEmergencia excede el límite permitido"); // Establecer el mensaje de error utilizando el ErrorProvider
                    return;
                }
                // Agregar el campo NumEmergencia a la consulta de actualización
                sql += " NumEmergencia = @NumEmergencia,";

                comando.Parameters.AddWithValue("@NumEmergencia", textBoxTelefonoEmergencia.Text);

                // Indicar que se ha actualizado al menos un campo
                seActualizoAlMenosUnCampo = true;
            }

            // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBoxParentesco.Text))
            {
                if (textBoxParentesco.Text.Length > 20)
                {
                    MessageBox.Show("La longitud del campo Parentesco excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBoxParentesco, "La longitud del campo Parentesco excede el límite permitido"); // Establecer el mensaje de error utilizando el ErrorProvider
                    return;
                }
                // Agregar el campo Parentesco a la consulta de actualización
                sql += " Parentesco = @Parentesco,";

                comando.Parameters.AddWithValue("@Parentesco", textBoxParentesco.Text);

                // Indicar que se ha actualizado al menos un campo
                seActualizoAlMenosUnCampo = true;
            }        

            // Verificar y asignar los valores a los parámetros del comando, solo si los campos de texto no están vacíos
            if (!string.IsNullOrWhiteSpace(textBox1.Text))
            {
                if (textBox1.Text.Length > 50)
                {
                    MessageBox.Show("La longitud del campo CorreoEmergencia excede el límite permitido", "Error de longitud", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    errorProvider1.SetError(textBox1, "La longitud del campo CorreoEmergencia excede el límite permitido"); // Establecer el mensaje de error utilizando el ErrorProvider
                    return;
                }
                // Agregar el campo CorreoEmergencia a la consulta de actualización
                sql += " CorreoEmergencia = @CorreoEmergencia,";

                comando.Parameters.AddWithValue("@CorreoEmergencia", textBox1.Text);

                // Indicar que se ha actualizado al menos un campo
                seActualizoAlMenosUnCampo = true;
            }
    

            sql = sql.TrimEnd(',') + " WHERE IdEmpleado = @IdEmpleado";
            comando.Parameters.AddWithValue("@IdEmpleado", Convert.ToInt32(this.txtIdempleado.Text));

            // Asignar la consulta al comando SqlCommand
            comando.CommandText = sql;

            comando.ExecuteNonQuery(); // Ejecutamos la instrucción

            MessageBox.Show("Registro Actualizado Exitosamente!!", "Actualizar registro",
            MessageBoxButtons.OK, MessageBoxIcon.Information);

            mostrar();
            // Limpiamos todos los Textbox
            textBoxNombres.Text = textBoxApellidos.Text = textBoxDUI.Text = textBoxNumeroTelefono.Text = textBoxCorreoElectronica.Text =
            textBoxNombresEmergencia.Text = textBoxTelefonoEmergencia.Text = textBoxParentesco.Text = textBox1.Text = "";


        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            // Verificar si el campo de texto está vacío
            if (string.IsNullOrWhiteSpace(txtIdempleado.Text))
            {
                MessageBox.Show("Por favor, ingrese un valor para el campo 'ID Empleado'", "Campo vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                // Mostrar mensaje de confirmación para asegurarse de la eliminación
                DialogResult result = MessageBox.Show("¿Está seguro de eliminar el registro?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Llamamos al método "Ejecutar" con la instrucción SQL "Delete"
                    string sql = "DELETE FROM Empleados WHERE idEmpleado = @idEmpleado";

                    // Creamos un objeto de tipo "SqlCommand"
                    SqlCommand comando = new SqlCommand(sql, Conexion.getCon());
                    comando.Connection = Conexion.getCon(); // Realizamos la conexión a la BD

                    comando.Parameters.AddWithValue("@idEmpleado", txtIdempleado.Text);

                    comando.ExecuteNonQuery(); // Ejecutamos la instrucción

                    MessageBox.Show("Registro eliminado exitosamente", "Eliminar registro", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    mostrar();

                    // Limpiamos todos los Textbox
                    textBoxNombres.Text = textBoxApellidos.Text = textBoxDUI.Text = textBoxNumeroTelefono.Text = textBoxCorreoElectronica.Text =
                    textBoxNombresEmergencia.Text = textBoxTelefonoEmergencia.Text = textBoxParentesco.Text = textBox1.Text = "";

                }
            }
        }

        private void buttonBuscar_Click(object sender, EventArgs e)
        {
            // Obtener el valor del TextBox
            string idEmpleado = textBoxBuscarRegistro.Text;

            // Se crea el SqlDataAdapter y se especifica la consulta SQL con parámetros
            SqlDataAdapter datos = new SqlDataAdapter("SELECT * FROM Empleados WHERE idEmpleado = @idEmpleado", Conexion.getCon());
            datos.SelectCommand.Parameters.AddWithValue("@idEmpleado", idEmpleado);

            // Se crea un DataSet para almacenar los datos
            DataSet ds = new DataSet();

            // Llenar el DataSet con los resultados de la consulta
            datos.Fill(ds, "Empleados");

            // Verificar si no se encontraron registros
            if (ds.Tables["Empleados"].Rows.Count == 0)
            {
                MessageBox.Show("No se encontró el id del empleado que ha ingresado.\nPor favor, ingrese nuevamente la búsqueda.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Establecer la tabla del DataSet como el origen de datos del DataGridView
                dgvEmpleados.DataSource = ds.Tables["Empleados"];
            }

            // Limpiar el contenido del TextBox después de realizar la búsqueda
            textBoxBuscarRegistro.Text = string.Empty;
        }

        private void textBoxDUI_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si el carácter ingresado no es un dígito (número), la tecla de retroceso (Backspace) ni el guion (-)
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != '-')
            {
                // Mostrar un mensaje de alerta indicando que solo se permiten números, borrar y el guion
                MessageBox.Show("Solo se permiten números, borrar y el guion", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                // Indicar que el evento ha sido manejado, evitando que se procese el carácter ingresado
                e.Handled = true;
            }
        }

        private void txtIdempleado_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verifica si el carácter ingresado no es un dígito (número) y tampoco es la tecla de retroceso (Backspace)
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                // Mostrar un mensaje de alerta indicando que solo se permiten números
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                // Indicar que el evento ha sido manejado, evitando que se procese el carácter ingresado
                e.Handled = true;
            }
        }

        private void textBoxNumeroTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si el carácter ingresado no es un dígito (número), la tecla de retroceso (Backspace) ni el guion (-)
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != '-')
            {
                // Mostrar un mensaje de alerta indicando que solo se permiten números, borrar y el guion
                MessageBox.Show("Solo se permiten números, borrar y el guion", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                // Indicar que el evento ha sido manejado, evitando que se procese el carácter ingresado
                e.Handled = true;
            }
        }

        private void textBoxBuscarRegistro_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si el carácter ingresado no es un dígito (número), la tecla de retroceso (Backspace) ni el guion (-)
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                // Mostrar un mensaje de alerta indicando que solo se permiten números, borrar y el guion
                MessageBox.Show("Solo se permiten números", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                // Indicar que el evento ha sido manejado, evitando que se procese el carácter ingresado
                e.Handled = true;
            }
        }

        private void textBoxTelefonoEmergencia_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Verificar si el carácter ingresado no es un dígito (número), la tecla de retroceso (Backspace) ni el guion (-)
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8 && e.KeyChar != '-')
            {
                // Mostrar un mensaje de alerta indicando que solo se permiten números, borrar y el guion
                MessageBox.Show("Solo se permiten números, borrar y el guion", "Alerta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                // Indicar que el evento ha sido manejado, evitando que se procese el carácter ingresado
                e.Handled = true;
            }
        }
    }
}
    
