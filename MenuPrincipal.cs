using System;
using System.Windows.Forms;

namespace BeautyFashion
{

    public partial class frmInicioApp : Form
    {
        Conexion con = new Conexion();
        public frmInicioApp()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            InicioDeSesioncs VentanaUsuario = new InicioDeSesioncs();
            VentanaUsuario.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            InicioSesionSuperUsuario iniciar = new InicioSesionSuperUsuario();
            iniciar.Show();
            //abrir conexion a base de datos
            con.Open();
        }
    }


}





