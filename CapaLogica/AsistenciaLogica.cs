using System;
using System.Collections.Generic;
using CapaDatos;
using CapaEntidades;

namespace CapaLogica
{
    public class AsistenciaLogica
    {
        private readonly AsistenciaDatos asistenciaDatos = new AsistenciaDatos();
        private readonly EmpleadoDatos empleadoDatos = new EmpleadoDatos();

        /// <summary>
        /// Procesa la lectura de un codigo QR: si el empleado no tiene
        /// entrada registrada hoy, marca entrada; si ya tiene entrada
        /// pero no salida, marca salida.
        /// </summary>
        public string ProcesarLecturaQR(string codigoQR)
        {
            var empleado = empleadoDatos.ObtenerPorCodigoQR(codigoQR);
            if (empleado == null)
                return "Codigo QR no reconocido o empleado inactivo.";

            var asistenciaAbierta = asistenciaDatos.ObtenerAsistenciaAbiertaHoy(empleado.IdEmpleado);

            if (asistenciaAbierta == null)
            {
                asistenciaDatos.RegistrarEntrada(empleado.IdEmpleado);
                return $"Entrada registrada para {empleado.NombreCompleto} a las {DateTime.Now:HH:mm:ss}.";
            }
            else if (asistenciaAbierta.HoraSalida == null)
            {
                asistenciaDatos.RegistrarSalida(asistenciaAbierta.IdAsistencia);
                return $"Salida registrada para {empleado.NombreCompleto} a las {DateTime.Now:HH:mm:ss}.";
            }
            else
            {
                return $"{empleado.NombreCompleto} ya registro entrada y salida el dia de hoy.";
            }
        }

        public List<Asistencia> ListarAsistenciasPorFecha(DateTime fecha) => asistenciaDatos.ListarPorFecha(fecha);
    }
}
