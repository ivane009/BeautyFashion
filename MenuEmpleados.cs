using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BeautyFashion
{
    public partial class MenuEmpleados : Form
    {
        public MenuEmpleados()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
           
        }

        private void buttonRegistrarCliente_Click(object sender, EventArgs e)
        {
            RegistroCliente rc = new RegistroCliente();
            rc.Show();
        }

        private void buttonRegistrarServicio_Click(object sender, EventArgs e)
        {
            RegistroServicio rs = new RegistroServicio();
            rs.Show();
        }
    }
}
