using System.Collections.Generic;
using System.Data.SqlClient;
using SalonBelleza.Modelo;

namespace SalonBelleza.Datos
{
    public class EmpleadoDatos
    {
        public List<Empleado> Listar()
        {
            List<Empleado> lista = new List<Empleado>();
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "select id_empleados, nombre, telefono, especialidad, sueldo from empleados order by nombre";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Empleado(dr.GetInt32(0), dr.GetString(1), dr.GetString(2),
                                               dr.GetString(3), dr.GetDecimal(4)));
                    }
                }
            }
            return lista;
        }

        public void Insertar(Empleado emp)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "insert into empleados (nombre, telefono, especialidad, sueldo) " +
                             "values (@nombre, @telefono, @especialidad, @sueldo)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", emp.Nombre);
                    cmd.Parameters.AddWithValue("@telefono", emp.Telefono);
                    cmd.Parameters.AddWithValue("@especialidad", emp.Especialidad);
                    cmd.Parameters.AddWithValue("@sueldo", emp.Sueldo);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Actualizar(Empleado emp)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "update empleados set nombre = @nombre, telefono = @telefono, " +
                             "especialidad = @especialidad, sueldo = @sueldo where id_empleados = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", emp.Nombre);
                    cmd.Parameters.AddWithValue("@telefono", emp.Telefono);
                    cmd.Parameters.AddWithValue("@especialidad", emp.Especialidad);
                    cmd.Parameters.AddWithValue("@sueldo", emp.Sueldo);
                    cmd.Parameters.AddWithValue("@id", emp.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "delete from empleados where id_empleados = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
