using System;
using System.Windows.Forms;
using CapaEntidades;

namespace Presentacion
{
    public partial class FrmPrincipal : Form
    {
        private readonly Usuario usuarioActual;

        public FrmPrincipal(Usuario usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
            lblBienvenida.Text = $"Bienvenido, {usuario.NombreUsuario} ({usuario.Rol})";
        }

        private void mnuEmpleados_Click(object sender, EventArgs e)
        {
            new FrmEmpleados().Show();
        }

        private void mnuAsistencia_Click(object sender, EventArgs e)
        {
            new FrmRegistroAsistencia().Show();
        }

        private void mnuReportes_Click(object sender, EventArgs e)
        {
            new FrmReportes().Show();
        }

        private void mnuUsuarios_Click(object sender, EventArgs e)
        {
            new FrmUsuarios().Show();
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
