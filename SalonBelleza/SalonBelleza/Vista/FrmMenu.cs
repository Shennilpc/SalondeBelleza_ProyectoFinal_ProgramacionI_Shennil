using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalonBelleza.Vista
{
    public partial class FrmMenu : Form
    {
        public FrmMenu()
        {
            InitializeComponent();
        }

        private void FrmMenu_Load(object sender, EventArgs e)
        {
         

        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            FrmClientes ventana = new FrmClientes();
            ventana.ShowDialog();
        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            FrmEmpleados ventana = new FrmEmpleados();
            ventana.ShowDialog();
        }

        private void btnServicios_Click(object sender, EventArgs e)
        {
            FrmServicios ventana = new FrmServicios();
            ventana.ShowDialog();

        }

        private void btnCitas_Click(object sender, EventArgs e)
        {
            FrmCitas ventana = new FrmCitas();
            ventana.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
