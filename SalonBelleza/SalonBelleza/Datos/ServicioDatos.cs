using System.Collections.Generic;
using System.Data.SqlClient;
using SalonBelleza.Modelo;

namespace SalonBelleza.Datos
{
    public class ServicioDatos
    {
        public List<Servicio> Listar()
        {
            List<Servicio> lista = new List<Servicio>();
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "SELECT id_servicios, nombre, precio FROM servicios ORDER BY nombre";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Servicio(dr.GetInt32(0), dr.GetString(1), dr.GetDecimal(2)));
                    }
                }
            }
            return lista;
        }

        public void Insertar(Servicio s)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "INSERT INTO servicios (nombre, precio) VALUES (@nombre, @precio)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", s.Nombre);
                    cmd.Parameters.AddWithValue("@precio", s.Precio);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Actualizar(Servicio s)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "UPDATE servicios SET nombre = @nombre, precio = @precio WHERE id_servicios = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", s.Nombre);
                    cmd.Parameters.AddWithValue("@precio", s.Precio);
                    cmd.Parameters.AddWithValue("@id", s.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "DELETE FROM servicios WHERE id_servicios = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
