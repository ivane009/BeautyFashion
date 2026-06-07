using System;
using System.Windows.Forms;

namespace BeautyFashion
{
    public partial class InicioSesionSuperUsuario : Form
    {
        

        //variable para try - catch
        bool esCorrecto;
        //variables para evaluar si lo que se ingresó en los TextBox son los datos corrector
        string user, pass;

        public InicioSesionSuperUsuario()
        {
            InitializeComponent();
            esCorrecto = false;
        }


        private void btnAtras_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmInicioApp mostrar = new frmInicioApp();
            mostrar.Show();
        }

        private void btnIniciarSesion_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Uno o más campos vacío");
            }
            else
            {
                //intentar guardar valores de text box en variables
                try
                {
                    user = txtUsuario.Text;
                    pass = txtPassword.Text;

                    //modificar variable de control
                    esCorrecto = true;
                }
                catch (Exception ex)
                {
                    // Mensaje de error
                    MessageBox.Show("ERROR: " + ex.Message, "UNO O AMBOS CAMPOS ESTÁ VACÍO");
                }
            }

            //verificar la variable de control para continuar
            if (esCorrecto == true)
            {
                //Ocultamos este formulario
                this.Hide();
                esCorrecto = false;
                    //creamos objeto de la clase conexion para acceder al método necesario para iniciar sesión
                    Conexion login = new Conexion();
                    //usamos objeto y mandamos a llamar al método validar
                    login.validar(user,pass);
            }
        }

        //Método para limpiar campos
        public void limpiar()
        {
            txtUsuario.Clear();
            txtPassword.Clear();
        }
    }
}
