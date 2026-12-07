using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using SalonBelleza.Datos;
using SalonBelleza.Modelo;

namespace SalonBelleza.Vista
{
    public partial class FrmServicios : Form
    {
        private ServicioDatos datos = new ServicioDatos();
        private int idSeleccionado = 0;  

        public FrmServicios()
        {
            InitializeComponent();
        }

        private void FrmServicios_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }

        private void CargarTabla()
        {
            dgvServicios.DataSource = null;
            dgvServicios.DataSource = datos.Listar();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            idSeleccionado = 0;
            txtNombre.Focus();
        }

        private bool CamposValidos(out decimal precio)
        {
            precio = 0;
            if (txtNombre.Text.Trim() == "" || txtPrecio.Text.Trim() == "")
            {
                MessageBox.Show("Escribe el nombre y el precio.");
                return false;
            }
            if (!decimal.TryParse(txtPrecio.Text.Trim(), out precio) || precio <= 0)
            {
                MessageBox.Show("El precio debe ser un número mayor que 0.");
                return false;
            }
            return true;
        }

        private void dgvServicios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Servicio s = dgvServicios.Rows[e.RowIndex].DataBoundItem as Servicio;
            if (s == null) return;
            idSeleccionado = s.Id;
            txtNombre.Text = s.Nombre;
            txtPrecio.Text = s.Precio.ToString("0.00");
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            decimal precio;
            if (!CamposValidos(out precio)) return;
            try
            {
                Servicio nuevo = new Servicio(txtNombre.Text.Trim(), precio);
                datos.Insertar(nuevo);
                CargarTabla();
                LimpiarCampos();
                MessageBox.Show("Servicio guardado.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message);
            }

        }

        private void btnEditar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un servicio de la tabla.");
                return;
            }
            decimal precio;
            if (!CamposValidos(out precio)) return;
            try
            {
                Servicio s = new Servicio(idSeleccionado, txtNombre.Text.Trim(), precio);
                datos.Actualizar(s);
                CargarTabla();
                LimpiarCampos();
                MessageBox.Show("Servicio actualizado.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo editar: " + ex.Message);
            }
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un servicio de la tabla.");
                return;
            }
            DialogResult r = MessageBox.Show("¿Seguro que quieres eliminar este servicio?",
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
                MessageBox.Show("No se puede eliminar: el servicio está usado en citas.");
            }
        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            LimpiarCampos();
        }
    }
}