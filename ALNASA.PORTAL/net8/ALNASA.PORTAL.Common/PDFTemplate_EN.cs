using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PdfSharp;
using PdfSharp.Pdf;
using PdfSharp.Drawing;
using PdfSharp.Drawing.Layout;
using System.Drawing;
using System.Data;

namespace ALNASA.PORTAL.Common
{
    public class PDFTemplate_EN
    {
        protected double noOfPointsPerLetterWidth = 5.56f;
        protected double noOfPointsPerLetterHeight = 13;
        protected double noOfPointsPerLetterWidth_10 = 5.56f;
        protected double noOfPointsPerLetterWidth_9 = 5f;
        protected double noOfPointsPerLetterWidth_8 = 4.35f;
        protected int headerHeight = 60;
        protected int footerHeight = 40;
        protected PageFormat _pageFormat = PageFormat.Potrait;
        public enum PageFormat
        {
            Potrait, Landscape
        };
        
        public PDFTemplate_EN() {
            //iTextSharp.text.pdf.ArabicLigaturizer a = new iTextSharp.text.pdf.ArabicLigaturizer();

        }
        public void GeneratePDF(string filePath,string pdfTitle,PageFormat pageFormat, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3, List<PDFColumn> pdfColumns,DataTable oDt, string lFooterText, string cFooterText)
        {
            PdfDocument pdf = new PdfDocument();
            pdf.Info.Title = pdfTitle;
            PdfPage pdfPage = pdf.AddPage();
            pdfPage.Size = PageSize.A4;
            _pageFormat = pageFormat;
            if (pageFormat == PageFormat.Potrait)
            {
                pdfPage.Orientation = PageOrientation.Portrait;
            }
            else {
                pdfPage.Orientation = PageOrientation.Landscape;
            }
            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);
            PageDataTable(pdf, xGraphics,pdfColumns, oDt, ref listGraphics);
            int pageNumber = 1;
            foreach (XGraphics oGraphics in listGraphics)
            {
                PageHeader(oGraphics, logoPath,cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                PageFooter(oGraphics,lFooterText, cFooterText, "Page " + pageNumber +"/"+ listGraphics.Count, "");
                pageNumber += 1;
            }
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }
        protected void PageHeader(XGraphics oGraphics, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3)
        {
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_cHeader1 = new XFont("Consolas", 15, XFontStyleEx.Bold);
            XFont font_cHeader2 = new XFont("Consolas", 12, XFontStyleEx.Regular);
            XFont font_rHeader = new XFont("Consolas", 12, XFontStyleEx.Regular);

            //header Left content
            XRect lHeaderRect = new XRect(0, 0, 140, 60);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            XImage companyLogo = ReportImages.FromFile(logoPath);
            oGraphics.DrawImage(companyLogo, 2, 2, 136, 56);


            //header center content
            XRect cHeaderRect1 = new XRect(140, 0, (oGraphics.PdfPage.Width.Point - 140 * 2), 30);
            //oGraphics.DrawRectangle(XBrushes.Green, cHeaderRect1);
            oGraphics.DrawString(cHeaderText1, font_cHeader1, brush, cHeaderRect1, format);
            XRect cHeaderRect2 = new XRect(140, 30, (oGraphics.PdfPage.Width.Point - 140 * 2), 30);
            //oGraphics.DrawRectangle(XBrushes.Yellow, cHeaderRect2);
            oGraphics.DrawString(cHeaderText2, font_cHeader2, brush, cHeaderRect2, format);

            //header rightcontent
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Near;
            XRect rHeaderRect1 = new XRect((oGraphics.PdfPage.Width.Point - 140), 0, 140, 20);
            //oGraphics.DrawRectangle(XBrushes.Red, rHeaderRect1);
            oGraphics.DrawString(rHeaderText1, font_rHeader, brush, rHeaderRect1, format);
            XRect rHeaderRect2 = new XRect((oGraphics.PdfPage.Width.Point - 140), 20, 140, 20);
            //oGraphics.DrawRectangle(XBrushes.Yellow, rHeaderRect2);
            oGraphics.DrawString(rHeaderText2, font_rHeader, brush, rHeaderRect2, format);
            XRect rHeaderRect3 = new XRect((oGraphics.PdfPage.Width.Point - 140), 40, 140, 20);
            //oGraphics.DrawRectangle(XBrushes.Blue, rHeaderRect3);
            oGraphics.DrawString(rHeaderText3, font_rHeader, brush, rHeaderRect3, format);

            //bottom border line
            XPen pen = new XPen(XColors.Black, 2);
            pen.Width = 7.3;
            pen.DashStyle = XDashStyle.Dot;
            oGraphics.DrawLine(pen, 0, 60, oGraphics.PdfPage.Width.Point, 60);
        }

