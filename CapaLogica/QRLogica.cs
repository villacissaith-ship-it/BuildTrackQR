using System.Drawing;
using System.IO;
using QRCoder;
using ZXing;
using ZXing.Common;
using ZXing.Windows.Compatibility;

namespace CapaLogica
{
    public class QRLogica
    {
        /// <summary>
        /// Genera una imagen QR (Bitmap) a partir de un texto (el CodigoQR del empleado).
        /// Requiere el paquete NuGet "QRCoder".
        /// </summary>
        public Bitmap GenerarQR(string contenido)
        {
            using (var generador = new QRCodeGenerator())
            {
                QRCodeData datosQR = generador.CreateQrCode(contenido, QRCodeGenerator.ECCLevel.Q);
                using (var qrCode = new QRCode(datosQR))
                {
                    return qrCode.GetGraphic(20); // 20 = tamano de cada modulo en pixeles
                }
            }
        }

        /// <summary>
        /// Guarda el QR generado como archivo PNG en la ruta indicada.
        /// </summary>
        public void GuardarQRComoImagen(string contenido, string rutaArchivo)
        {
            using (Bitmap qr = GenerarQR(contenido))
            {
                qr.Save(rutaArchivo, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        /// <summary>
        /// Decodifica un codigo QR a partir de un Bitmap (por ejemplo, un frame
        /// capturado de la camara web). Requiere el paquete NuGet "ZXing.Net".
        /// Retorna null si no se encontro ningun codigo QR en la imagen.
        /// </summary>
        public string LeerQR(Bitmap imagen)
        {
            var lector = new ZXing.Windows.Compatibility.BarcodeReader
            {
                AutoRotate = true,
                Options = new DecodingOptions
                {
                    PossibleFormats = new[] { BarcodeFormat.QR_CODE },
                    TryHarder = true
                }
            };

            Result resultado = lector.Decode(imagen);
            return resultado?.Text;
        }
    }
}
