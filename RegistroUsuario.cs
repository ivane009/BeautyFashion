using System;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;

namespace BeautyFashion
{
    public partial class RegistroUsuario : Form
    {

        // Se crear la conexion a la base de datos
        SqlConnection conexion = new SqlConnection("Data Source=Mario_pc\\SQLEXPRESS;Initial Catalog=BeautyFashion1;Integrated Security=True");


        //variable de control try-catch
        bool esCorrecto;

        public RegistroUsuario()
        {
            InitializeComponent();
            // inicializando variable de control
            esCorrecto = false;
        }

       
        private void BTLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btn_Mostrar_Click(object sender, EventArgs e)
        {
            // Termina conexion a la BD por si algun boton no completo su funcion, asi no mostrar error en ejecucion
            conexion.Close();

            // Inicia la conexion a usar para este boton
            conexion.Open();

            try
            {
                // Se crea la sentencia SQL para mostrar todos los usuarios en DataGridView_Usuarios
                string MostrarUsers = "Select idEmpleado, Usuario, Tipo from Usuarios order by idEmpleado asc";
                SqlCommand com = new SqlCommand(MostrarUsers, conexion);

                // Se mandan los datos de la consulta a la tabla para porder verlos
                SqlDataAdapter Tabla = new SqlDataAdapter(com);
                DataSet llenar = new DataSet();
                Tabla.Fill(llenar);
                // Se autogeneran las columnas dependiendo de los campos que muestre la consulta
                dataGridView_Usuario.AutoGenerateColumns = true;
                // Llena la tabla y muestra los datos
                dataGridView_Usuario.DataSource = llenar.Tables[0]; 
            }
            catch (Exception)
            {
                MessageBox.Show("Dato no valido", "Error",MessageBoxButtons.OK,MessageBoxIcon.Error) ;
            }
            finally 
            {
                conexion.Close();
            }
        }

