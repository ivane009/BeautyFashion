using System;
using System.Windows.Forms;

namespace BeautyFashion
{
    public partial class InicioDeSesioncs : Form
    {
        //variables de usuario y contraseña
        string user, password;
        // variable de control para try - catch
        bool esCorrecto;
        public InicioDeSesioncs()
        {
            InitializeComponent();
            esCorrecto = false;
        }

        private void BTIniciarsesion_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtPass.Text))
            {
                MessageBox.Show("HAY UNO O AMBOS CAMPOS ESTÁ VACÍO");
            }
            else
            {
                try
                {
                    //leer textbox en variables
                    user = txtUsuario.Text;
                    password = txtPass.Text;
                    //cambiar valor de variable de control
                    esCorrecto = true;
                }
                catch (Exception ex)
                {
                    Limpiar();
                    MessageBox.Show("ERROR: " + ex.Message, "UNO O AMBOS CAMPOS ESTÁ VACÍO");
                }
            }
            

            //Evaluar variable de control
            if (esCorrecto == true)
            {
                //ocultamos este formulario
                this.Hide();
                //volvemos al estado inicial a la variable esCorrecto
                esCorrecto=false;
                //llamando al método para iniciar sesión a través de un objeto
                Conexion logus = new Conexion();
                logus.validar1(user, password);
            }
        }

        private void btnAtras_Click(object sender, EventArgs e)
        {
            //regresar a la pantalla de menú principal
            this.Hide();
            frmInicioApp mostrar = new frmInicioApp();
            mostrar.Show();
        }

        private void BTLimpiar_Click(object sender, EventArgs e)
        {
            //llamando al método para vaciar el campo de usuario y contraseña
            Limpiar();
        }


        //Método para limpiar campo de usuario y contraseña
        public void Limpiar()
        {
            txtUsuario.Clear();
            txtPass.Clear();
        }
    }
}
