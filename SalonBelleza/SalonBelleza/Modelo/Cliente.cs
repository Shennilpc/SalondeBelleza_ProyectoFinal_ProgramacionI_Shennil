namespace SalonBelleza.Modelo
{
    public class Cliente: Persona 
    {
        public Cliente(int id, string nombre, string telefono)
            : base(id, nombre, telefono)
        {

        }

        public Cliente(string nombre, string telefono)
            : base(0, nombre, telefono)
        {

        }

        public override string MostrarInformacion()
        {
            return "Cliente: " + nombre + "- Telefono:" + telefono;
        }

        public override string ToString()
        {
            return nombre;
        }

    }



}