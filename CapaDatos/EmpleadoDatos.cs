using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    public class EmpleadoDatos
    {
        private readonly Conexion conexion = new Conexion();

        public bool Insertar(Empleado emp)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"INSERT INTO Empleados (Cedula, Nombres, Apellidos, Cargo, CodigoQR, Estado)
                               VALUES (@Cedula, @Nombres, @Apellidos, @Cargo, @CodigoQR, 1)";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Cedula", emp.Cedula);
                    cmd.Parameters.AddWithValue("@Nombres", emp.Nombres);
                    cmd.Parameters.AddWithValue("@Apellidos", emp.Apellidos);
                    cmd.Parameters.AddWithValue("@Cargo", emp.Cargo);
                    cmd.Parameters.AddWithValue("@CodigoQR", emp.CodigoQR);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Actualizar(Empleado emp)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"UPDATE Empleados SET Cedula=@Cedula, Nombres=@Nombres, Apellidos=@Apellidos,
                               Cargo=@Cargo, Estado=@Estado WHERE IdEmpleado=@IdEmpleado";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Cedula", emp.Cedula);
                    cmd.Parameters.AddWithValue("@Nombres", emp.Nombres);
                    cmd.Parameters.AddWithValue("@Apellidos", emp.Apellidos);
                    cmd.Parameters.AddWithValue("@Cargo", emp.Cargo);
                    cmd.Parameters.AddWithValue("@Estado", emp.Estado);
                    cmd.Parameters.AddWithValue("@IdEmpleado", emp.IdEmpleado);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int idEmpleado)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = "UPDATE Empleados SET Estado = 0 WHERE IdEmpleado = @Id"; // baja logica
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", idEmpleado);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Empleado> Listar()
        {
            var lista = new List<Empleado>();
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = "SELECT * FROM Empleados ORDER BY Apellidos";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(MapearEmpleado(dr));
                        }
                    }
                }
            }
            return lista;
        }

        public Empleado ObtenerPorCodigoQR(string codigoQR)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = "SELECT * FROM Empleados WHERE CodigoQR = @CodigoQR AND Estado = 1";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@CodigoQR", codigoQR);
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                            return MapearEmpleado(dr);
                    }
                }
            }
            return null;
        }

        private Empleado MapearEmpleado(IDataRecord dr)
        {
            return new Empleado
            {
                IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                Cedula = dr["Cedula"].ToString(),
                Nombres = dr["Nombres"].ToString(),
                Apellidos = dr["Apellidos"].ToString(),
                Cargo = dr["Cargo"].ToString(),
                CodigoQR = dr["CodigoQR"].ToString(),
                Estado = Convert.ToBoolean(dr["Estado"]),
                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
            };
        }
    }
}
