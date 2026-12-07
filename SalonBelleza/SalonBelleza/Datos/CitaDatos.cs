using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using SalonBelleza.Modelo;

namespace SalonBelleza.Datos
{
    public class CitaDatos
    {
        public List<Cita> Listar()
        {
            List<Cita> lista = new List<Cita>();
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql =
                    "SELECT ci.id_citas, ci.fecha, ci.hora, ci.descuento, ci.estado, " +
                    "cl.id_clientes, cl.nombre, cl.telefono, " +
                    "e.id_empleados, e.nombre, e.telefono, e.especialidad, e.sueldo, " +
                    "s.id_servicios, s.nombre, s.precio " +
                    "FROM citas ci " +
                    "JOIN clientes cl ON ci.id_clientes = cl.id_clientes " +
                    "JOIN empleados e ON ci.id_empleados = e.id_empleados " +
                    "JOIN servicios s ON ci.id_servicios = s.id_servicios " +
                    "ORDER BY ci.fecha DESC, ci.hora";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        Cliente cliente = new Cliente(dr.GetInt32(5), dr.GetString(6), dr.GetString(7));
                        Empleado empleado = new Empleado(dr.GetInt32(8), dr.GetString(9), dr.GetString(10),
                                                         dr.GetString(11), dr.GetDecimal(12));
                        Servicio servicio = new Servicio(dr.GetInt32(13), dr.GetString(14), dr.GetDecimal(15));

                        Cita cita = new Cita(dr.GetInt32(0), cliente, empleado, servicio,
                                             dr.GetDateTime(1), (TimeSpan)dr.GetValue(2),
                                             dr.GetDecimal(3), dr.GetString(4));
                        lista.Add(cita);
                    }
                }
            }
            return lista;
        }

        public void Insertar(Cita c)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "INSERT INTO citas (id_clientes, id_empleados, id_servicios, fecha, hora, descuento, total, estado) " +
                             "VALUES (@cliente, @empleado, @servicio, @fecha, @hora, @descuento, @total, @estado)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@cliente", c.Cliente.Id);
                    cmd.Parameters.AddWithValue("@empleado", c.Empleado.Id);
                    cmd.Parameters.AddWithValue("@servicio", c.Servicio.Id);
                    cmd.Parameters.AddWithValue("@fecha", c.Fecha.Date);
                    cmd.Parameters.AddWithValue("@hora", c.Hora);
                    cmd.Parameters.AddWithValue("@descuento", c.Descuento);
                    cmd.Parameters.AddWithValue("@total", c.Total);
                    cmd.Parameters.AddWithValue("@estado", c.Estado);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void ActualizarEstado(int id, string estado)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "UPDATE citas SET estado = @estado WHERE id_citas = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@estado", estado);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool EmpleadoOcupado(int idEmpleado, DateTime fecha, TimeSpan hora)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "SELECT COUNT(*) FROM citas WHERE id_empleados = @empleado " +
                             "AND fecha = @fecha AND hora = @hora AND estado <> 'Cancelada'";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@empleado", idEmpleado);
                    cmd.Parameters.AddWithValue("@fecha", fecha.Date);
                    cmd.Parameters.AddWithValue("@hora", hora);
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }
    }
}