using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalonBelleza.Datos
{
    public class Conexion
    {
        private static readonly string cadena =
            "Server=SHENNIL\\SQLEXPRESS;Database=Salon_de_Belleza;" +
            "Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection Obtener()
        {
            return new SqlConnection(cadena);

        }

        public static bool Probar()
        {

            try
            {
                using (SqlConnection con = Obtener())
                {
                    con.Open();
                    return true;
                }
            }

            catch(Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error de Conexion" + ex.Message);
                return false;
            }

        }
    }
}