        protected void PageFooter(XGraphics oGraphics, string lFooterText, string cFooterText, string rFooterText1, string rFooterText2)
        {
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_lFooter = new XFont("Consolas", 8, XFontStyleEx.Regular);
            XFont font_cFooter = new XFont("Consolas", 8, XFontStyleEx.Regular);
            XFont font_rFooter1 = new XFont("Consolas", 8, XFontStyleEx.Regular);
            XFont font_rFooter2 = new XFont("Consolas", 8, XFontStyleEx.Regular);

            XPen pen = new XPen(XColors.Black, 2);
            oGraphics.DrawLine(pen, 0, (oGraphics.PdfPage.Height.Point - 42), oGraphics.PdfPage.Width.Point, (oGraphics.PdfPage.Height.Point - 42));

            XRect lFooterRect = new XRect(0, (oGraphics.PdfPage.Height.Point - 40), 120, 40);
            //oGraphics.DrawRectangle(XBrushes.Green, lFooterRect);
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Near;
            oGraphics.DrawString(lFooterText, font_lFooter, brush, lFooterRect, format);

            XRect cFooterRect1 = new XRect(120, (oGraphics.PdfPage.Height.Point - 40), (oGraphics.PdfPage.Width.Point - 120 * 2), 13);
            XRect cFooterRect2 = new XRect(120, (oGraphics.PdfPage.Height.Point - 40 + 13), (oGraphics.PdfPage.Width.Point - 120 * 2), 13);
            XRect cFooterRect3 = new XRect(120, (oGraphics.PdfPage.Height.Point - 40 + 13 + 13), (oGraphics.PdfPage.Width.Point - 120 * 2), 14);
            //oGraphics.DrawRectangle(XBrushes.Black, cFooterRect1);
            string cFooterText1 = "";
            string cFooterText2 = "";

            if (cFooterText.Length < ((oGraphics.PdfPage.Width.Point - 120 * 2) / noOfPointsPerLetterWidth_8))
            {
                cFooterText1 = cFooterText;
                oGraphics.DrawString(cFooterText1, font_cFooter, brush, cFooterRect1, format);
            }
            else if (cFooterText.Length > ((oGraphics.PdfPage.Width.Point - 120 * 2) / noOfPointsPerLetterWidth_8) && cFooterText.Length < (((oGraphics.PdfPage.Width.Point - 120 * 2) / noOfPointsPerLetterWidth_8) * 2))
            {
                string[] footerWords = cFooterText.Split(' ');
                cFooterText1 = "";
                cFooterText2 = "";
                foreach (string word in footerWords)
                {
                    if (cFooterText1.Length < ((oGraphics.PdfPage.Width.Point - 120 * 2) / noOfPointsPerLetterWidth_8))
                    {
                        cFooterText1 += word + " ";
                    }
                    else
                    {
                        cFooterText2 += word + " ";
                    }
                }
                oGraphics.DrawString(cFooterText1, font_cFooter, brush, cFooterRect1, format);
                oGraphics.DrawString(cFooterText2, font_cFooter, brush, cFooterRect2, format);
            }
            else
            {
                string[] footerWords = cFooterText.Split(' ');
                cFooterText1 = "";
                cFooterText2 = "";
                string cFooterText3 = "";
                foreach (string word in footerWords)
                {
                    if (cFooterText1.Length < ((oGraphics.PdfPage.Width.Point - 120 * 2) / noOfPointsPerLetterWidth_8))
                    {
                        cFooterText1 += word + " ";
                    }
                    else if (cFooterText2.Length < ((oGraphics.PdfPage.Width.Point - 120 * 2) / noOfPointsPerLetterWidth_8))
                    {
                        cFooterText2 += word + " ";
                    }
                    else
                    {
                        cFooterText3 += word + " ";
                    }
                }
                oGraphics.DrawString(cFooterText1, font_cFooter, brush, cFooterRect1, format);
                oGraphics.DrawString(cFooterText2, font_cFooter, brush, cFooterRect2, format);
                oGraphics.DrawString(cFooterText3, font_cFooter, brush, cFooterRect3, format);
            }


            XRect rFooterRect1 = new XRect((oGraphics.PdfPage.Width.Point - 120), (oGraphics.PdfPage.Height.Point - 40), 120, 20);
            //oGraphics.DrawRectangle(XBrushes.Red, rFooterRect1);
            oGraphics.DrawString(rFooterText1, font_rFooter1, brush, rFooterRect1, format);

            XRect rFooterRect2 = new XRect((oGraphics.PdfPage.Width.Point - 120), (oGraphics.PdfPage.Height.Point - 40 + 20), 120, 20);
            //oGraphics.DrawRectangle(XBrushes.Blue, rFooterRect2);
            oGraphics.DrawString(rFooterText2, font_rFooter2, brush, rFooterRect2, format);
        }

