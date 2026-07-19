using System;
using System.Windows.Forms;
using CapaEntidades;
using CapaLogica;

namespace Presentacion
{
    public partial class FrmUsuarios : Form
    {
        private readonly UsuarioLogica usuarioLogica = new UsuarioLogica();
        private Usuario usuarioSeleccionado;

        public FrmUsuarios()
        {
            InitializeComponent();
            cmbRol.SelectedIndex = 0;
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = usuarioLogica.ListarUsuarios();
            if (dgvUsuarios.Columns["Contrasena"] != null)
                dgvUsuarios.Columns["Contrasena"].Visible = false; // no mostrar la clave en la grilla
        }

        private void LimpiarCampos()
        {
            txtUsuario.Text = "";
            txtContrasena.Text = "";
            cmbRol.SelectedIndex = 0;
            chkActivo.Checked = true;
            usuarioSeleccionado = null;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (usuarioSeleccionado == null)
                {
                    var nuevo = new Usuario
                    {
                        NombreUsuario = txtUsuario.Text.Trim(),
                        Contrasena = txtContrasena.Text.Trim(),
                        Rol = cmbRol.SelectedItem?.ToString() ?? "RRHH"
                    };
                    usuarioLogica.RegistrarUsuario(nuevo);
                    MessageBox.Show("Usuario creado correctamente.");
                }
                else
                {
                    usuarioSeleccionado.NombreUsuario = txtUsuario.Text.Trim();
                    usuarioSeleccionado.Rol = cmbRol.SelectedItem?.ToString() ?? "RRHH";
                    usuarioSeleccionado.Estado = chkActivo.Checked;
                    usuarioLogica.ActualizarUsuario(usuarioSeleccionado);
                    MessageBox.Show("Usuario actualizado correctamente.");
                }

                CargarGrilla();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCambiarClave_Click(object sender, EventArgs e)
        {
            if (usuarioSeleccionado == null)
            {
                MessageBox.Show("Selecciona un usuario de la lista.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Escribe la nueva contrasena en el campo Contrasena.");
                return;
            }

            usuarioLogica.CambiarContrasena(usuarioSeleccionado.IdUsuario, txtContrasena.Text.Trim());
            MessageBox.Show("Contrasena actualizada.");
            txtContrasena.Text = "";
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (usuarioSeleccionado == null)
            {
                MessageBox.Show("Selecciona un usuario de la lista.");
                return;
            }

            if (MessageBox.Show("Deseas desactivar este usuario?", "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                usuarioLogica.EliminarUsuario(usuarioSeleccionado.IdUsuario);
                CargarGrilla();
                LimpiarCampos();
            }
        }

        private void dgvUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow?.DataBoundItem is Usuario u)
            {
                usuarioSeleccionado = u;
                txtUsuario.Text = u.NombreUsuario;
                txtContrasena.Text = "";
                cmbRol.SelectedItem = u.Rol;
                chkActivo.Checked = u.Estado;
            }
        }
    }
}
