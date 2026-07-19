using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    public class AsistenciaDatos
    {
        private readonly Conexion conexion = new Conexion();

        // Busca si el empleado ya tiene un registro de asistencia hoy sin salida marcada
        public Asistencia ObtenerAsistenciaAbiertaHoy(int idEmpleado)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT TOP 1 * FROM Asistencias
                               WHERE IdEmpleado = @IdEmpleado AND Fecha = CAST(GETDATE() AS DATE)
                               ORDER BY IdAsistencia DESC";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Asistencia
                            {
                                IdAsistencia = Convert.ToInt32(dr["IdAsistencia"]),
                                IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                                Fecha = Convert.ToDateTime(dr["Fecha"]),
                                HoraEntrada = dr["HoraEntrada"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)dr["HoraEntrada"],
                                HoraSalida = dr["HoraSalida"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)dr["HoraSalida"]
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool RegistrarEntrada(int idEmpleado)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"INSERT INTO Asistencias (IdEmpleado, Fecha, HoraEntrada)
                               VALUES (@IdEmpleado, CAST(GETDATE() AS DATE), CAST(GETDATE() AS TIME))";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@IdEmpleado", idEmpleado);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool RegistrarSalida(int idAsistencia)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"UPDATE Asistencias SET HoraSalida = CAST(GETDATE() AS TIME)
                               WHERE IdAsistencia = @Id";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", idAsistencia);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Asistencia> ListarPorFecha(DateTime fecha)
        {
            var lista = new List<Asistencia>();
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT a.*, (e.Nombres + ' ' + e.Apellidos) AS NombreEmpleado
                               FROM Asistencias a
                               INNER JOIN Empleados e ON a.IdEmpleado = e.IdEmpleado
                               WHERE a.Fecha = @Fecha
                               ORDER BY a.HoraEntrada";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Asistencia
                            {
                                IdAsistencia = Convert.ToInt32(dr["IdAsistencia"]),
                                IdEmpleado = Convert.ToInt32(dr["IdEmpleado"]),
                                NombreEmpleado = dr["NombreEmpleado"].ToString(),
                                Fecha = Convert.ToDateTime(dr["Fecha"]),
                                HoraEntrada = dr["HoraEntrada"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)dr["HoraEntrada"],
                                HoraSalida = dr["HoraSalida"] == DBNull.Value ? (TimeSpan?)null : (TimeSpan)dr["HoraSalida"]
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}
