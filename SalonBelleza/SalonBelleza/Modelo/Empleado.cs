namespace SalonBelleza.Modelo
{
    public class Empleado : Persona
    {
        private string especialidad;
        private decimal sueldo;

        public Empleado(int id, string nombre, string telefono, string especialidad, decimal sueldo)
            : base(id, nombre, telefono)
        {
            this.especialidad = especialidad;
            this.sueldo = sueldo;
        }

        public Empleado(string nombre, string telefono, string especialidad, decimal sueldo)
            : this(0, nombre, telefono, especialidad, sueldo)
        {
        }

        public string Especialidad { get { return especialidad; } set { especialidad = value; } }
        public decimal Sueldo { get { return sueldo; } set { sueldo = value; } }

        public override string MostrarInformacion()
        {
            return "Empleado: " + nombre + " (" + especialidad + ") - Sueldo: " + sueldo.ToString("N2");
        }

        public override string ToString()
        {
            return nombre;
        }
    }
}
