using System;
using System.Windows.Forms;
using CapaDatos;

namespace Presentacion
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioDatos usuarioDatos = new UsuarioDatos();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                var usuario = usuarioDatos.ValidarLogin(txtUsuario.Text.Trim(), txtContrasena.Text.Trim());
                if (usuario != null)
                {
                    var frmPrincipal = new FrmPrincipal(usuario);
                    this.Hide();
                    frmPrincipal.FormClosed += (s2, e2) => this.Close();
                    frmPrincipal.Show();
                }
                else
                {
                    lblMensaje.Text = "Usuario o contrasena incorrectos.";
                }
            }
            catch (Exception ex)
            {
                lblMensaje.Text = "Error de conexion: " + ex.Message;
            }
        }
    }
}