        // Metodo para el boton Buscar el ID de un Empleado
        private void btn_BuscarIDEmpleado_Click(object sender, EventArgs e)
        {
            // Termina la conexion hecha en otro boton para evitar errores de ejecucion
            conexion.Close();
            
            // Conecta a la Base de datos para el uso de este boton
            conexion.Open();

            if (string.IsNullOrEmpty(txtIdEmpleado.Text))
            {
                /*mostrar los registros de todos los empleados*/
                try
                {
                    // Se asegura que exista el idEmpleado sino muestra un MessageBox diciendo que el id no existe
                    string Vali = "Select * from Empleados";
                    SqlCommand cmd = new SqlCommand(Vali, conexion);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        // Se crea la sentencia SQL para buscar los datos del empleado
                        string BuscarID = "Select idEmpleado, Nombres, Apellidos from Empleados";
                        SqlCommand sentencia = new SqlCommand(BuscarID, conexion);

                        // Se mandan los datos de la consulta a la tabla para porder verlos
                        SqlDataAdapter Tabla = new SqlDataAdapter(sentencia);
                        DataSet llenar = new DataSet();
                        Tabla.Fill(llenar);
                        // Se autogeneran las columnas dependiendo de los campos que muestre la consulta
                        dataGridView_Empleados.AutoGenerateColumns = true;
                        // Llena la tabla y muestra los datos
                        dataGridView_Empleados.DataSource = llenar.Tables[0];
                    }
                    else
                    {
                        MessageBox.Show("No se encontraron datos de ningun empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception)
                {
                    MessageBox.Show("Dato no válido", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    conexion.Close();
                }
            }
            else
            {
                try
                {

                    // Se asegura que exista el idEmpleado sino muestra un MessageBox diciendo que el id no existe
                    string Validar = "Select * from Empleados where idEmpleado = " + txtIdEmpleado.Text;
                    SqlCommand comando = new SqlCommand(Validar, conexion);
                    object result = comando.ExecuteScalar();
                    if (result != null)
                    {
                        // Se crea la sentencia SQL para buscar los datos del empleado
                        string BuscarID = "Select idEmpleado, Nombres, Apellidos from Empleados where idEmpleado = " + txtIdEmpleado.Text;
                        SqlCommand sentencia = new SqlCommand(BuscarID, conexion);

                        // Se mandan los datos de la consulta a la tabla para porder verlos
                        SqlDataAdapter Tabla = new SqlDataAdapter(sentencia);
                        DataSet llenar = new DataSet();
                        Tabla.Fill(llenar);
                        // Se autogeneran las columnas dependiendo de los campos que muestre la consulta
                        dataGridView_Empleados.AutoGenerateColumns = true;
                        // Llena la tabla y muestra los datos
                        dataGridView_Empleados.DataSource = llenar.Tables[0];
                    }
                    else
                    {
                        MessageBox.Show("El ID " + txtIdEmpleado.Text + " no pertenece a ningun empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception)
                {
                    // MessageBox.Show("Dato no válido","ERROR",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
                finally
                {
                    conexion.Close();
                }
            }
        }

        // Metodo para el boton de registrar un usuario
        private void BTRegistrar_Click(object sender, EventArgs e)
        {
            // Termina la conexion hecha en otro boton para evitar errores de ejecucion
            conexion.Close();

            // Conecta a la Base de datos para el uso de este boton
            conexion.Open();
            try
            {
                //cambiar el valor de la variable de control
                esCorrecto = true;
            }
            catch (Exception ex)
            {
                //Mensaje de error
                MessageBox.Show("ERROR: " + ex.Message, "uno o más campos está vacío",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
            //evaluar el valor de la variable de control
            if (esCorrecto == true)
            {
                // Se asegura que ningun campo quede vacio
                if (string.IsNullOrEmpty(txtIdEmpleado.Text) || string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtPass.Text))
                {
                    MessageBox.Show("Uno o más campos está vacío", "ERROR",MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    try
                    {
                        // Se asegura que exista el idEmpleado sino muestra un MessageBox diciendo que el id no existe
                        string Validar = "Select * from Empleados where idEmpleado = " + txtIdEmpleado.Text;
                        SqlCommand comando = new SqlCommand(Validar, conexion);
                        object result = comando.ExecuteScalar();
                        if (result != null)
                        {

                            // Se asegura que no exista un usuario con el idEmpleado sino muestra un MessageBox diciendo que el Empleado ya existe
                            string ValidarID = "Select * from Usuarios where idEmpleado = " + txtIdEmpleado.Text;
                            SqlCommand cmd = new SqlCommand(ValidarID, conexion);
                            object result2 = cmd.ExecuteScalar();
                            if (result2 != null)
                            {
                                MessageBox.Show("El Empleado con el ID " + txtIdEmpleado.Text + " ya tiene un usuario", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else 
                            {
                                // Se asegura que no existan dos usuarios llamados iguales sino muestra un MessageBox diciendo que el Usuario ya existe
                                string ValidarUser = "Select * from Usuarios where Usuario = '" + txtUsuario.Text+"'";
                                SqlCommand command = new SqlCommand(ValidarUser, conexion);
                                object result3 = command.ExecuteScalar();
                                if (result3 != null)
                                {
                                    MessageBox.Show("El usuario '" + txtUsuario.Text + "' ya existe", "Error",MessageBoxButtons.OK,MessageBoxIcon.Error); ;
                                }
                                else
                                {
                                    // Se crea la sentencia SQL para insertar los datos del usuario
                                    string InsertarUsuario = "Insert into Usuarios(idEmpleado, Usuario, Pass, Tipo) values (" + txtIdEmpleado.Text + ",'" + txtUsuario.Text + "',ENCRYPTBYPASSPHRASE('PAS23','" + txtPass.Text + "'),'" + comboBoxTipos.Text + "')";
                                    SqlCommand Insertar = new SqlCommand(InsertarUsuario, conexion);

                                    // Se ejecuta la sentencia SQL y se Inserta el usuario
                                    Insertar.ExecuteNonQuery();
                                    MessageBox.Show("El nuevo usuario ha sido creado exitosamente","Registro Exitoso");
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("El ID " + txtIdEmpleado.Text + " no pertenece a ningun empleado", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Dato no válido", "...", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        conexion.Close();
                    }
                }
            }
        }


        private void btnAtras_Click(object sender, EventArgs e)
        {
            // Termina la conexion hecha en otro boton para evitar errores de ejecucion
            conexion.Close();
            this.Hide();
            frmInicioApp mostrar = new frmInicioApp();
            mostrar.Show();
        }

        
        public void Limpiar()
        {
            conexion.Close();
            txtIdEmpleado.Clear();
            txtUsuario.Clear();
            txtPass.Clear();
            // Muestra el texto original del comboBox
            comboBoxTipos.Text = "Seleccionar...";
            // Limpia la tabla donde se muestra la consulta del ID
            dataGridView_Empleados.DataSource = null;
        }
    }
}
