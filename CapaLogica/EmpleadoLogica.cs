using System;
using System.Collections.Generic;
using CapaDatos;
using CapaEntidades;

namespace CapaLogica
{
    public class EmpleadoLogica
    {
        private readonly EmpleadoDatos empleadoDatos = new EmpleadoDatos();

        public bool RegistrarEmpleado(Empleado emp)
        {
            if (string.IsNullOrWhiteSpace(emp.Cedula) || string.IsNullOrWhiteSpace(emp.Nombres))
                throw new Exception("La cedula y los nombres son obligatorios.");

            // Genera un codigo unico que sera el contenido del QR (ej: BT-EMP-000123ABCD)
            emp.CodigoQR = "BT-EMP-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();

            return empleadoDatos.Insertar(emp);
        }

        public bool ActualizarEmpleado(Empleado emp) => empleadoDatos.Actualizar(emp);

        public bool EliminarEmpleado(int idEmpleado) => empleadoDatos.Eliminar(idEmpleado);

        public List<Empleado> ListarEmpleados() => empleadoDatos.Listar();

        public Empleado BuscarPorCodigoQR(string codigoQR) => empleadoDatos.ObtenerPorCodigoQR(codigoQR);
    }
}
