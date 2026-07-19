namespace Presentacion
{
    partial class FrmEmpleados
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.TextBox txtNombres;
        private System.Windows.Forms.TextBox txtApellidos;
        private System.Windows.Forms.TextBox txtCargo;
        private System.Windows.Forms.Label lblCedula;
        private System.Windows.Forms.Label lblNombres;
        private System.Windows.Forms.Label lblApellidos;
        private System.Windows.Forms.Label lblCargo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnGenerarQR;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.DataGridView dgvEmpleados;
        private System.Windows.Forms.PictureBox picQR;
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.txtNombres = new System.Windows.Forms.TextBox();
            this.txtApellidos = new System.Windows.Forms.TextBox();
            this.txtCargo = new System.Windows.Forms.TextBox();
            this.lblCedula = new System.Windows.Forms.Label();
            this.lblNombres = new System.Windows.Forms.Label();
            this.lblApellidos = new System.Windows.Forms.Label();
            this.lblCargo = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnGenerarQR = new System.Windows.Forms.Button();
            this.btnNuevo = new System.Windows.Forms.Button();
            this.dgvEmpleados = new System.Windows.Forms.DataGridView();
            this.picQR = new System.Windows.Forms.PictureBox();
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).BeginInit();
            this.pnlTitulo.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlTitulo
            //
            this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(41, 65, 92);
            this.pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitulo.Size = new System.Drawing.Size(820, 50);
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            //
            // lblTitulo
            //
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 10);
            this.lblTitulo.Size = new System.Drawing.Size(400, 30);
            this.lblTitulo.Text = "Gestion de Empleados";
            //
            // Etiquetas y campos
            //
            this.lblCedula.Location = new System.Drawing.Point(20, 65);
            this.lblCedula.Size = new System.Drawing.Size(80, 23);
            this.lblCedula.Text = "Cedula:";
            this.txtCedula.Location = new System.Drawing.Point(110, 62);
            this.txtCedula.Size = new System.Drawing.Size(150, 23);

            this.lblNombres.Location = new System.Drawing.Point(280, 65);
            this.lblNombres.Size = new System.Drawing.Size(80, 23);
            this.lblNombres.Text = "Nombres:";
            this.txtNombres.Location = new System.Drawing.Point(370, 62);
            this.txtNombres.Size = new System.Drawing.Size(180, 23);

            this.lblApellidos.Location = new System.Drawing.Point(20, 100);
            this.lblApellidos.Size = new System.Drawing.Size(80, 23);
            this.lblApellidos.Text = "Apellidos:";
            this.txtApellidos.Location = new System.Drawing.Point(110, 97);
            this.txtApellidos.Size = new System.Drawing.Size(150, 23);

            this.lblCargo.Location = new System.Drawing.Point(280, 100);
            this.lblCargo.Size = new System.Drawing.Size(80, 23);
            this.lblCargo.Text = "Cargo:";
            this.txtCargo.Location = new System.Drawing.Point(370, 97);
            this.txtCargo.Size = new System.Drawing.Size(180, 23);
            //
            // Botones
            //
            this.btnNuevo.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnNuevo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.Location = new System.Drawing.Point(20, 140);
            this.btnNuevo.Size = new System.Drawing.Size(100, 30);
            this.btnNuevo.Text = "Nuevo";
            this.btnNuevo.Click += new System.EventHandler(this.btnNuevo_Click);

            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.Location = new System.Drawing.Point(130, 140);
            this.btnGuardar.Size = new System.Drawing.Size(100, 30);
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.Location = new System.Drawing.Point(240, 140);
            this.btnEliminar.Size = new System.Drawing.Size(100, 30);
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);

            this.btnGenerarQR.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnGenerarQR.ForeColor = System.Drawing.Color.White;
            this.btnGenerarQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerarQR.FlatAppearance.BorderSize = 0;
            this.btnGenerarQR.Location = new System.Drawing.Point(350, 140);
            this.btnGenerarQR.Size = new System.Drawing.Size(150, 30);
            this.btnGenerarQR.Text = "Generar / Ver QR";
            this.btnGenerarQR.Click += new System.EventHandler(this.btnGenerarQR_Click);
            //
            // dgvEmpleados
            //
            this.dgvEmpleados.Location = new System.Drawing.Point(20, 185);
            this.dgvEmpleados.Size = new System.Drawing.Size(560, 300);
            this.dgvEmpleados.AllowUserToAddRows = false;
            this.dgvEmpleados.ReadOnly = true;
            this.dgvEmpleados.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmpleados.MultiSelect = false;
            this.dgvEmpleados.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmpleados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEmpleados.SelectionChanged += new System.EventHandler(this.dgvEmpleados_SelectionChanged);
            //
            // picQR
            //
            this.picQR.Location = new System.Drawing.Point(600, 185);
            this.picQR.Size = new System.Drawing.Size(200, 200);
            this.picQR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picQR.BackColor = System.Drawing.Color.White;
            this.picQR.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            //
            // FrmEmpleados
            //
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(820, 505);
            this.Controls.Add(this.lblCedula);
            this.Controls.Add(this.txtCedula);
            this.Controls.Add(this.lblNombres);
            this.Controls.Add(this.txtNombres);
            this.Controls.Add(this.lblApellidos);
            this.Controls.Add(this.txtApellidos);
            this.Controls.Add(this.lblCargo);
            this.Controls.Add(this.txtCargo);
            this.Controls.Add(this.btnNuevo);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnGenerarQR);
            this.Controls.Add(this.dgvEmpleados);
            this.Controls.Add(this.picQR);
            this.Controls.Add(this.pnlTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion de Empleados";
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmpleados)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picQR)).EndInit();
            this.pnlTitulo.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
