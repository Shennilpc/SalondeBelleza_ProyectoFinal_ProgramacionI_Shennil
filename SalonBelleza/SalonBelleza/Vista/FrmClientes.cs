using SalonBelleza.Datos;
using SalonBelleza.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalonBelleza.Vista
{
    public partial class FrmClientes : Form
    {

        private ClienteDatos datos = new ClienteDatos();
        private int idSeleccionado = 0;

        public FrmClientes()
        {
            InitializeComponent();
        }
        
        private void CargarTabla()
        {
            dgvClientes.DataSource = null;
            dgvClientes.DataSource = datos.Listar();
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            idSeleccionado = 0;
            txtNombre.Focus();

        }

         private bool CamposValidos()
        {
            if (txtNombre.Text.Trim() == "" || txtTelefono.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre y el telefono del Cliente");
                return false;
            }
            return true;
        }
        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!CamposValidos()) return;
            try
            {
                Cliente nuevo = new Cliente(txtNombre.Text.Trim(), txtTelefono.Text.Trim());
                datos.Insertar(nuevo);
                CargarTabla();
                LimpiarCampos();
                MessageBox.Show("Cliente Guardado");

            } 
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo Guardar" + ex.Message);
            }
        }



        private void dgvClientes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;
            Cliente c = dgvClientes.Rows[e.RowIndex].DataBoundItem as Cliente;

            if (c == null) return;
            idSeleccionado = c.Id;
            txtNombre.Text = c.Nombre;
            txtTelefono.Text = c.Telefono;


        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un Cliente de la Tabla");
                return;

            }
            if (!CamposValidos()) return;
            try
            {
                Cliente c = new Cliente(idSeleccionado, txtNombre.Text.Trim(), txtTelefono.Text.Trim());
                datos.Actualizar(c);
                CargarTabla();
                LimpiarCampos();
                MessageBox.Show("Cliente Actualizado");

            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo Actualizar" + ex.Message);
            }
            
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if(idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un Cliente para poder eliminar ");
                return;

            }
            DialogResult r = MessageBox.Show("Estas seguro de que quieres eliminar a este cliente?",
                 "Confirmar", MessageBoxButtons.YesNo);

            if (r != DialogResult.Yes) return;
            try
            {
                datos.Eliminar(idSeleccionado);
                CargarTabla();
                LimpiarCampos();

            }
            catch (SqlException)
            {
                MessageBox.Show("No se puede eliminar porque el Cliente tiene cita registrada");
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}