        public void PageDataTable(PdfDocument pdf, XGraphics oGraphics, List<PDFColumn> pdfColumns, DataTable oDt, ref List<XGraphics> listGraphics)
        {
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            XPdfFontOptions options = new XPdfFontOptions(PdfFontEncoding.Unicode);
            XFont font_header = new XFont("Times New Roman", 9, XFontStyleEx.Bold, options);
            XFont font_row = new XFont("Consolas", 8, XFontStyleEx.Regular);

            List<XRect> columnRects = new List<XRect>();
            int padding = 2;
            double xPoint = 0;
            double yPoint = headerHeight + 10;
            double rowHeight = 14;
            XPen pen = new XPen(XColors.Black, 0.5f);
            //pen.Overprint = false;
            int iCounter = 0;
            int noOfLinesInRow = 1;
            int tableWidth = 0;

            foreach (PDFColumn column in pdfColumns)
            {
                tableWidth += column.Width;
            }

            var headerRect = new XRect(xPoint, yPoint, tableWidth, 14);
            oGraphics.DrawRectangle(new XSolidBrush(XColor.FromArgb(255, 235, 235, 235)), headerRect);
            
            foreach (PDFColumn column in pdfColumns)
            {
                var rect = new XRect(xPoint, yPoint, column.Width, 14);
                xPoint += column.Width;
                column.Rect = rect;

                oGraphics.DrawRectangle(pen, rect);
                oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                
                iCounter += 1;
            }
            

            xPoint = 0;
            yPoint += rowHeight;
            iCounter = 0;


            foreach (DataRow oDr in oDt.Rows)
            {
                xPoint = 0;
                iCounter = 0;
                noOfLinesInRow = GetNoOfLinesInRow(pdfColumns, oDr, 8);
                if (yPoint + (noOfLinesInRow * pdfColumns[0].Height * 0.8f) > oGraphics.PdfPage.Height - footerHeight - 5)
                {
                    PdfPage pdfPage = pdf.AddPage();
                    if (_pageFormat == PageFormat.Potrait)
                    {
                        pdfPage.Orientation = PageOrientation.Portrait;
                    }
                    else
                    {
                        pdfPage.Orientation = PageOrientation.Landscape;
                    }
                    XGraphics oGraphicsN = XGraphics.FromPdfPage(pdfPage);
                    listGraphics.Add(oGraphicsN);
                    oGraphics = oGraphicsN;

                    xPoint = 0;
                    yPoint = headerHeight + 10;
                    headerRect = new XRect(xPoint, yPoint, tableWidth, 14);
                    oGraphics.DrawRectangle(new XSolidBrush(XColor.FromArgb(255, 235, 235, 235)), headerRect);
                    foreach (PDFColumn column in pdfColumns)
                    {
                        var rect = new XRect(xPoint, yPoint, column.Width, 14);
                        xPoint += column.Width;
                        column.Rect = rect;

                        oGraphics.DrawRectangle(pen, rect);
                        oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                        iCounter += 1;
                    }
                    txtfrmt = new XTextFormatter(oGraphics);
                    xPoint = 0;
                    yPoint += 14;
                    iCounter = 0;
                }
                foreach (PDFColumn column in pdfColumns)
                {
                    var rect = column.Rect;
                    rect.Y = yPoint;
                    rect.Height = noOfLinesInRow * column.Height * .8f;
                    var rectText = column.Rect;
                    rectText.Y = yPoint + padding;
                    rectText.X += padding;
                    rectText.Width -= padding * 2;
                    rectText.Height = noOfLinesInRow * column.Height;
                    oGraphics.DrawRectangle(pen, rect);
                    txtfrmt.DrawString(oDr[iCounter].ToString(), font_row, XBrushes.Black, rectText, XStringFormats.TopLeft);
                    iCounter += 1;
                    rowHeight = noOfLinesInRow * column.Height * 0.8f;
                }
                yPoint += rowHeight;
            }
        }

        public int GetNoOfLinesInRow(List<PDFColumn> pdfColumns, DataRow oDr, int fontSize)
        {
            double widthPerLetter = 10;
            int counter = 0;
            int noOfLines = 1;

            switch (fontSize)
            {
                case 8:
                    widthPerLetter = noOfPointsPerLetterWidth_8;
                    break;
                case 9:
                    widthPerLetter = noOfPointsPerLetterWidth_9;
                    break;
                case 10:
                    widthPerLetter = noOfPointsPerLetterWidth_10;
                    break;
                default:
                    widthPerLetter = 5;
                    break;
            }


            foreach (PDFColumn column in pdfColumns)
            {
                string strText = oDr[counter].ToString();
                int noOfLetterPercolumn = Convert.ToInt32((column.Width - (column.Padding * 2)) / widthPerLetter);
                string lineText = "";
                int cNoOfLines = 1;
                if (strText.Length > noOfLetterPercolumn)
                {
                    foreach (string strWord in strText.Split(' '))
                    {
                        if ((lineText + " " + strWord).Length < noOfLetterPercolumn)
                        {
                            lineText += " " + strWord;
                            lineText.TrimStart(' ');
                        }
                        else
                        {
                            lineText = strWord;
                            cNoOfLines += 1;
                        }
                    }
                }
                if (cNoOfLines > noOfLines) noOfLines = cNoOfLines;
                counter += 1;
            }
            return noOfLines;
        }
    }
}
