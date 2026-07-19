using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    public class UsuarioDatos
    {
        private readonly Conexion conexion = new Conexion();

        public Usuario ValidarLogin(string usuario, string contrasena)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"SELECT * FROM Usuarios
                               WHERE NombreUsuario = @Usuario AND Contrasena = @Contrasena AND Estado = 1";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@Contrasena", contrasena);
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            return new Usuario
                            {
                                IdUsuario = (int)dr["IdUsuario"],
                                NombreUsuario = dr["NombreUsuario"].ToString(),
                                Rol = dr["Rol"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool Insertar(Usuario u)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"INSERT INTO Usuarios (NombreUsuario, Contrasena, Rol, Estado)
                               VALUES (@NombreUsuario, @Contrasena, @Rol, 1)";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
                    cmd.Parameters.AddWithValue("@Contrasena", u.Contrasena);
                    cmd.Parameters.AddWithValue("@Rol", u.Rol);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Actualizar(Usuario u)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = @"UPDATE Usuarios SET NombreUsuario=@NombreUsuario, Rol=@Rol, Estado=@Estado
                               WHERE IdUsuario=@IdUsuario";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@NombreUsuario", u.NombreUsuario);
                    cmd.Parameters.AddWithValue("@Rol", u.Rol);
                    cmd.Parameters.AddWithValue("@Estado", u.Estado);
                    cmd.Parameters.AddWithValue("@IdUsuario", u.IdUsuario);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool CambiarContrasena(int idUsuario, string nuevaContrasena)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = "UPDATE Usuarios SET Contrasena=@Contrasena WHERE IdUsuario=@IdUsuario";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Contrasena", nuevaContrasena);
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool Eliminar(int idUsuario)
        {
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = "UPDATE Usuarios SET Estado = 0 WHERE IdUsuario = @Id"; // baja logica
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@Id", idUsuario);
                    cn.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Usuario> Listar()
        {
            var lista = new List<Usuario>();
            using (var cn = conexion.ObtenerConexion())
            {
                string sql = "SELECT * FROM Usuarios ORDER BY NombreUsuario";
                using (var cmd = new SqlCommand(sql, cn))
                {
                    cn.Open();
                    using (var dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Usuario
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                NombreUsuario = dr["NombreUsuario"].ToString(),
                                Contrasena = dr["Contrasena"].ToString(),
                                Rol = dr["Rol"].ToString(),
                                Estado = Convert.ToBoolean(dr["Estado"])
                            });
                        }
                    }
                }
            }
            return lista;
        }
    }
}

