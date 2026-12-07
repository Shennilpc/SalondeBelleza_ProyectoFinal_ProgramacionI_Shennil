using SalonBelleza.Datos;
using SalonBelleza.Modelo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalonBelleza.Vista
{
    public partial class FrmEmpleados : Form
    {
        private EmpleadoDatos datos = new EmpleadoDatos();
        private int idSeleccionado = 0;
        public FrmEmpleados()
        {
            InitializeComponent();
        }
        private void CargarTabla()
        {
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = datos.Listar();
        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {
            CargarTabla();
        }


        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtSueldo.Clear();
            cmbEspecialidad.SelectedIndex = -1;
            idSeleccionado = 0;
            txtNombre.Focus();
        }

        private bool CamposValidos(out decimal sueldo)
        {
            sueldo = 0;
            if (txtNombre.Text.Trim() == "" || txtTelefono.Text.Trim() == "" ||
                cmbEspecialidad.Text.Trim() == "" || txtSueldo.Text.Trim() == "")
            {
                MessageBox.Show("Completa todos los campos.");
                return false;
            }
            if (!decimal.TryParse(txtSueldo.Text.Trim(), out sueldo) || sueldo <= 0)
            {
                MessageBox.Show("El sueldo debe ser un número mayor que 0 (sin comas).");
                return false;
            }
            return true;
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click_1(object sender, EventArgs e)
        {

        }

        private void txtTelefono_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click_2(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            decimal sueldo;
            if (!CamposValidos(out sueldo)) return;
            try
            {
                Empleado nuevo = new Empleado(txtNombre.Text.Trim(), txtTelefono.Text.Trim(),
                                              cmbEspecialidad.Text.Trim(), sueldo);
                datos.Insertar(nuevo);
                CargarTabla();
                LimpiarCampos();
                MessageBox.Show("Empleado guardado.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un empleado de la tabla.");
                return;
            }
            decimal sueldo;
            if (!CamposValidos(out sueldo)) return;
            try
            {
                Empleado emp = new Empleado(idSeleccionado, txtNombre.Text.Trim(), txtTelefono.Text.Trim(),
                                            cmbEspecialidad.Text.Trim(), sueldo);
                datos.Actualizar(emp);
                CargarTabla();
                LimpiarCampos();
                MessageBox.Show("Empleado actualizado.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo editar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Selecciona un empleado de la tabla.");
                return;
            }
            DialogResult r = MessageBox.Show("¿Seguro que quieres eliminar este empleado?",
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
             
                MessageBox.Show("No se puede eliminar: el empleado tiene citas registradas.");
            }
        }

        private void dgvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Empleado emp = dgvEmpleados.Rows[e.RowIndex].DataBoundItem as Empleado;
            if (emp == null) return;
            idSeleccionado = emp.Id;
            txtNombre.Text = emp.Nombre;
            txtTelefono.Text = emp.Telefono;
            cmbEspecialidad.Text = emp.Especialidad;
            txtSueldo.Text = emp.Sueldo.ToString("0.00");
        }
    }
}
