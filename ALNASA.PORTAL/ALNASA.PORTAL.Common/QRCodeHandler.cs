using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QRCoder;

namespace ALNASA.PORTAL.Common
{
    public class QRCodeHandler
    {
        public static string GetQRCode(string fullURL)
        {


            string QRCodeDataString = string.Empty;
            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(fullURL, QRCodeGenerator.ECCLevel.Q);
            Base64QRCode qrCode = new Base64QRCode(qrCodeData);


            string qrCodeImageAsBase64 = qrCode.GetGraphic(20);

            QRCodeDataString = "data:image/png;base64," + qrCodeImageAsBase64;

            return QRCodeDataString;
        }
    }
}
