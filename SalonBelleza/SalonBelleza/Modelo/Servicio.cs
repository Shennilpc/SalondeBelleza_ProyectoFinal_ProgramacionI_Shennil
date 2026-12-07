namespace SalonBelleza.Modelo
{
    public class Servicio
    {
        private int id;
        private string nombre;
        private decimal precio;

        public Servicio(int id, string nombre, decimal precio)
        {
            this.id = id;
            this.nombre = nombre;
            this.precio = precio;

        }

        public Servicio(string nombre, decimal precio)
            : this (0, nombre, precio)
        {

        }

        public int Id { get { return id; } set { id = value; } }
        public string Nombre { get { return nombre; } set { nombre = value; } }
        public decimal Precio { get { return precio; } set { precio = value; } }


        public override string ToString()
        {
            return nombre + "- " + precio.ToString("N2");
        }



    }

}
