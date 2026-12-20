using System;
using System.IO;
using PdfSharp.Drawing;
using SkiaSharp;

namespace ALNASA.PORTAL.Common
{
    public static class ReportImages
    {
        public static XImage FromFile(string path) => FromBytes(File.ReadAllBytes(path));

        public static XImage FromDataUri(string dataUri)
        {
            int comma = dataUri.IndexOf(',');
            if (comma < 0) throw new FormatException("Expected a base64 image data URI.");
            return FromBytes(Convert.FromBase64String(dataUri.Substring(comma + 1)));
        }

        private static XImage FromBytes(byte[] bytes)
        {
            // Core PDFsharp does not decode every indexed PNG emitted by legacy QR/image tools.
            using var bitmap = SKBitmap.Decode(bytes) ?? throw new InvalidDataException("Report image could not be decoded.");
            using var image = SKImage.FromBitmap(bitmap);
            using var png = image.Encode(SKEncodedImageFormat.Png, 100);
            return XImage.FromStream(new MemoryStream(png.ToArray()));
        }
    }
}
