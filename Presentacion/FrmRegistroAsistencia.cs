using System;
using System.Drawing;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using CapaLogica;

namespace Presentacion
{
    public partial class FrmRegistroAsistencia : Form
    {
        private readonly AsistenciaLogica asistenciaLogica = new AsistenciaLogica();
        private readonly QRLogica qrLogica = new QRLogica();

        private FilterInfoCollection dispositivosVideo;
        private VideoCaptureDevice camara;
        private Bitmap frameActual;
        private string ultimoCodigoLeido = "";
        private DateTime ultimaLectura = DateTime.MinValue;

        public FrmRegistroAsistencia()
        {
            InitializeComponent();
        }

        private void btnIniciarCamara_Click(object sender, EventArgs e)
        {
            try
            {
                dispositivosVideo = new FilterInfoCollection(FilterCategory.VideoInputDevice);
                if (dispositivosVideo.Count == 0)
                {
                    MessageBox.Show("No se detecto ninguna camara conectada.");
                    return;
                }

                camara = new VideoCaptureDevice(dispositivosVideo[0].MonikerString);
                camara.NewFrame += Camara_NewFrame;
                camara.Start();
                timerEscaneo.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar la camara: " + ex.Message);
            }
        }

        private void Camara_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            var frame = (Bitmap)eventArgs.Frame.Clone();

            if (picCamara.InvokeRequired)
            {
                picCamara.Invoke(new Action(() =>
                {
                    picCamara.Image?.Dispose();
                    picCamara.Image = (Bitmap)frame.Clone();
                }));
            }

            frameActual?.Dispose();
            frameActual = frame;
        }

        // Cada cierto intervalo se intenta decodificar el frame actual de la camara
        private void timerEscaneo_Tick(object sender, EventArgs e)
        {
            if (frameActual == null) return;

            string codigo = null;
            try
            {
                codigo = qrLogica.LeerQR(frameActual);
            }
            catch
            {
                // Si el frame no contiene un QR legible, simplemente se ignora e intenta en el siguiente tick
            }

            if (!string.IsNullOrEmpty(codigo))
            {
                // Evita procesar el mismo QR varias veces seguidas en pocos segundos
                if (codigo != ultimoCodigoLeido || (DateTime.Now - ultimaLectura).TotalSeconds > 5)
                {
                    ultimoCodigoLeido = codigo;
                    ultimaLectura = DateTime.Now;
                    ProcesarCodigo(codigo);
                }
            }
        }

        private void ProcesarCodigo(string codigo)
        {
            try
            {
                string mensaje = asistenciaLogica.ProcesarLecturaQR(codigo);
                lblResultado.ForeColor = mensaje.Contains("no reconocido") ? Color.Red : Color.DarkGreen;
                lblResultado.Text = mensaje;
            }
            catch (Exception ex)
            {
                lblResultado.ForeColor = Color.Red;
                lblResultado.Text = "Error al registrar asistencia: " + ex.Message;
            }
        }

        private void btnCargarImagenQR_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Imagenes|*.png;*.jpg;*.jpeg;*.bmp" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (var imagen = new Bitmap(ofd.FileName))
                    {
                        string codigo = qrLogica.LeerQR(imagen);
                        if (string.IsNullOrEmpty(codigo))
                        {
                            MessageBox.Show("No se pudo leer ningun codigo QR en la imagen seleccionada.");
                        }
                        else
                        {
                            ProcesarCodigo(codigo);
                        }
                    }
                }
            }
        }

        private void DetenerCamara()
        {
            timerEscaneo.Stop();
            if (camara != null && camara.IsRunning)
            {
                camara.SignalToStop();
                camara.WaitForStop();
            }
        }

        private void btnDetenerCamara_Click(object sender, EventArgs e)
        {
            DetenerCamara();
        }

        private void FrmRegistroAsistencia_FormClosing(object sender, FormClosingEventArgs e)
        {
            DetenerCamara();
        }
    }
}
