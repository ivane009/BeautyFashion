using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;
using System.Net;
using System.Windows.Forms;

namespace BeautyFashion
{
    internal class Conexion
    {
        //creamos variable de tipo SqlConnection para conectarnos a la base de datos
        SqlConnection SqlCon;


        //Creamos método para abrir la conexion a la base de datos
        public void Open()
        {
            //usamos try-catch para intentar conectarnos a la base de datos
            try
            {

                SqlCon = new SqlConnection("Data Source=DESKTOP-MQFJHHO;Initial Catalog=BeautyFashion1;Integrated Security=True");
                //abrimos la conexión
                SqlCon.Open();
                MessageBox.Show("Conexion abierta");
            }
            catch (Exception ex)
            {
                //imprimimos mensaje de error en caso ser necesario
                MessageBox.Show("Error", ex.Message);
                return;
            }
        }

        //Método para cerrar conexion a la base de datos
        public void CloseCon()
        {
            //instrucción para cerrar la conexion
            SqlCon.Close();
            MessageBox.Show("conexion cerrada");
        }

        public string Cadena()
        {
            return SqlCon.ConnectionString;
        }

        /*Método para que el super usuario pueda logearse en el sistema usando datos de la base de datos*/
        public void validar(string user, string contra)
        {
            try
            {
                Open();
                string consulta = "select Usuario,convert(varchar(50),DECRYPTBYPASSPHRASE('PAS23',Pass)),Tipo from Usuarios where Usuario = '" + user + "' and DECRYPTBYPASSPHRASE('PAS23',Pass) = '" + contra + "'";
                SqlCommand cmd = new SqlCommand(consulta, SqlCon);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                //Definiendo el tiempo máximo que se quiere esperar
                cmd.CommandTimeout = 5;
                //creacion de tabla que contendrá las filas encontradas en la consulta sql
                DataTable dt = new DataTable();
                //agregando filas a la tabla
                sda.Fill(dt);
                //si encuentra un resultado que coincida
                if(dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][2].ToString().Equals("Super"))
                    {
                        //Objeto para mostrar formulario para registrar usuarios
                        RegistroUsuario registrar = new RegistroUsuario();
                        //mostrar formulario para registrar usuarios
                        registrar.Show();
                    }
                    else
                    {
                        //en caso de que no se encuentren usuarios con el tipo de usuario predefinido
                        MessageBox.Show("No hay usuarios que coincidan con los datos proporcionados");
                        InicioSesionSuperUsuario mostrar = new InicioSesionSuperUsuario();
                        mostrar.Show();
                    }
                }
                else
                {
                    
                    MessageBox.Show("No hay usuarios que coincidan con los datos proporcionados");
                    InicioSesionSuperUsuario mostrar = new InicioSesionSuperUsuario();
                    mostrar.Show();
                }
                CloseCon();
            }
            catch (SqlException ex)
            {
                if (ex.Number == -2) // Código de error para TimeOut
                {
                    // Manejar la excepción de TimeOut
                    //en el caso de que se acabe el tiempo de respuesta
                    //Mostrar mensaje indicando que se acabó el tiempo de espera de respuesta
                    MessageBox.Show("Tiempo de respuesta agotado, por favor, vuelva a intentarlo", ex.Message);
                    InicioSesionSuperUsuario mostrar = new InicioSesionSuperUsuario();
                    mostrar.Show();
                    CloseCon();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error", ex.Message);
                CloseCon();
            }
        }

