using System;

namespace CapaEntidades
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string Cedula { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Cargo { get; set; }
        public string CodigoQR { get; set; }
        public bool Estado { get; set; }
        public DateTime FechaRegistro { get; set; }

        public string NombreCompleto => $"{Nombres} {Apellidos}";
    }
}
