using System;
using System.Collections.Generic;
using CapaDatos;
using CapaEntidades;

namespace CapaLogica
{
    public class UsuarioLogica
    {
        private readonly UsuarioDatos usuarioDatos = new UsuarioDatos();

        public bool RegistrarUsuario(Usuario u)
        {
            if (string.IsNullOrWhiteSpace(u.NombreUsuario) || string.IsNullOrWhiteSpace(u.Contrasena))
                throw new Exception("El nombre de usuario y la contrasena son obligatorios.");

            if (string.IsNullOrWhiteSpace(u.Rol))
                u.Rol = "RRHH";

            return usuarioDatos.Insertar(u);
        }

        public bool ActualizarUsuario(Usuario u) => usuarioDatos.Actualizar(u);

        public bool CambiarContrasena(int idUsuario, string nuevaContrasena)
        {
            if (string.IsNullOrWhiteSpace(nuevaContrasena))
                throw new Exception("La nueva contrasena no puede estar vacia.");

            return usuarioDatos.CambiarContrasena(idUsuario, nuevaContrasena);
        }

        public bool EliminarUsuario(int idUsuario) => usuarioDatos.Eliminar(idUsuario);

        public List<Usuario> ListarUsuarios() => usuarioDatos.Listar();
    }
}