        //validar los datos de inicio de sesión del tipo de usuario Administrativo y Empleado
        public void validar1(string user, string contra)
        {
            try
            {
                Open();
                string consulta = "select Usuario,convert(varchar(50),DECRYPTBYPASSPHRASE('PAS23',Pass)),Tipo from Usuarios where Usuario = '" + user + "' and DECRYPTBYPASSPHRASE('PAS23',Pass) = '" + contra + "'";
                SqlCommand cmd = new SqlCommand(consulta, SqlCon);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                //Definiendo el tiempo máximo que se quiere esperar
                cmd.CommandTimeout = 1;
                //creacion de tabla que contendrá las filas encontradas en la consulta sql
                DataTable dt = new DataTable();
                //agregando filas a la tabla
                sda.Fill(dt);
                //si encuentra un resultado que coincida
                if (dt.Rows.Count > 0)
                {
                    if (dt.Rows[0][2].ToString().Equals("Admin"))
                    {
                        //Objeto para mostrar el menú principal de los usuarios tipo "Admin" 
                        //para usuarios administrativos
                        MenuAdministrativo menuadmin = new MenuAdministrativo();
                        //mostrar formulario para registrar usuarios
                        menuadmin.Show();
                    }else if (dt.Rows[0][2].ToString().Equals("Empleado"))
                    {
                        //Objeto para mostrar el menú principal de los usuarios tipo "Empleado" 
                        //para empleados
                        MenuEmpleados menuEmpleados = new MenuEmpleados();
                        //mostrar formulario de menú para empleados
                        menuEmpleados.Show();
                    }
                    else
                    {
                        //en caso de que no se encuentren usuarios con el tipo de usuario predefinido
                        MessageBox.Show("No hay usuarios que coincidan con los datos proporcionados");
                        InicioDeSesioncs mostrar = new InicioDeSesioncs();
                        mostrar.Show();
                    }
                }
                else
                {

                    MessageBox.Show("No hay usuarios que coincidan con los datos proporcionados");
                    InicioDeSesioncs mostrar = new InicioDeSesioncs();
                    mostrar.Show();
                }
                CloseCon();
            }
            catch (SqlException ex)
            {
                if (ex.Number == -2) // Código de error para TimeOut
                {
                    // Manejar la excepción de TimeOut
                    //en el caso de que se acabe el tiempo de respuesta
                    //Mostrar mensaje indicando que se acabó el tiempo de espera de respuesta
                    MessageBox.Show("Tiempo de respuesta agotado, por favor, vuelva a intentarlo", ex.Message);
                    InicioDeSesioncs mostrarform = new InicioDeSesioncs();
                    mostrarform.Show();
                    CloseCon();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error", ex.Message);
                CloseCon();
            }
        }

        // Declaramos la variable que manejará la cadena de conexión
        public static SqlConnection conexion = null;
        public static SqlConnection getCon()
        {
            if (conexion == null) // Verificamos si no hay ninguna conexión
            {
                try
                {
                    // Proporcionamos la ruta donde se encuentra la base de datos
                    /* En este caso hacemos uso de la propiedad “MultipleActiveResultSets”. Si es true, una
                   aplicación puede mantener conjuntos de resultados activos múltiples (MARS). Si es
                   false, una aplicación debe procesar o cancelar todos los conjuntos de resultados de un
                   lote antes de poder ejecutar cualquier otro lote en esa conexión. */
                    conexion = new SqlConnection("Data Source=  DESKTOP-NFDMETJ;Initial Catalog=BeautyFashion1;Integrated Security=True");


                    conexion.Open(); // Abrimos la conexión
                }
                catch (SqlException e)
                {
                    MessageBox.Show("Error de la base de datos: " + e.Message, "Conexión a base de datos en SQL Server", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    /* El método "MessageLoop" obtiene un valor que indica si existe un bucle de mensajes
                    en el subproceso */
                    if (Application.MessageLoop)
                    {
                        Application.Exit();
                    }
                    else
                    {
                        Environment.Exit(1);
                    }
                }
            }
            return conexion;
        }
        // Método para ejecutar instrucciones SQL
        public static void Ejecutar(String sql)
        {
            SqlCommand comando = new SqlCommand(sql, Conexion.getCon()); // Creamos un objeto de tipo "SqlCommand"
            comando.ExecuteNonQuery(); // Ejecutamos la instrucción
        }
        // Método para realizar lecturas en la tabla
        public static SqlDataReader Leer(String sql)
        {
            SqlCommand comando = new SqlCommand(sql, Conexion.getCon()); // Creamos un objeto de tipo "SqlCommand"
            return comando.ExecuteReader(); // Retornamos el resultado de la instrucción
        }
    }
}
