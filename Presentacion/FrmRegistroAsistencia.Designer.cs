namespace Presentacion
{
    partial class FrmRegistroAsistencia
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.PictureBox picCamara;
        private System.Windows.Forms.Button btnIniciarCamara;
        private System.Windows.Forms.Button btnDetenerCamara;
        private System.Windows.Forms.Button btnCargarImagenQR;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.Timer timerEscaneo;
        private System.Windows.Forms.Panel pnlTitulo;
        private System.Windows.Forms.Label lblTitulo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.picCamara = new System.Windows.Forms.PictureBox();
            this.btnIniciarCamara = new System.Windows.Forms.Button();
            this.btnDetenerCamara = new System.Windows.Forms.Button();
            this.btnCargarImagenQR = new System.Windows.Forms.Button();
            this.lblResultado = new System.Windows.Forms.Label();
            this.timerEscaneo = new System.Windows.Forms.Timer(this.components);
            this.pnlTitulo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picCamara)).BeginInit();
            this.pnlTitulo.SuspendLayout();
            this.SuspendLayout();
            //
            // picCamara
            //
            this.picCamara.BackColor = System.Drawing.Color.Black;
            this.picCamara.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCamara.Location = new System.Drawing.Point(20, 70);
            this.picCamara.Size = new System.Drawing.Size(480, 360);
            this.picCamara.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            //
            // btnIniciarCamara
            //
            this.btnIniciarCamara.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnIniciarCamara.ForeColor = System.Drawing.Color.White;
            this.btnIniciarCamara.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIniciarCamara.FlatAppearance.BorderSize = 0;
            this.btnIniciarCamara.Location = new System.Drawing.Point(20, 445);
            this.btnIniciarCamara.Size = new System.Drawing.Size(150, 32);
            this.btnIniciarCamara.Text = "Iniciar camara";
            this.btnIniciarCamara.Click += new System.EventHandler(this.btnIniciarCamara_Click);
            //
            // btnDetenerCamara
            //
            this.btnDetenerCamara.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnDetenerCamara.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetenerCamara.FlatAppearance.BorderSize = 0;
            this.btnDetenerCamara.Location = new System.Drawing.Point(180, 445);
            this.btnDetenerCamara.Size = new System.Drawing.Size(150, 32);
            this.btnDetenerCamara.Text = "Detener camara";
            this.btnDetenerCamara.Click += new System.EventHandler(this.btnDetenerCamara_Click);
            //
            // btnCargarImagenQR
            //
            this.btnCargarImagenQR.BackColor = System.Drawing.Color.FromArgb(230, 230, 230);
            this.btnCargarImagenQR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCargarImagenQR.FlatAppearance.BorderSize = 0;
            this.btnCargarImagenQR.Location = new System.Drawing.Point(340, 445);
            this.btnCargarImagenQR.Size = new System.Drawing.Size(160, 32);
            this.btnCargarImagenQR.Text = "Cargar imagen QR";
            this.btnCargarImagenQR.Click += new System.EventHandler(this.btnCargarImagenQR_Click);
            //
            // lblResultado
            //
            this.lblResultado.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblResultado.Location = new System.Drawing.Point(20, 490);
            this.lblResultado.Size = new System.Drawing.Size(480, 60);
            this.lblResultado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // timerEscaneo
            //
            this.timerEscaneo.Interval = 700;
            this.timerEscaneo.Tick += new System.EventHandler(this.timerEscaneo_Tick);
            //
            // pnlTitulo
            //
            this.pnlTitulo.BackColor = System.Drawing.Color.FromArgb(41, 65, 92);
            this.pnlTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitulo.Size = new System.Drawing.Size(520, 50);
            this.pnlTitulo.Controls.Add(this.lblTitulo);
            //
            // lblTitulo
            //
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.Size = new System.Drawing.Size(400, 28);
            this.lblTitulo.Text = "Registro de Asistencia - Lectura de QR";
            //
            // FrmRegistroAsistencia
            //
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(520, 560);
            this.Controls.Add(this.picCamara);
            this.Controls.Add(this.btnIniciarCamara);
            this.Controls.Add(this.btnDetenerCamara);
            this.Controls.Add(this.btnCargarImagenQR);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.pnlTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Registro de Asistencia - Lectura de QR";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmRegistroAsistencia_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.picCamara)).EndInit();
            this.pnlTitulo.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
