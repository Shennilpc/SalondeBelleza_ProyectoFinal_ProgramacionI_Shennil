using System;
using SalonBelleza.Interfaces;

namespace SalonBelleza.Modelo
{
    public class Cita : Agendable
    {
        private int id;
        private Cliente cliente;
        private Empleado empleado;
        private Servicio servicio;
        private DateTime fecha;
        private TimeSpan hora;
        private decimal descuento;   
        private decimal total;
        private string estado;

        public Cita(int id, Cliente cliente, Empleado empleado, Servicio servicio,
                    DateTime fecha, TimeSpan hora, decimal descuento, string estado)
        {
            this.id = id;
            this.cliente = cliente;
            this.empleado = empleado;
            this.servicio = servicio;
            this.fecha = fecha;
            this.hora = hora;
            this.descuento = descuento;
            this.estado = estado;
            this.total = CalcularTotal(descuento);
        }

        public Cita(Cliente cliente, Empleado empleado, Servicio servicio, DateTime fecha, TimeSpan hora)
            : this(0, cliente, empleado, servicio, fecha, hora, 0, "Pendiente")
        {
        }

        public int Id { get { return id; } set { id = value; } }
        public Cliente Cliente { get { return cliente; } }
        public Empleado Empleado { get { return empleado; } }
        public Servicio Servicio { get { return servicio; } }
        public DateTime Fecha { get { return fecha; } }
        public TimeSpan Hora { get { return hora; } }
        public decimal Descuento { get { return descuento; } }
        public decimal Total { get { return total; } }
        public string Estado { get { return estado; } }

        public decimal CalcularTotal()
        {
            return servicio.Precio;
        }

        public decimal CalcularTotal(decimal porcentajeDescuento)
        {
            return servicio.Precio - (servicio.Precio * porcentajeDescuento / 100m);
        }

        public void Agendar()
        {
            estado = "Pendiente";
            total = CalcularTotal(descuento);
        }

        public void Cancelar()
        {
            if (estado == "Completada")
                throw new InvalidOperationException("No se puede cancelar una cita que ya esta Dcompletada.");
            estado = "Cancelada";
        }

        public void Completar()
        {
            if (estado == "Cancelada")
                throw new InvalidOperationException("No se puede completar una cita cancelada.");
            estado = "Completada";
        }
    }
}
