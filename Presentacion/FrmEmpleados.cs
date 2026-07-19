using System;
using System.IO;
using System.Windows.Forms;
using CapaEntidades;
using CapaLogica;

namespace Presentacion
{
    public partial class FrmEmpleados : Form
    {
        private readonly EmpleadoLogica empleadoLogica = new EmpleadoLogica();
        private readonly QRLogica qrLogica = new QRLogica();
        private Empleado empleadoSeleccionado;

        public FrmEmpleados()
        {
            InitializeComponent();
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            dgvEmpleados.DataSource = null;
            dgvEmpleados.DataSource = empleadoLogica.ListarEmpleados();
        }

        private void LimpiarCampos()
        {
            txtCedula.Text = "";
            txtNombres.Text = "";
            txtApellidos.Text = "";
            txtCargo.Text = "";
            picQR.Image = null;
            empleadoSeleccionado = null;
        }

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (empleadoSeleccionado == null)
                {
                    var nuevo = new Empleado
                    {
                        Cedula = txtCedula.Text.Trim(),
                        Nombres = txtNombres.Text.Trim(),
                        Apellidos = txtApellidos.Text.Trim(),
                        Cargo = txtCargo.Text.Trim()
                    };
                    empleadoLogica.RegistrarEmpleado(nuevo);
                    MessageBox.Show("Empleado registrado. Su codigo QR fue generado automaticamente.");
                }
                else
                {
                    empleadoSeleccionado.Cedula = txtCedula.Text.Trim();
                    empleadoSeleccionado.Nombres = txtNombres.Text.Trim();
                    empleadoSeleccionado.Apellidos = txtApellidos.Text.Trim();
                    empleadoSeleccionado.Cargo = txtCargo.Text.Trim();
                    empleadoSeleccionado.Estado = true;
                    empleadoLogica.ActualizarEmpleado(empleadoSeleccionado);
                    MessageBox.Show("Empleado actualizado.");
                }

                CargarGrilla();
                LimpiarCampos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (empleadoSeleccionado == null)
            {
                MessageBox.Show("Selecciona un empleado de la lista.");
                return;
            }

            if (MessageBox.Show("Deseas dar de baja a este empleado?", "Confirmar",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                empleadoLogica.EliminarEmpleado(empleadoSeleccionado.IdEmpleado);
                CargarGrilla();
                LimpiarCampos();
            }
        }

        private void btnGenerarQR_Click(object sender, EventArgs e)
        {
            if (empleadoSeleccionado == null)
            {
                MessageBox.Show("Selecciona un empleado para ver su codigo QR.");
                return;
            }

            picQR.Image = qrLogica.GenerarQR(empleadoSeleccionado.CodigoQR);

            if (MessageBox.Show("Deseas guardar el QR como imagen PNG?", "Guardar QR",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (var sfd = new SaveFileDialog { Filter = "Imagen PNG|*.png", FileName = $"QR_{empleadoSeleccionado.Cedula}.png" })
                {
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        qrLogica.GuardarQRComoImagen(empleadoSeleccionado.CodigoQR, sfd.FileName);
                        MessageBox.Show("QR guardado en: " + sfd.FileName);
                    }
                }
            }
        }

        private void dgvEmpleados_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow?.DataBoundItem is Empleado emp)
            {
                empleadoSeleccionado = emp;
                txtCedula.Text = emp.Cedula;
                txtNombres.Text = emp.Nombres;
                txtApellidos.Text = emp.Apellidos;
                txtCargo.Text = emp.Cargo;
                picQR.Image = null;
            }
        }
    }
}
