namespace SalonBelleza.Modelo
{
   
        public abstract class Persona
        {
            protected int id;
            protected string nombre;
            protected string telefono;
           
            public Persona(int id, string nombre, string telefono)
           {
            this.id = id;
            this.nombre = nombre;
            this.telefono = telefono;
           }
             
        
            public int Id { get { return id; } set { id = value; } }
            public string Nombre { get { return nombre; } set { nombre = value; } }
            public string Telefono { get { return telefono; } set { nombre = value; } }

        public abstract string MostrarInformacion();



        }
    

}
