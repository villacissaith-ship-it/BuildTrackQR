using System;

namespace CapaEntidades
{
    public class Asistencia
    {
        public int IdAsistencia { get; set; }
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } // para mostrar en grillas/reportes
        public DateTime Fecha { get; set; }
        public TimeSpan? HoraEntrada { get; set; }
        public TimeSpan? HoraSalida { get; set; }
        public string Observacion { get; set; }
    }
}
