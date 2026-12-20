using System;
using System.Linq;
using System.Text;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace ALNASA.PORTAL.Common
{
    public static class ArabicText
    {
        public static string Process(string text)
        {
            if (string.IsNullOrEmpty(text) || !text.Any(c => c >= '\u0600' && c <= '\u06ff')) return text;
            var bidi = new BidiLine();
            bidi.AddChunk(new PdfChunk(new Chunk(text), null));
            var output = new StringBuilder();
            PdfLine line;
            while ((line = bidi.ProcessLine(0, float.MaxValue, Element.ALIGN_LEFT, PdfWriter.RUN_DIRECTION_RTL, 0)) != null)
            {
                if (output.Length > 0) output.Append('\n');
                output.Append(line.ToString());
            }
            return output.ToString();
        }
    }
}
