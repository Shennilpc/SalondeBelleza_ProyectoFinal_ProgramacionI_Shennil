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
    public partial class FrmCitas : Form
    {
        private CitaDatos datosCitas = new CitaDatos();
        private List<Cita> citas = new List<Cita>();
        public FrmCitas()
        {
            InitializeComponent();
        }

        private void pnlLateral_Paint(object sender, PaintEventArgs e)
        {

        }
        private void CargarCombos()
        {
            cmbCliente.DataSource = new ClienteDatos().Listar();
            cmbEmpleado.DataSource = new EmpleadoDatos().Listar();
            cmbServicio.DataSource = new ServicioDatos().Listar();
            cmbCliente.SelectedIndex = -1;
            cmbEmpleado.SelectedIndex = -1;
            cmbServicio.SelectedIndex = -1;
        }

        private void CargarTabla()
        {
            citas = datosCitas.Listar();

            dgvCitas.DataSource = citas.Select(c => new
            {
                c.Id,
                Cliente = c.Cliente.Nombre,
                Empleado = c.Empleado.Nombre,
                Servicio = c.Servicio.Nombre,
                Fecha = c.Fecha.ToString("dd/MM/yyyy"),
                Hora = c.Hora.ToString(@"hh\:mm"),
                Descuento = c.Descuento,
                Total = c.Total,
                c.Estado
            }).ToList();

            dgvCitas.ClearSelection();
            dgvCitas.CurrentCell = null;
        }

        private bool LeerDescuento(out decimal descuento)
        {
            descuento = 0;
            if (txtDescuento.Text.Trim() == "") return true;
            if (!decimal.TryParse(txtDescuento.Text.Trim(), out descuento)) return false;
            return descuento >= 0 && descuento <= 100;
        }

        private void ActualizarTotal()
        {
            Servicio servicio = cmbServicio.SelectedItem as Servicio;
            decimal descuento;
            if (servicio == null || !LeerDescuento(out descuento))
            {
                lblTotal.Text = "Total a pagar: RD$ 0.00";
                return;
            }

            Cita temporal = new Cita(0, null, null, servicio, DateTime.Today, TimeSpan.Zero, descuento, "Pendiente");
            decimal total = (descuento == 0) ? temporal.CalcularTotal() : temporal.CalcularTotal(descuento);
            lblTotal.Text = "Total a pagar: RD$ " + total.ToString("N2");
        }

        private void LimpiarCampos()
        {
            cmbCliente.SelectedIndex = -1;
            cmbEmpleado.SelectedIndex = -1;
            cmbServicio.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Today;
            txtDescuento.Text = "0";
            ActualizarTotal();
        }

        private void FrmCitas_Load(object sender, EventArgs e)
        {

            CargarCombos();
            CargarTabla();
            ActualizarTotal();
        }

        private void btnCompletar_Click(object sender, EventArgs e)
        {
            Cita cita = CitaSeleccionada();
            if (cita == null) return;
            try
            {
                cita.Completar();  
                datosCitas.ActualizarEstado(cita.Id, cita.Estado);
                CargarTabla();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo actualizar: " + ex.Message);
            }
        }

        private void cmbCliente_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbServicio_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarTotal();

        }

        private void txtDescuento_TextChanged(object sender, EventArgs e)
        {
            ActualizarTotal();

        }

        private void btnAgendar_Click(object sender, EventArgs e)
        {

            Cliente cliente = cmbCliente.SelectedItem as Cliente;
            Empleado empleado = cmbEmpleado.SelectedItem as Empleado;
            Servicio servicio = cmbServicio.SelectedItem as Servicio;

            if (cliente == null || empleado == null || servicio == null)
            {
                MessageBox.Show("Elige el cliente, el empleado y el servicio.");
                return;
            }
            decimal descuento;
            if (!LeerDescuento(out descuento))
            {
                MessageBox.Show("El descuento debe ser un número entre 0 y 100.");
                return;
            }
            DateTime fecha = dtpFecha.Value.Date;
            TimeSpan hora = new TimeSpan(dtpHora.Value.Hour, dtpHora.Value.Minute, 0);
            if (fecha < DateTime.Today)
            {
                MessageBox.Show("La fecha no puede ser anterior a hoy.");
                return;
            }

            try
            {
                if (datosCitas.EmpleadoOcupado(empleado.Id, fecha, hora))
                {
                    MessageBox.Show("Ese empleado ya tiene una cita a esa fecha y hora.");
                    return;
                }

                Cita nueva = new Cita(0, cliente, empleado, servicio, fecha, hora, descuento, "Pendiente");
                nueva.Agendar();  
                datosCitas.Insertar(nueva);
                CargarTabla();
                LimpiarCampos();
                MessageBox.Show("Cita agendada.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo agendar: " + ex.Message);
            }
        }
        private Cita CitaSeleccionada()
        {
            if (dgvCitas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una cita de la tabla.");
                return null;
            }
            int id = Convert.ToInt32(dgvCitas.SelectedRows[0].Cells["Id"].Value);
            return citas.Find(c => c.Id == id);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Cita cita = CitaSeleccionada();
            if (cita == null) return;
            DialogResult r = MessageBox.Show("¿Seguro que quieres cancelar esta cita?",
                                             "Confirmar", MessageBoxButtons.YesNo);
            if (r != DialogResult.Yes) return;
            try
            {
                cita.Cancelar();  
                datosCitas.ActualizarEstado(cita.Id, cita.Estado);
                CargarTabla();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo actualizar: " + ex.Message);
            }
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }
    }
}
