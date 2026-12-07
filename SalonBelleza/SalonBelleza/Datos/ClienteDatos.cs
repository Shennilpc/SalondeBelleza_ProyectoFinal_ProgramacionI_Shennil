using SalonBelleza.Modelo;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SalonBelleza.Datos
{
    public class ClienteDatos
    {
        public List<Cliente> Listar()
        {
            List<Cliente> lista = new List<Cliente>();
            
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "Select id_clientes, nombre, telefono From clientes Order by nombre";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        lista.Add(new Cliente(dr.GetInt32(0), dr.GetString(1), dr.GetString(2)));

                    }
                }


                
            }
            return lista;



        }
          

        public void Insertar(Cliente c)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "Insert into clientes (nombre, telefono) values (@nombre, @telefono)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@telefono", c.Telefono);
                    cmd.ExecuteNonQuery();


                }
            }
        }


        public void Actualizar(Cliente c)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "Update cliente set nombre = @nombre, telefono = @telefono where id_clientes = @id";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                    cmd.Parameters.AddWithValue("@telefono", c.Telefono);
                    cmd.Parameters.AddWithValue("@id", c.Id);
                    cmd.ExecuteNonQuery();

                }
            }
        }


        public void Eliminar (int id)
        {
            using (SqlConnection con = Conexion.Obtener())
            {
                con.Open();
                string sql = "Delete from clientes where id_clientes = @id";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }


            }
        }

    }
}
