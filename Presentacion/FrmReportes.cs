using System;
using System.Windows.Forms;
using CapaLogica;

namespace Presentacion
{
    public partial class FrmReportes : Form
    {
        private readonly AsistenciaLogica asistenciaLogica = new AsistenciaLogica();

        public FrmReportes()
        {
            InitializeComponent();
            dtpFecha.Value = DateTime.Today;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            dgvAsistencias.DataSource = null;
            dgvAsistencias.DataSource = asistenciaLogica.ListarAsistenciasPorFecha(dtpFecha.Value);
        }
    }
}
