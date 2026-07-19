namespace Presentacion
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuEmpleados;
        private System.Windows.Forms.ToolStripMenuItem mnuAsistencia;
        private System.Windows.Forms.ToolStripMenuItem mnuReportes;
        private System.Windows.Forms.ToolStripMenuItem mnuUsuarios;
        private System.Windows.Forms.ToolStripMenuItem mnuSalir;
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblBienvenida;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuEmpleados = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuAsistencia = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuUsuarios = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.pnlTitulo.SuspendLayout();
            this.SuspendLayout();
            //
            // menuStrip1
            //
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(41, 65, 92);
            this.menuStrip1.ForeColor = System.Drawing.Color.White;
            this.menuStrip1.Renderer = new System.Windows.Forms.ToolStripProfessionalRenderer(new MenuColorTable());
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuEmpleados,
            this.mnuAsistencia,
            this.mnuReportes,
            this.mnuUsuarios,
            this.mnuSalir});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Size = new System.Drawing.Size(900, 26);
            //
            // mnuEmpleados
            //
            this.mnuEmpleados.ForeColor = System.Drawing.Color.White;
            this.mnuEmpleados.Text = "Empleados";
            this.mnuEmpleados.Click += new System.EventHandler(this.mnuEmpleados_Click);
            //
            // mnuAsistencia
            //
            this.mnuAsistencia.ForeColor = System.Drawing.Color.White;
            this.mnuAsistencia.Text = "Registro de Asistencia";
            this.mnuAsistencia.Click += new System.EventHandler(this.mnuAsistencia_Click);
            //
            // mnuReportes
            //
            this.mnuReportes.ForeColor = System.Drawing.Color.White;
            this.mnuReportes.Text = "Reportes";
            this.mnuReportes.Click += new System.EventHandler(this.mnuReportes_Click);
            //
            // mnuUsuarios
            //
            this.mnuUsuarios.ForeColor = System.Drawing.Color.White;
            this.mnuUsuarios.Text = "Usuarios";
            this.mnuUsuarios.Click += new System.EventHandler(this.mnuUsuarios_Click);
            //
            // mnuSalir
            //
            this.mnuSalir.ForeColor = System.Drawing.Color.White;
            this.mnuSalir.Text = "Salir";
            this.mnuSalir.Click += new System.EventHandler(this.mnuSalir_Click);
            //
            // pnlTitulo
            //
            this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.pnlTitulo.Location = new System.Drawing.Point(0, 26);
            this.pnlTitulo.Size = new System.Drawing.Size(900, 70);
            this.pnlTitulo.Controls.Add(this.lblBienvenida);
            //
            // lblBienvenida
            //
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.White;
            this.lblBienvenida.Location = new System.Drawing.Point(25, 18);
            this.lblBienvenida.Size = new System.Drawing.Size(700, 35);
            //
            // FrmPrincipal
            //
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.pnlTitulo);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BuildTrack Solution - Sistema de Asistencia QR";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.pnlTitulo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }

    // Colores personalizados para que el menu combine con el resto del diseño
    internal class MenuColorTable : System.Windows.Forms.ProfessionalColorTable
    {
        public override System.Drawing.Color MenuItemSelected => System.Drawing.Color.FromArgb(52, 152, 219);
        public override System.Drawing.Color MenuItemSelectedGradientBegin => System.Drawing.Color.FromArgb(52, 152, 219);
        public override System.Drawing.Color MenuItemSelectedGradientEnd => System.Drawing.Color.FromArgb(52, 152, 219);
        public override System.Drawing.Color MenuItemPressedGradientBegin => System.Drawing.Color.FromArgb(30, 100, 150);
        public override System.Drawing.Color MenuItemPressedGradientEnd => System.Drawing.Color.FromArgb(30, 100, 150);
        public override System.Drawing.Color ToolStripDropDownBackground => System.Drawing.Color.FromArgb(41, 65, 92);
        public override System.Drawing.Color ImageMarginGradientBegin => System.Drawing.Color.FromArgb(41, 65, 92);
        public override System.Drawing.Color ImageMarginGradientMiddle => System.Drawing.Color.FromArgb(41, 65, 92);
        public override System.Drawing.Color ImageMarginGradientEnd => System.Drawing.Color.FromArgb(41, 65, 92);
    }
}
