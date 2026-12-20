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
using PdfSharp.Fonts;
using System.IO;
using System.Text.RegularExpressions;


namespace ALNASA.PORTAL.Common
{
    public class PDFGenerator
    {
        protected double noOfPointsPerLetterWidth = 5.56f;
        protected double noOfPointsPerLetterHeight = 13;
        protected double noOfPointsPerLetterWidth_10 = 5.56f;
        protected double noOfPointsPerLetterWidth_9 = 5f;
        protected double noOfPointsPerLetterWidth_8 = 4.35f;
        protected int headerHeight = 90;
        protected int footerHeight = 40;

        protected PageFormat _pageFormat = PageFormat.Potrait;
        protected Language _language = Language.English;
        
        //private string _fontFamily = "DotunChe";
        private string _fontFamily = "Arial Unicode";
        private XColor _fillColor = XColor.FromArgb(255, 235, 235, 235);
        private XColor _fillColorLightGray = XColor.FromArgb(255, 255, 255);

        private XColor _borderColor = XColors.Black;
        private XColor _borderColorLightGray = XColors.LightGray;
        private double _borderWidth = .6;
        private XPdfFontOptions options = new XPdfFontOptions(PdfFontEncoding.Unicode);
        private XFont _fontTableHeader;
        private XFont _fontTableRow;
        private XBrush _ColorTableHeader = XBrushes.Black;
        private XBrush _ColorTableRow = XBrushes.Black;
        private XBrush _ColorTableHeaderLightGray = XBrushes.LightGray;
        private XBrush _ColorTableRowLightGray = XBrushes.LightGray;
        XSolidBrush bgColor = new XSolidBrush(XColor.FromArgb(255, 235, 235, 235));
        XSolidBrush bgColorWT = new XSolidBrush(XColor.FromArgb(255, 255, 255));
        double pagePointX = 0;
        double pagePointY = 0;
        int _fontSize = 8;
        Boolean _multiRow = false;

        public enum PageFormat
        {
            Potrait, Landscape
        };

        public enum Language
        {
            English, Arabic
        };

        public enum VoucherType
        {
            Payment, Receipt, Journal
        };

        public bool HeaderRightText3RedColor { get; set; }

        public bool HasSignature { get; set; }
        public string SignatoryName { get; set; }

        public PDFGenerator(Language lang)
        {

            _language = lang;
            if (_language == Language.English)
            {
                _fontSize = 8;
                _fontFamily = "DotunChe";
                _fontTableHeader = new XFont(_fontFamily, _fontSize, XFontStyleEx.Bold);
                _fontTableRow = new XFont(_fontFamily, _fontSize, XFontStyleEx.Regular);
            }
            else
            {
                _fontFamily = "Arial";
                //_fontFamily = "Arial Unicode MS";
                //_fontFamily = "Andalus";//not good
                //_fontFamily = "Arabic Typesetting";//not good
                //_fontFamily = "Microsoft Uighur";//issue in opening the pdf after download
                //_fontFamily = "Simplified Arabic";//some char's showing as boxes
                //_fontFamily = "Traditional Arabic";ok but little small
                _fontSize = 10;
                _fontTableHeader = new XFont(_fontFamily, _fontSize, XFontStyleEx.Bold, options);
                _fontTableRow = new XFont(_fontFamily, _fontSize, XFontStyleEx.Regular, options);
                noOfPointsPerLetterWidth_8 = 5.05f;
            }

            _fillColor = XColor.FromArgb(255, 183, 221, 232);
            bgColor = new XSolidBrush(XColor.FromArgb(255, 183, 221, 232));
            HeaderRightText3RedColor = false;
            //iTextSharp.text.pdf.ArabicLigaturizer a = new iTextSharp.text.pdf.ArabicLigaturizer();
            HasSignature = false;
        }

        public void ChangeFontSize(int fontSize)
        {
            _fontSize = fontSize;
        }

        public void ChangeBorderColor(XColor color)
        {
            _borderColor = color;
        }

        public List<Notes> Notes { get; set; }

        public void GeneratePDF(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3, List<TableRow> tableRows, List<InfoRow> infoRows, string lFooterText, string cFooterText, int emptyRowsCount, bool showNotes = false, bool showSummary = false, bool multiRow = false, bool IsDetailedInvoice = false, bool IsSupplierInvoice = false)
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }
            //for customer sizes
            //PageSize[] pageSizes = (PageSize[])Enum.GetValues(typeof(PageSize));
            //XSize size = PageSizeConverter.ToSize(PdfSharp.PageSize.A3);
            //if (pdfPage.Orientation == PageOrientation.Landscape)
            //{
            //    pdfPage.Width = size.Height;
            //    pdfPage.Height = size.Width;
            //}
            //else
            //{
            //    pdfPage.Width = size.Width;
            //    pdfPage.Height = size.Height;
            //}
            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);

            //EZFontResolver fontResolver = EZFontResolver.Get;
            //GlobalFontSettings.FontResolver = fontResolver;
            //fontResolver.AddFont("DroidKufi-Regular", XFontStyleEx.Regular, System.Web.HttpContext.Current.Server.MapPath("~/") + @"\Content\app\fonts\DroidKufi-Regular.ttf", true, true);
            _multiRow = multiRow;
            int pageNumber = 1;
            PageDataTables(pdf, xGraphics, tableRows, infoRows, ref listGraphics, emptyRowsCount, showNotes, cHeaderText1, false, showSummary, IsDetailedInvoice, IsSupplierInvoice);
            if (_language == Language.Arabic)
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_AR(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                    PageFooter_AR(oGraphics, lFooterText.Replace("م", "") + " " + "طبع على", cFooterText, ("الصفحة " + pageNumber + "/" + listGraphics.Count), "");

                    pageNumber += 1;
                }
            }
            else
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                    PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }

        public void GeneratePDFArrival(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3, List<TableRow> tableRows, List<InfoRow> infoRows, string lFooterText, string cFooterText, int emptyRowsCount, bool showNotes = false, bool showSummary = false, string qrData = "InValid")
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }
            //for customer sizes
            //PageSize[] pageSizes = (PageSize[])Enum.GetValues(typeof(PageSize));
            //XSize size = PageSizeConverter.ToSize(PdfSharp.PageSize.A3);
            //if (pdfPage.Orientation == PageOrientation.Landscape)
            //{
            //    pdfPage.Width = size.Height;
            //    pdfPage.Height = size.Width;
            //}
            //else
            //{
            //    pdfPage.Width = size.Width;
            //    pdfPage.Height = size.Height;
            //}
            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);

            //EZFontResolver fontResolver = EZFontResolver.Get;
            //GlobalFontSettings.FontResolver = fontResolver;
            //fontResolver.AddFont("DroidKufi-Regular", XFontStyleEx.Regular, System.Web.HttpContext.Current.Server.MapPath("~/") + @"\Content\app\fonts\DroidKufi-Regular.ttf", true, true);
            if (_language == Language.Arabic)
                _fontSize = 9;
            headerHeight = 150;
            int pageNumber = 1;
            PageDataTables(pdf, xGraphics, tableRows, infoRows, ref listGraphics, emptyRowsCount, showNotes, cHeaderText1, false, showSummary);
            if (_language == Language.Arabic)
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_Arrival_AR(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3, qrData);
                    PageFooter_AR(oGraphics, lFooterText.Replace("م", "") + " " + "طبع على", cFooterText, ("صفحة " + pageNumber + "/" + listGraphics.Count), "");

                    pageNumber += 1;
                }
            }
            else
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_Arrival_EN(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3, qrData);
                    PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }

        public void GeneratePDFTafweej(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath1, string logoPath2, string headerText1, string headerText2, List<TableRow> tableRows, List<InfoRow> infoRows)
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }

            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);
            //EZFontResolver fontResolver = EZFontResolver.Get;
            //GlobalFontSettings.FontResolver = fontResolver;
            //fontResolver.AddFont("DroidKufi-Regular", XFontStyleEx.Regular, System.Web.HttpContext.Current.Server.MapPath("~/") + @"\Content\app\fonts\DroidKufi-Regular.ttf", true, true);

            int pageNumber = 1;
            headerHeight = 40;
            footerHeight = 0;
            PageDataTables(pdf, xGraphics, tableRows, infoRows, ref listGraphics, 0, false, "", false, false);
            foreach (XGraphics oGraphics in listGraphics)
            {
                PageHeader_Tafweej(oGraphics, logoPath1, logoPath2, headerText1, headerText2, pageNumber);

                pageNumber += 1;
            }
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }

        public void GenerateVoucherPDF(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3, List<PDFColumn> pdfColumns, List<InfoRow> infoRows, DataTable oDt, string lFooterText, string cFooterText, int emptyRowsCount, string VoucherType)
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }
            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);

            //EZFontResolver fontResolver = EZFontResolver.Get;
            //GlobalFontSettings.FontResolver = fontResolver;
            //fontResolver.AddFont("DroidKufi-Regular", XFontStyleEx.Regular, System.Web.HttpContext.Current.Server.MapPath("~/") + @"\Content\app\fonts\DroidKufi-Regular.ttf", true, true);

            int pageNumber = 1;
            PageDataTables_Voucher(pdf, xGraphics, pdfColumns, infoRows, oDt, ref listGraphics, emptyRowsCount, VoucherType);
            if (_language == Language.Arabic)
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_AR(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                    PageFooter_AR(oGraphics, lFooterText, cFooterText, ("الصفحة " + pageNumber + "/" + listGraphics.Count), "");

                    pageNumber += 1;
                }
            }
            else
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                    PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }

        public void GeneratePDFTwo(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3, List<TableRow> tableRows, List<InfoRow> infoRows, string lFooterText, string cFooterText, int emptyRowsCount, bool showNotes = false)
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }

            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);

            int pageNumber = 1;
            PageDataTablesTwo(pdf, xGraphics, tableRows, infoRows, ref listGraphics, emptyRowsCount, showNotes, cHeaderText1);
            if (_language == Language.Arabic)
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_AR(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                    PageFooter_AR(oGraphics, lFooterText, cFooterText, ("الصفحة " + pageNumber + "/" + listGraphics.Count), "");

                    pageNumber += 1;
                }
            }
            else
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                    PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }

        protected void PageHeader_EN(XGraphics oGraphics, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3)
        {
            if (HasArabicCharacter(cHeaderText1))
                cHeaderText1 = ArabicText.Process(cHeaderText1);
            if (HasArabicCharacter(cHeaderText2))
                cHeaderText2 = ArabicText.Process(cHeaderText2);
            if (HasArabicCharacter(rHeaderText1))
                rHeaderText1 = ArabicText.Process(rHeaderText1);
            if (HasArabicCharacter(rHeaderText2))
                rHeaderText2 = ArabicText.Process(rHeaderText2);
            if (HasArabicCharacter(rHeaderText3))
                rHeaderText3 = ArabicText.Process(rHeaderText3);

            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XBrush brushR = XBrushes.Red;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_cHeader1 = new XFont(_fontFamily, 11, XFontStyleEx.Bold);
            XFont font_cHeader2 = new XFont(_fontFamily, 9, XFontStyleEx.Regular);
            XFont font_rHeaderBold = new XFont(_fontFamily, 13, XFontStyleEx.Bold);
            XFont font_rHeader = new XFont(_fontFamily, 9, XFontStyleEx.Regular);

            //header Left content
            XRect lHeaderRect = new XRect(0, 0, 140, 60);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            if (logoPath != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath);
                oGraphics.DrawImage(companyLogo, 6, 6, 136, 78);
            }

            string directory = new FileInfo(logoPath).Directory.FullName;
            directory = directory.ToLower().Replace("companylogos", "");

            //header center content
            XRect cHeaderRect1 = new XRect(120, 0, (oGraphics.PdfPage.Width.Point - 120 - 120), 25);
            //oGraphics.DrawRectangle(XBrushes.Green, cHeaderRect1);
            if (HasArabicCharacter(cHeaderText1))
                _fontFamily = "Arial";
            if (_language == Language.English)
            {
                _fontFamily = "DotunChe";
            }
            else
            {
                _fontFamily = "Arial";
            }
            oGraphics.DrawString(cHeaderText1, font_cHeader1, brushR, cHeaderRect1, format);

            string[] strAddress = cHeaderText2.Split('~');
            XRect cHeaderRect2 = new XRect(120, 16, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            if (strAddress.Length >= 1)
                oGraphics.DrawString(strAddress[0], font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(120, 30, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            if (strAddress.Length >= 2)
                oGraphics.DrawString(strAddress[1], font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(120, 44, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            if (strAddress.Length >= 3)
                oGraphics.DrawString(strAddress[2], font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(120, 62, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            if (strAddress.Length >= 4)
            {
                if (strAddress[3] == "Tax Invoice") strAddress[3] = "Tax Invoice - فاتورة ضريبية";
                DrawMultiRowString(oGraphics, font_cHeader1, brush, cHeaderRect2, strAddress[3], format);
                //oGraphics.DrawString(ArabicText.Process(), font_cHeader1, brush, cHeaderRect2, format);
            }



            //header rightcontent
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Near;
            XRect rHeaderRect1 = new XRect((oGraphics.PdfPage.Width.Point - 180), 15, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Red, rHeaderRect1);
            oGraphics.DrawString(rHeaderText2, font_rHeaderBold, brush, rHeaderRect1, format);
            XRect rHeaderRect2 = new XRect((oGraphics.PdfPage.Width.Point - 180), 58, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Yellow, rHeaderRect2);
            oGraphics.DrawString(rHeaderText3, font_rHeader, brush, rHeaderRect2, format);
            //XRect rHeaderRect3 = new XRect((oGraphics.PdfPage.Width.Point - 180), 40, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Blue, rHeaderRect3);
            //if (HeaderRightText3RedColor)
            //    oGraphics.DrawString(rHeaderText3, font_rHeader, XBrushes.Red, rHeaderRect3, format);
            //else
            //    oGraphics.DrawString(rHeaderText3, font_rHeader, brush, rHeaderRect3, format);
            //bottom border line
            XPen pen = new XPen(XColors.Black, 2);
            oGraphics.DrawLine(pen, 0, headerHeight, oGraphics.PdfPage.Width.Point, headerHeight);
        }

        protected void PageHeader_Arrival_EN(XGraphics oGraphics, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3, string qrData)
        {
            if (HasArabicCharacter(cHeaderText1))
                cHeaderText1 = ArabicText.Process(cHeaderText1);
            if (HasArabicCharacter(cHeaderText2))
                cHeaderText2 = ArabicText.Process(cHeaderText2);
            if (HasArabicCharacter(rHeaderText1))
                rHeaderText1 = ArabicText.Process(rHeaderText1);
            if (HasArabicCharacter(rHeaderText2))
                rHeaderText2 = ArabicText.Process(rHeaderText2);
            if (HasArabicCharacter(rHeaderText3))
                rHeaderText3 = ArabicText.Process(rHeaderText3);

            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XBrush brushR = XBrushes.Red;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Near;
            XFont font_cHeader1 = new XFont(_fontFamily, 11, XFontStyleEx.Bold);
            XFont font_cHeader2 = new XFont(_fontFamily, 9, XFontStyleEx.Regular);
            XFont font_rHeaderBold = new XFont(_fontFamily, 13, XFontStyleEx.Bold);
            XFont font_rHeader = new XFont(_fontFamily, 9, XFontStyleEx.Regular);

            //header Left content
            XRect lHeaderRect = new XRect(0, 0, 140, 60);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            if (logoPath != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath);
                oGraphics.DrawImage(companyLogo, 6, 6, 60, 60);
            }

            string directory = new FileInfo(logoPath).Directory.FullName;
            directory = directory.ToLower().Replace("companylogos", "");

            // QR code
            using XImage image = ReportImages.FromDataUri(qrData);
            XRect qrRect = new XRect(242, 8, 100, 100);
            oGraphics.DrawImage(image, qrRect);

            XRect cHeaderRect1 = new XRect(6, 70, 240, 25);
            oGraphics.DrawString(cHeaderText1.Trim(), font_cHeader1, brushR, cHeaderRect1, format);
            string[] strAddress = cHeaderText2.Split('~');
            XRect cHeaderRect2 = new XRect(6, 86, 240, 30);
            if (strAddress.Length >= 1)
                oGraphics.DrawString(strAddress[0].Trim(), font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(6, 100, 240, 30);
            if (strAddress.Length >= 2)
                oGraphics.DrawString(strAddress[1].Trim(), font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(6, 115, 240, 30);
            if (strAddress.Length >= 3)
                oGraphics.DrawString(strAddress[2].Trim(), font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(240, 120, 110, 30);
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            if (strAddress.Length >= 4)
                oGraphics.DrawString(strAddress[3].Trim(), font_cHeader2, brush, cHeaderRect2, format);

            cHeaderRect2 = new XRect(120, 58, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            oGraphics.DrawString(rHeaderText1, font_cHeader2, brush, cHeaderRect2, format);

            //header rightcontent
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Near;
            XRect rHeaderRect1 = new XRect((oGraphics.PdfPage.Width.Point - 180), 15, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Red, rHeaderRect1);
            oGraphics.DrawString(rHeaderText2, font_rHeaderBold, brush, rHeaderRect1, format);
            XRect rHeaderRect2 = new XRect((oGraphics.PdfPage.Width.Point - 180), 58, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Yellow, rHeaderRect2);
            oGraphics.DrawString(rHeaderText3, font_rHeader, brush, rHeaderRect2, format);
            //XRect rHeaderRect3 = new XRect((oGraphics.PdfPage.Width.Point - 180), 40, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Blue, rHeaderRect3);
            //if (HeaderRightText3RedColor)
            //    oGraphics.DrawString(rHeaderText3, font_rHeader, XBrushes.Red, rHeaderRect3, format);
            //else
            //    oGraphics.DrawString(rHeaderText3, font_rHeader, brush, rHeaderRect3, format);
            //bottom border line
            XPen pen = new XPen(XColors.Black, 2);
            oGraphics.DrawLine(pen, 0, headerHeight, oGraphics.PdfPage.Width.Point, headerHeight);
        }

        protected void PageHeader_Arrival_AR(XGraphics oGraphics, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3, string qrData)
        {
            string[] strAddress = cHeaderText2.Split('~');
            if (HasArabicCharacter(cHeaderText1))
                cHeaderText1 = ArabicText.Process(cHeaderText1);
            //if (HasArabicCharacter(cHeaderText2))
            //    cHeaderText2 = ArabicText.Process(cHeaderText2);
            if (HasArabicCharacter(rHeaderText1))
                rHeaderText1 = ArabicText.Process(rHeaderText1);
            if (HasArabicCharacter(rHeaderText2))
                rHeaderText2 = ArabicText.Process(rHeaderText2);
            if (HasArabicCharacter(rHeaderText3))
                rHeaderText3 = ArabicText.Process(rHeaderText3);

            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XBrush brushR = XBrushes.Red;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Near;
            XFont font_cHeader1 = new XFont(_fontFamily, 11, XFontStyleEx.Bold, options);
            XFont font_cHeader2 = new XFont(_fontFamily, 9, XFontStyleEx.Regular, options);
            XFont font_rHeaderBold = new XFont(_fontFamily, 13, XFontStyleEx.Bold, options);
            XFont font_rHeader = new XFont(_fontFamily, 9, XFontStyleEx.Regular, options);

            //header Left content
            XRect lHeaderRect = new XRect(0, 0, 140, 60);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            if (logoPath != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath);
                oGraphics.DrawImage(companyLogo, 6, 6, 60, 60);
            }

            string directory = new FileInfo(logoPath).Directory.FullName;
            directory = directory.ToLower().Replace("companylogos", "");

            // QR code
            using XImage image = ReportImages.FromDataUri(qrData);
            XRect qrRect = new XRect(242, 8, 100, 100);
            oGraphics.DrawImage(image, qrRect);

            XRect cHeaderRect1 = new XRect(6, 70, 240, 25);
            //oGraphics.DrawString(cHeaderText1.Trim(), font_cHeader1, brushR, cHeaderRect1, format);
            oGraphics.DrawString(ArabicText.Process(cHeaderText1.Trim()), font_cHeader1, brushR, cHeaderRect1, format);


            XRect cHeaderRect2 = new XRect(6, 86, 240, 30);
            if (strAddress.Length >= 1)
                oGraphics.DrawString(ArabicText.Process(strAddress[0]).Trim(), font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(6, 100, 240, 30);
            if (strAddress.Length >= 2)
                oGraphics.DrawString(ArabicText.Process(strAddress[1]).Trim(), font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(6, 115, 240, 30);
            if (strAddress.Length >= 3)
                oGraphics.DrawString(ArabicText.Process(strAddress[2]).Trim(), font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(240, 120, 110, 30);
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            if (strAddress.Length >= 4)
                oGraphics.DrawString(ArabicText.Process(strAddress[3]).Trim(), font_cHeader2, brush, cHeaderRect2, format);

            cHeaderRect2 = new XRect(120, 58, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            oGraphics.DrawString(rHeaderText1, font_cHeader2, brush, cHeaderRect2, format);

            //header rightcontent
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Near;
            XRect rHeaderRect1 = new XRect((oGraphics.PdfPage.Width.Point - 180), 15, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Red, rHeaderRect1);
            oGraphics.DrawString(ArabicText.Process("الرحلة"), font_rHeaderBold, brush, rHeaderRect1, format);

            XRect rHeaderRect2 = new XRect((oGraphics.PdfPage.Width.Point - 180), 58, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Yellow, rHeaderRect2);
            oGraphics.DrawString(rHeaderText3, font_rHeader, brush, rHeaderRect2, format);
            //XRect rHeaderRect3 = new XRect((oGraphics.PdfPage.Width.Point - 180), 40, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Blue, rHeaderRect3);
            //if (HeaderRightText3RedColor)
            //    oGraphics.DrawString(rHeaderText3, font_rHeader, XBrushes.Red, rHeaderRect3, format);
            //else
            //    oGraphics.DrawString(rHeaderText3, font_rHeader, brush, rHeaderRect3, format);
            //bottom border line
            XPen pen = new XPen(XColors.Black, 2);
            oGraphics.DrawLine(pen, 0, headerHeight, oGraphics.PdfPage.Width.Point, headerHeight);
        }

        protected void PageHeader_Tafweej(XGraphics oGraphics, string logoPath1, string logoPath2, string headerText1, string headerText2, int pageNumber)
        {
            //if (HasArabicCharacter(headerText1))
            //    headerText1 = ArabicText.Process(headerText1);
            //if (HasArabicCharacter(headerText2))
            //    headerText2 = ArabicText.Process(headerText2);

            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XBrush brushR = XBrushes.Red;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            const XFontStyleEx BoldUnderline = XFontStyleEx.Bold | XFontStyleEx.Underline;
            XFont font_Header1 = new XFont(_fontFamily, 12, BoldUnderline, options);
            XFont font_Header2 = new XFont(_fontFamily, 15, XFontStyleEx.Bold, options);

            //header Left content
            XRect lHeaderRect = new XRect(0, 0, 70, 60);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            if (logoPath1 != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath1);
                oGraphics.DrawImage(companyLogo, 6, 6, 46, 40);
            }

            if (logoPath2 != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath2);
                oGraphics.DrawImage(companyLogo, 531, 6, 48, 40);
            }

            if (pageNumber == 1)
            {
                XImage barCodeLogo = ReportImages.FromFile(logoPath1.Replace("ministry_logo", "barcode"));
                oGraphics.DrawImage(barCodeLogo, 40, 70, 198, 45);
            }


            //header center content
            XRect headerRect1 = new XRect(90, 10, 158, 25);
            //oGraphics.DrawString(headerText1, font_cHeader1, brushR, headerRect1, format);
            DrawMultiRowString(oGraphics, font_Header1, _ColorTableRow, headerRect1, headerText1, format);

            XRect headerRect2 = new XRect(300, 8, (oGraphics.PdfPage.Width.Point - 300 - 80), 25);
            //oGraphics.DrawString(headerText2, font_cHeader1, brushR, headerRect2, format);
            DrawMultiRowString(oGraphics, font_Header2, _ColorTableRow, headerRect2, headerText2, format);

            XPen pen = new XPen(XColors.Black, 2);
            oGraphics.DrawLine(pen, 60, 36, oGraphics.PdfPage.Width.Point - 70, 36);
        }
        protected void PageHeader_AR(XGraphics oGraphics, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3)
        {
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XBrush brushR = XBrushes.Red;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_cHeader1 = new XFont(_fontFamily, 15, XFontStyleEx.Bold);
            XFont font_cHeader2 = new XFont(_fontFamily, 12, XFontStyleEx.Regular);
            XFont font_rHeader = new XFont(_fontFamily, 11, XFontStyleEx.Regular);
            if (_language == Language.Arabic)
            {
                font_cHeader1 = new XFont(_fontFamily, 15, XFontStyleEx.Bold, options);
                font_cHeader2 = new XFont(_fontFamily, 12, XFontStyleEx.Regular, options);
                font_rHeader = new XFont(_fontFamily, 11, XFontStyleEx.Regular, options);
            }
            //header Left content
            XRect lHeaderRect = new XRect(oGraphics.PdfPage.Width.Point - 142, 6, 136, 78);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            if (logoPath != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath);
                oGraphics.DrawImage(companyLogo, lHeaderRect);
            }


            //header center content
            XRect cHeaderRect1 = new XRect(120, 0, (oGraphics.PdfPage.Width.Point - 120 - 120), 25);
            //oGraphics.DrawRectangle(XBrushes.Green, cHeaderRect1);
            oGraphics.DrawString(ArabicText.Process(cHeaderText1), font_cHeader1, brushR, cHeaderRect1, format);
            string[] strAddress = cHeaderText2.Split('~');
            XRect cHeaderRect2 = new XRect(120, 16, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            if (strAddress.Length >= 1)
                oGraphics.DrawString(strAddress[0], font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(120, 30, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            if (strAddress.Length >= 2)
                oGraphics.DrawString(strAddress[1], font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(120, 44, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            if (strAddress.Length >= 3)
                oGraphics.DrawString(strAddress[2], font_cHeader2, brush, cHeaderRect2, format);
            cHeaderRect2 = new XRect(120, 78, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            if (strAddress.Length >= 4)
            {
                if (strAddress[3] == "Tax Invoice") strAddress[3] = "فاتورة ضريبية" + " - Tax Invoice";
                //DrawMultiRowString(oGraphics, font_cHeader1, brush, cHeaderRect2, strAddress[3], format);
                oGraphics.DrawString(ArabicText.Process(strAddress[3]), font_cHeader1, brush, cHeaderRect2, format);
            }
            cHeaderRect2 = new XRect(120, 58, (oGraphics.PdfPage.Width.Point - 120 - 120), 30);
            oGraphics.DrawString(rHeaderText1, font_cHeader2, brush, cHeaderRect2, format);

            //header rightcontent
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Near;
            XRect rHeaderRect1 = new XRect(0, 15, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Red, rHeaderRect1);
            //oGraphics.DrawString(ArabicText.Process(rHeaderText2), font_rHeader, brush, rHeaderRect1, format);
            DrawMultiRowString(oGraphics, font_rHeader, brush, rHeaderRect1, rHeaderText1, format, false);
            XRect rHeaderRect2 = new XRect(0, 58, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Yellow, rHeaderRect2);
            DrawMultiRowString(oGraphics, font_cHeader1, brush, rHeaderRect2, rHeaderText2, format, true);
            //oGraphics.DrawString(ArabicText.Process(rHeaderText3), font_rHeader, brush, rHeaderRect2, format);
            XRect rHeaderRect3 = new XRect(0, 40, 180, 20);
            //oGraphics.DrawRectangle(XBrushes.Blue, rHeaderRect3);
            //oGraphics.DrawString(ArabicText.Process(rHeaderText3), font_rHeader, brush, rHeaderRect3, format);

            //bottom border line
            XPen pen = new XPen(XColors.Black, 2);
            //oGraphics.DrawLine(pen, 0, 60, oGraphics.PdfPage.Width.Point, 60);
            oGraphics.DrawLine(pen, 0, headerHeight, oGraphics.PdfPage.Width.Point, headerHeight);
        }

        protected void PageFooter_EN(XGraphics oGraphics, string lFooterText, string cFooterText, string rFooterText1, string rFooterText2, bool saveInk = false)
        {
            if (_language == Language.Arabic)
            {
                lFooterText = ArabicText.Process(lFooterText);
            }
            cFooterText = ArabicText.Process(cFooterText);
            rFooterText1 = ArabicText.Process(rFooterText1);
            rFooterText2 = ArabicText.Process(rFooterText2);
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_lFooter = new XFont(_fontFamily, 8, XFontStyleEx.Regular);
            XFont font_cFooter = new XFont(_fontFamily, 8, XFontStyleEx.Regular);
            XFont font_rFooter1 = new XFont(_fontFamily, 8, XFontStyleEx.Regular);
            XFont font_rFooter2 = new XFont(_fontFamily, 8, XFontStyleEx.Regular);

            XPen pen = new XPen(XColors.Black, 2);
            if (saveInk)
            {
                pen = new XPen(_borderColorLightGray, 1);
            }
            oGraphics.DrawLine(pen, 0, (oGraphics.PdfPage.Height.Point - 42), oGraphics.PdfPage.Width.Point, (oGraphics.PdfPage.Height.Point - 42));

            XRect lFooterRect = new XRect(0, (oGraphics.PdfPage.Height.Point - 30), 140, 20);
            //oGraphics.DrawRectangle(XBrushes.Green, lFooterRect);
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            oGraphics.DrawString("Printed On " + lFooterText, font_lFooter, brush, lFooterRect, format);

            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Near;
            XRect cFooterRect1 = new XRect(120, (oGraphics.PdfPage.Height.Point - 25), (oGraphics.PdfPage.Width.Point - 120 * 2), 20);
            //oGraphics.DrawRectangle(XBrushes.Black, cFooterRect1);

            oGraphics.DrawString("Printed By " + cFooterText, font_cFooter, brush, cFooterRect1, format);

            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;

            XRect rFooterRect1 = new XRect((oGraphics.PdfPage.Width.Point - 120), (oGraphics.PdfPage.Height.Point - 30), 120, 20);
            //oGraphics.DrawRectangle(XBrushes.Red, rFooterRect1);
            oGraphics.DrawString(rFooterText1, font_rFooter1, brush, rFooterRect1, format);

            XRect rFooterRect2 = new XRect((oGraphics.PdfPage.Width.Point - 120), (oGraphics.PdfPage.Height.Point - 40 + 20), 120, 20);
            //oGraphics.DrawRectangle(XBrushes.Blue, rFooterRect2);
            oGraphics.DrawString(rFooterText2, font_rFooter2, brush, rFooterRect2, format);
        }

        protected void PageFooter_AR(XGraphics oGraphics, string lFooterText, string cFooterText, string rFooterText1, string rFooterText2, bool saveInk = false)
        {
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_lFooter = new XFont(_fontFamily, 8, XFontStyleEx.Regular, options);
            XFont font_cFooter = new XFont(_fontFamily, 8, XFontStyleEx.Regular, options);
            XFont font_rFooter1 = new XFont(_fontFamily, 8, XFontStyleEx.Regular, options);
            XFont font_rFooter2 = new XFont(_fontFamily, 8, XFontStyleEx.Regular, options);

            XPen pen = new XPen(XColors.Black, 2);
            if (saveInk)
            {
                pen = new XPen(_borderColorLightGray, 1);
            }

            oGraphics.DrawLine(pen, 0, (oGraphics.PdfPage.Height.Point - 42), oGraphics.PdfPage.Width.Point, (oGraphics.PdfPage.Height.Point - 42));

            XRect lFooterRect = new XRect((oGraphics.PdfPage.Width.Point - 120), (oGraphics.PdfPage.Height.Point - 40), 120, 20);
            //oGraphics.DrawRectangle(XBrushes.Green, lFooterRect);
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            oGraphics.DrawString(ArabicText.Process(lFooterText), font_lFooter, brush, lFooterRect, format);

            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Near;
            XRect cFooterRect1 = new XRect(120, (oGraphics.PdfPage.Height.Point - 40), (oGraphics.PdfPage.Width.Point - 120 * 2), 13);
            XRect cFooterRect2 = new XRect(120, (oGraphics.PdfPage.Height.Point - 40 + 13), (oGraphics.PdfPage.Width.Point - 120 * 2), 13);
            XRect cFooterRect3 = new XRect(120, (oGraphics.PdfPage.Height.Point - 40 + 13 + 13), (oGraphics.PdfPage.Width.Point - 120 * 2), 14);
            //oGraphics.DrawRectangle(XBrushes.Black, cFooterRect1);
            string cFooterText1 = "";
            string cFooterText2 = "";

            if (cFooterText.Length < ((oGraphics.PdfPage.Width.Point - 120 * 2) / noOfPointsPerLetterWidth_8))
            {
                cFooterText1 = cFooterText;
                oGraphics.DrawString(ArabicText.Process(cFooterText1), font_cFooter, brush, cFooterRect1, format);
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
                oGraphics.DrawString(ArabicText.Process(cFooterText1), font_cFooter, brush, cFooterRect1, format);
                oGraphics.DrawString(ArabicText.Process(cFooterText2), font_cFooter, brush, cFooterRect2, format);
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
                oGraphics.DrawString(ArabicText.Process(cFooterText1), font_cFooter, brush, cFooterRect1, format);
                oGraphics.DrawString(ArabicText.Process(cFooterText2), font_cFooter, brush, cFooterRect2, format);
                oGraphics.DrawString(ArabicText.Process(cFooterText3), font_cFooter, brush, cFooterRect3, format);
            }

            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;

            XRect rFooterRect1 = new XRect(0, (oGraphics.PdfPage.Height.Point - 40), 120, 20);
            //oGraphics.DrawRectangle(XBrushes.Red, rFooterRect1);
            //DrawMultiRowString(oGraphics, font_rFooter1,brush, rFooterRect1, rFooterText1, format);
            oGraphics.DrawString(ArabicText.Process(rFooterText1), font_rFooter1, brush, rFooterRect1, format);

            XRect rFooterRect2 = new XRect(0, (oGraphics.PdfPage.Height.Point - 40 + 20), 120, 20);
            //oGraphics.DrawRectangle(XBrushes.Blue, rFooterRect2);
            oGraphics.DrawString(ArabicText.Process(rFooterText2), font_rFooter2, brush, rFooterRect2, format);
            //DrawMultiRowString(oGraphics, font_rFooter2, brush, rFooterRect2, rFooterText2, format);
        }

        protected void PageHeader_EN_Agent(XGraphics oGraphics, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2)
        {
            if (HasArabicCharacter(cHeaderText1))
                cHeaderText1 = ArabicText.Process(cHeaderText1);
            if (HasArabicCharacter(cHeaderText2))
                cHeaderText2 = ArabicText.Process(cHeaderText2);
            if (HasArabicCharacter(rHeaderText1))
                rHeaderText1 = ArabicText.Process(rHeaderText1);
            if (HasArabicCharacter(rHeaderText2))
                rHeaderText2 = ArabicText.Process(rHeaderText2);

            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_cHeader1 = new XFont(_fontFamily, 15, XFontStyleEx.Bold);
            XFont font_cHeader2 = new XFont(_fontFamily, 12, XFontStyleEx.Regular);
            XFont font_rText = new XFont(_fontFamily, 8, XFontStyleEx.Regular);
            XFont font_rHeader = new XFont(_fontFamily, 8, XFontStyleEx.Bold);

            //header Left content
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Near;
            XRect rHeaderRect1 = new XRect(5, 30, 40, 20);
            oGraphics.DrawString("Address", font_rHeader, brush, rHeaderRect1, format);
            rHeaderRect1 = new XRect(5, 40, 150, 20);
            oGraphics.DrawString(rHeaderText1, font_rText, brush, rHeaderRect1, format);

            //header center content
            format.Alignment = XStringAlignment.Center;
            XRect cHeaderRect1 = new XRect(140, 25, (oGraphics.PdfPage.Width.Point - 140 - 140), 30);
            oGraphics.DrawString(cHeaderText1, font_cHeader1, brush, cHeaderRect1, format);


            //header rightcontent
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Near;
            string[] rightData = rHeaderText2.Split('~');
            rHeaderRect1 = new XRect((oGraphics.PdfPage.Width.Point - 140), 35, 40, 20);
            oGraphics.DrawString("Mobile", font_rHeader, brush, rHeaderRect1, format);
            rHeaderRect1 = new XRect((oGraphics.PdfPage.Width.Point - 110), 35, 150, 20);
            oGraphics.DrawString(": " + rightData[0], font_rText, brush, rHeaderRect1, format);

            XRect rHeaderRect2 = new XRect((oGraphics.PdfPage.Width.Point - 140), 45, 40, 20);
            oGraphics.DrawString("Email", font_rHeader, brush, rHeaderRect2, format);
            rHeaderRect2 = new XRect((oGraphics.PdfPage.Width.Point - 110), 45, 150, 20);
            oGraphics.DrawString(": " + rightData[1], font_rText, brush, rHeaderRect2, format);

            //bottom border line
            XPen pen = new XPen(XColors.Black, 2);
            oGraphics.DrawLine(pen, 0, 60, oGraphics.PdfPage.Width.Point, 60);
        }

        public int GetNoOfLinesInRow(List<PDFColumn> pdfColumns, DataRow oDr, int fontSize, XGraphics oGraphics, XFont font)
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
                //string strText = oDr[counter].ToString();
                string text = "";
                if (oDr[column.DataField].ToString() == "73")
                    text = "jjj";

                string[] sWords = oDr[column.DataField].ToString().Split(' ');
                string sRowText = "";
                int icounter = 0;
                int columnWidth = column.Width - (column.Padding * 2);
                foreach (string word in sWords)
                {
                    if (oGraphics.MeasureString(sRowText.TrimStart(' ') + " " + word, font).Width > columnWidth)
                    {
                        sRowText = word;
                        icounter += 1;
                    }
                    else
                    {
                        sRowText += " " + word;
                    }
                }
                if (sRowText.TrimStart(' ').Length > 0)
                {
                    icounter += 1;
                }
                if (icounter > noOfLines) noOfLines = icounter;
            }
            return noOfLines;
        }

        public int GetNoOfLinesInRow1(List<PDFColumn> pdfColumns, DataRow oDr, int fontSize, XGraphics oGraphics, XFont font)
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
                if (column.DataField1 == "") continue;
                string[] sWords = oDr[column.DataField].ToString().Split(' ');
                string sRowText = "";
                int icounter = 0;
                int columnWidth = column.Width - (column.Padding * 2);
                foreach (string word in sWords)
                {
                    if (oGraphics.MeasureString(sRowText.TrimStart(' ') + " " + word, font).Width > columnWidth)
                    {
                        sRowText = word;
                        icounter += 1;
                    }
                    else
                    {
                        sRowText += " " + word;
                    }
                }
                if (sRowText.TrimStart(' ').Length > 0)
                {
                    icounter += 1;
                }
                if (icounter > noOfLines) noOfLines = icounter;
            }
            return noOfLines;
        }

        public int GetNoOfLinesInRow2(List<PDFColumn> pdfColumns, DataRow oDr, int fontSize, XGraphics oGraphics, XFont font)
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
                if (column.DataField1 == "") continue;
                string[] sWords = oDr[column.DataField1].ToString().Split(' ');
                string sRowText = "";
                int icounter = 0;
                int columnWidth = column.Width - (column.Padding * 2);
                foreach (string word in sWords)
                {
                    if (oGraphics.MeasureString(sRowText.TrimStart(' ') + " " + word, font).Width > columnWidth)
                    {
                        sRowText = word;
                        icounter += 1;
                    }
                    else
                    {
                        sRowText += " " + word;
                    }
                }
                if (sRowText.TrimStart(' ').Length > 0)
                {
                    icounter += 1;
                }
                if (icounter > noOfLines) noOfLines = icounter;
            }
            return noOfLines;
        }

        private void PageDataTables(PdfDocument pdf, XGraphics oGraphics, List<TableRow> tableRows, List<InfoRow> infoRows, ref List<XGraphics> listGraphics, int emptyRowsCount, bool showNotes, string CHeaderText1, bool saveInk = false, bool showSummary = false, bool IsDetailedInvoice = false, bool IsSupplierInvoice = false)
        {
            double xPoint = 5;
            double yPoint = headerHeight + 10;

            BuildInfoArea(pdf, ref listGraphics, ref xPoint, ref yPoint, oGraphics, infoRows.Where(w => w.Bottom == false).ToList(), saveInk);
            if (infoRows.Count() > 0)
            {
                yPoint += 10;//space after info table
            }
            if (tableRows.Count > 0)
            {
                foreach (TableRow row in tableRows)
                {
                    //if (row.DataTable.Rows.Count > 0)
                    //{
                    if (yPoint + row.MinHeightOnPage > (oGraphics.PdfPage.Height - footerHeight))
                        oGraphics = AddPage(ref xPoint, ref yPoint, pdf, ref listGraphics);

                    if (listGraphics.Count > 0)
                    {
                        oGraphics = listGraphics[listGraphics.Count - 1];
                    }

                    if (row.ShowTitle)
                        BuildTabularTitle(ref xPoint, ref yPoint, oGraphics, row, saveInk);
                    xPoint = 5;
                    BuildTabularArea(ref xPoint, ref yPoint, pdf, oGraphics, row.Columns, row.DataTable, ref listGraphics, emptyRowsCount, row.ShowRowHeader, saveInk, row.IsContinuous, row.MiniReciept, IsDetailedInvoice, IsSupplierInvoice);
                    if (row.ShowTitle)
                        yPoint += 10;//space after info table
                    //}
                }
            }

            if (listGraphics.Count > 0)
            {
                oGraphics = listGraphics[listGraphics.Count - 1];
            }
            if (showSummary)
            {
                BuildInfoArea(pdf, ref listGraphics, ref xPoint, ref yPoint, oGraphics, infoRows.Where(w => w.Bottom == true).ToList(), saveInk);
            }
            if (showNotes)
            {
                BuildNotesArea(ref xPoint, ref yPoint, pdf, oGraphics, ref listGraphics, Notes);
            }
            if (CHeaderText1 == "Ledger Report")
            {
                HasSignature = true;
                if (HasSignature)
                {
                    BuildSignatureArea_LedgerReport(ref xPoint, ref yPoint, pdf, oGraphics, ref listGraphics);
                }
            }
            else
            {
                if (HasSignature)
                {
                    BuildSignatureArea(ref xPoint, ref yPoint, pdf, oGraphics, ref listGraphics);
                }
            }


            pagePointX = xPoint;
            pagePointY = yPoint;
        }

        private void PageDataTablesTwo(PdfDocument pdf, XGraphics oGraphics, List<TableRow> tableRows, List<InfoRow> infoRows, ref List<XGraphics> listGraphics, int emptyRowsCount, bool showNotes, string CHeaderText1, bool saveInk = false)
        {
            double xPoint = 5;
            double yPoint = headerHeight + 10;

            BuildInfoArea(pdf, ref listGraphics, ref xPoint, ref yPoint, oGraphics, infoRows, saveInk);
            if (infoRows.Count() > 0)
            {
                yPoint += 10;//space after info table
            }
            if (tableRows.Count > 0)
            {
                int tableCounter = 1;
                foreach (TableRow row in tableRows)
                {
                    //if (row.DataTable.Rows.Count > 0)
                    //{

                    if (yPoint + row.MinHeightOnPage > (oGraphics.PdfPage.Height - footerHeight))
                        oGraphics = AddPage(ref xPoint, ref yPoint, pdf, ref listGraphics);

                    if (listGraphics.Count > 0)
                    {
                        oGraphics = listGraphics[listGraphics.Count - 1];
                    }

                    if (row.ShowTitle)
                        BuildTabularTitle(ref xPoint, ref yPoint, oGraphics, row, saveInk);
                    if (tableCounter == 1)
                    {
                        xPoint = 5;
                    }
                    else
                    {
                        xPoint = (pdf.Pages[0].Width / 2) + 10;
                        yPoint = headerHeight + 10;
                    }
                    BuildTabularAreaTwo(ref xPoint, ref yPoint, pdf, oGraphics, row.Columns, row.DataTable, ref listGraphics, emptyRowsCount, row.ShowRowHeader, saveInk, row.IsContinuous, row.MiniReciept, tableCounter);
                    if (row.ShowTitle)
                        yPoint += 10;//space after info table
                    //}

                    tableCounter += 1;
                }
            }

            if (listGraphics.Count > 0)
            {
                oGraphics = listGraphics[listGraphics.Count - 1];
            }
            if (showNotes)
            {
                BuildNotesArea(ref xPoint, ref yPoint, pdf, oGraphics, ref listGraphics, Notes);
            }
            if (CHeaderText1 == "Ledger Report")
            {
                HasSignature = true;
                if (HasSignature)
                {
                    BuildSignatureArea_LedgerReport(ref xPoint, ref yPoint, pdf, oGraphics, ref listGraphics);
                }
            }
            else
            {
                if (HasSignature)
                {
                    BuildSignatureArea(ref xPoint, ref yPoint, pdf, oGraphics, ref listGraphics);
                }
            }


            pagePointX = xPoint;
            pagePointY = yPoint;
        }

        private void PageDataTables_Voucher(PdfDocument pdf, XGraphics oGraphics, List<PDFColumn> pdfColumns, List<InfoRow> infoRows, DataTable oDt, ref List<XGraphics> listGraphics, int emptyRowsCount, string vouchertype)
        {
            double xPoint = 5;
            double yPoint = headerHeight + 10;
            XStringFormat format = new XStringFormat();


            BuildInfoArea(pdf, ref listGraphics, ref xPoint, ref yPoint, oGraphics, infoRows, false);
            if (infoRows.Count() > 0)
            {
                yPoint += 10;//space after info table
            }
            if (pdfColumns.Count > 0)
            {
                BuildTabularArea_Voucher(ref xPoint, ref yPoint, pdf, oGraphics, pdfColumns, oDt, ref listGraphics, emptyRowsCount);
            }

            if (yPoint + 45 > (oGraphics.PdfPage.Height - footerHeight))
            {
                AddPage(ref xPoint, ref yPoint, pdf, ref listGraphics);
            }
            oGraphics = listGraphics[listGraphics.Count() - 1];

            xPoint = 5;
            yPoint += 30;
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;

            var rectText = new XRect(xPoint, yPoint, 196, 16);
            xPoint += 196;
            if (vouchertype == "Journal")
            {
                xPoint += 200;
                if (_language == Language.English)
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Accountant", format);
                else
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "المحاسب", format);

                //rectText = new XRect(xPoint, yPoint, 196, 16);
                //xPoint += 196;
                //if (_language == Language.English)
                //    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Received by", format);
                //else
                //    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "المستلم", format);

                rectText = new XRect(xPoint, yPoint, 196, 16);
                if (_language == Language.English)
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Accountant Manager", format);
                else
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "مدير الحسابات", format);
            }
            else
            {
                if (_language == Language.English)
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Accountant", format);
                else
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "المحاسب", format);

                rectText = new XRect(xPoint, yPoint, 196, 16);
                xPoint += 196;
                if (_language == Language.English)
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Received by", format);
                else
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "المستلم", format);

                rectText = new XRect(xPoint, yPoint, 196, 16);
                if (_language == Language.English)
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Approved By", format);
                else
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "التعميد", format);
            }


        }

        private void BuildInfoArea(PdfDocument pdf, ref List<XGraphics> listGraphics, ref double xPoint, ref double yPoint, XGraphics oGraphics, List<InfoRow> rows, bool saveInk)
        {

            XPen pen = null;
            if (saveInk)
            {
                pen = new XPen(_borderColorLightGray, _borderWidth);
            }
            else
            {
                pen = new XPen(_borderColor, _borderWidth);
            }

            //pen.Overprint = false;

            XRect rectContainer = new XRect();
            XRect rectText = new XRect();

            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;

            XStringFormat columnformat = new XStringFormat();
            columnformat.Alignment = XStringAlignment.Center;
            columnformat.LineAlignment = XLineAlignment.Center;

            int noOfLines = 0;
            int noOfLinesChecker = 0;
            double posX = xPoint;
            if (_language == Language.Arabic)
            {
                ReverseInfoColumns(ref rows);
            }
            int counter = 0;
            foreach (InfoRow row in rows)
            {
                counter += 1;
                yPoint += row.RePosition;
                if (yPoint + row.Columns[0].Height + 3 > (oGraphics.PdfPage.Height - footerHeight))
                {
                    //draw page total
                    PdfPage pdfPage = pdf.AddPage();
                    pdfPage.Size = PageSize.A4;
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

                    xPoint = 5;
                    yPoint = headerHeight + 10;
                }

                posX = xPoint;
                noOfLines = 1;
                _fontTableHeader = new XFont(_fontFamily, _fontSize, XFontStyleEx.Bold, options);
                _fontTableRow = new XFont(_fontFamily, _fontSize, XFontStyleEx.Regular, options);

                foreach (InfoColumn column in row.Columns)
                {
                    if (column.FontSize > 0)
                    {
                        _fontTableHeader = new XFont(_fontFamily, column.FontSize, XFontStyleEx.Bold, options);
                        _fontTableRow = new XFont(_fontFamily, column.FontSize, XFontStyleEx.Regular, options);
                    }

                    if (!column.QR)
                    {
                        if (column.Header)
                            noOfLinesChecker = GetNoOfLinesRequired(column.Text, column.Width, oGraphics, _fontTableHeader);
                        else
                            noOfLinesChecker = GetNoOfLinesRequired(column.Text, column.Width, oGraphics, _fontTableHeader);
                        if (noOfLinesChecker > noOfLines) noOfLines = noOfLinesChecker;
                    }
                }

                _fontTableHeader = new XFont(_fontFamily, _fontSize, XFontStyleEx.Bold, options);
                _fontTableRow = new XFont(_fontFamily, _fontSize, XFontStyleEx.Regular, options);

                foreach (InfoColumn column in row.Columns)
                {
                    if (column.FontSize > 0)
                    {
                        _fontTableHeader = new XFont(_fontFamily, column.FontSize, XFontStyleEx.Bold, options);
                        _fontTableRow = new XFont(_fontFamily, column.FontSize, XFontStyleEx.Bold, options);
                    }
                    else
                    {
                        _fontTableHeader = new XFont(_fontFamily, _fontSize, XFontStyleEx.Bold, options);
                        _fontTableRow = new XFont(_fontFamily, _fontSize, XFontStyleEx.Regular, options);
                    }


                    if (column.Alignment == InfoColumn.TextAlignment.Left)
                    {
                        columnformat.Alignment = XStringAlignment.Near;
                        columnformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == InfoColumn.TextAlignment.Center)
                    {
                        columnformat.Alignment = XStringAlignment.Center;
                        columnformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == InfoColumn.TextAlignment.Right)
                    {
                        columnformat.Alignment = XStringAlignment.Far;
                        columnformat.LineAlignment = XLineAlignment.Near;
                    }

                    columnformat.LineAlignment = XLineAlignment.Center;

                    rectContainer = new XRect(posX, yPoint, column.Width, column.Height * noOfLines);
                    rectText = new XRect(posX + column.Padding, yPoint, column.Width - column.Padding * 2, column.Height);

                    posX += column.Width;

                    if (column.Fill)
                        oGraphics.DrawRectangle(new XSolidBrush(column.FillColor), rectContainer);

                    if (column.Border)
                        oGraphics.DrawRectangle(pen, rectContainer);

                    if (saveInk) { _ColorTableHeader = _ColorTableRow; }
                    if (!column.QR)
                    {
                        if (column.Header)
                        {
                            if (column.ForeColor == null)
                                DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, column.Text, columnformat, row.MiniReciept);
                            else
                                DrawMultiRowString(oGraphics, _fontTableHeader, column.ForeColor, rectText, column.Text, columnformat, row.MiniReciept);
                        }
                        else
                        {
                            if (column.ForeColor == null)
                                DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, column.Text, columnformat, row.MiniReciept);
                            else
                                DrawMultiRowString(oGraphics, _fontTableRow, column.ForeColor, rectText, column.Text, columnformat, row.MiniReciept);
                        }
                    }
                    else
                    {
                        using XImage image = ReportImages.FromDataUri(column.Text);
                        XRect qrRect = new XRect(posX - column.Width, yPoint, column.QRWidth, column.QRHeight);
                        oGraphics.DrawImage(image, qrRect);
                    }
                }
                _fontTableHeader = new XFont(_fontFamily, _fontSize, XFontStyleEx.Bold, options);
                _fontTableRow = new XFont(_fontFamily, _fontSize, XFontStyleEx.Regular, options);
                yPoint += row.Columns[0].Height * noOfLines;
            }
        }

        private void BuildTabularArea(ref double xPoint, ref double yPoint, PdfDocument pdf, XGraphics oGraphics,
            List<PDFColumn> pdfColumns, DataTable oDt, ref List<XGraphics> listGraphics, int emptyRowsCount,
            bool ShowRowHeader, bool saveInk = false,
            bool IsContinuous = false, bool MiniReciept = false, bool IsDetailedInvoice = false, bool isSupplierInvoice = false)
        {
            if (_language == Language.Arabic)
            {
                pdfColumns.Reverse();
            }
            List<XRect> columnRects = new List<XRect>();

            XPen pen = new XPen(_borderColor, _borderWidth);

            if (saveInk)
            {
                pen = new XPen(_borderColorLightGray, _borderWidth);
            }
            else
            {
                pen = new XPen(_borderColor, _borderWidth);
            }



            int padding = pdfColumns[0].Padding;
            double rowHeight = pdfColumns[0].Height;
            double pageTotalHeight = 0;

            int iCounter = 0;
            int noOfLinesInRow = 1;
            double noOfLinesInHeader = 1;
            int tableWidth = 0;
            bool showPageTotal = false;
            bool showReportTotal = false;
            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            iCounter = 0;
            noOfLinesInRow = 1;
            noOfLinesInHeader = 1;
            tableWidth = 0;
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            //calcualte the no of lines requried in header
            foreach (PDFColumn column in pdfColumns)
            {
                tableWidth += column.Width;
                if (Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width)) > noOfLinesInHeader)
                {
                    noOfLinesInHeader = Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width));
                }
            }

            if (_language == Language.Arabic && noOfLinesInHeader > 1)
            {
                noOfLinesInHeader = noOfLinesInHeader * 0.75;
            }

            //color the header row
            var headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);


            if (saveInk)
            {
                //bgColor = bgColorWT;
                //_ColorTableHeader = _ColorTableHeaderLightGray;
                //_ColorTableRow = _ColorTableRowLightGray;
                _fillColor = _fillColorLightGray;
            }

            if (ShowRowHeader)
                oGraphics.DrawRectangle(bgColor, headerRect);

            //add the header column names and border
            XRect rectText = new XRect();

            foreach (PDFColumn column in pdfColumns)
            {
                var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                xPoint += column.Width;
                column.Rect = rect;
                if (ShowRowHeader)
                {
                    oGraphics.DrawRectangle(pen, rect);

                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, column.Value, rowformat, MiniReciept);
                }
                iCounter += 1;
                if (showPageTotal == false) showPageTotal = column.ShowPageTotal;
                if (showReportTotal == false) showReportTotal = column.ShowReportTotal;
            }

            if (showPageTotal) pageTotalHeight = 14;
            if (ShowRowHeader) yPoint += rowHeight * noOfLinesInHeader;

            //add the rows
            if (_multiRow == false)
                AddTableRows(ref xPoint, ref yPoint, pdf, oGraphics, pdfColumns, oDt, ref listGraphics, emptyRowsCount, ShowRowHeader, saveInk, IsContinuous, MiniReciept, IsDetailedInvoice, isSupplierInvoice);
            else
                AddTableRowsMulti(ref xPoint, ref yPoint, pdf, oGraphics, pdfColumns, oDt, ref listGraphics, emptyRowsCount, ShowRowHeader, saveInk, IsContinuous, MiniReciept);
            rowHeight = pdfColumns[0].Height;
            //add empty rows
            for (int r = 0; r < emptyRowsCount; r++)
            {
                foreach (PDFColumn column in pdfColumns)
                {
                    var rect = column.Rect;
                    rect.Y = yPoint;
                    rect.Height = noOfLinesInRow * column.Height * 0.92f;
                    rectText = column.Rect;
                    rectText.Y = yPoint + padding;
                    rectText.X += padding;
                    rectText.Width -= padding * 2;
                    rectText.Height = noOfLinesInRow * column.Height;
                    oGraphics.DrawRectangle(pen, rect);
                }
                yPoint += rowHeight;
            }

            //add the page totals
            if (showPageTotal && (yPoint + pdfColumns[0].Height) < (oGraphics.PdfPage.Height - footerHeight - 5))
            {
                DrawPageTotal(ref yPoint, pdfColumns, oGraphics);

            }
            //end
            //add report total
            if (showReportTotal)
            {
                rowHeight = pdfColumns[0].Height;
                if (showPageTotal) yPoint += pdfColumns[0].Height;
                xPoint = 5;

                if ((yPoint + pageTotalHeight) > (oGraphics.PdfPage.Height - footerHeight - 5))
                {
                    PdfPage pdfPage = pdf.AddPage();
                    pdfPage.Size = PageSize.A4;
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

                    xPoint = 5;
                    yPoint = headerHeight + 10;
                    rowformat.Alignment = XStringAlignment.Center;
                    rowformat.LineAlignment = XLineAlignment.Center;
                    headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);
                    oGraphics.DrawRectangle(bgColor, headerRect);
                    foreach (PDFColumn column in pdfColumns)
                    {
                        var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                        rectText = new XRect(xPoint, yPoint + pdfColumns[0].Padding, column.Width, rowHeight);
                        xPoint += column.Width;
                        column.Rect = rect;

                        oGraphics.DrawRectangle(pen, rect);
                        //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, column.Value, rowformat, MiniReciept);
                        iCounter += 1;
                    }
                    xPoint = 5;
                    yPoint += rowHeight * noOfLinesInHeader;
                }
                foreach (PDFColumn column in pdfColumns)
                {
                    var rect = new XRect(xPoint, yPoint, column.Width, rowHeight);
                    rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                    xPoint += column.Width;
                    column.Rect = rect;

                    if (column.ShowReportTotal || column.ShowLastRowValue)
                    {
                        if (column.Alignment == PDFColumn.TextAlignment.Left)
                        {
                            rowformat.Alignment = XStringAlignment.Near;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        else if (column.Alignment == PDFColumn.TextAlignment.Center)
                        {
                            rowformat.Alignment = XStringAlignment.Center;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        else if (column.Alignment == PDFColumn.TextAlignment.Right)
                        {
                            rowformat.Alignment = XStringAlignment.Far;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        oGraphics.DrawRectangle(pen, rect);

                        rectText.Y = yPoint + column.Padding;
                        rectText.X += column.Padding;
                        rectText.Width -= column.Padding * 2;
                        rectText.Height = 1 * column.Height * 0.92f;
                        //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                        if (column.ShowReportTotal)
                            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, column.ReportTotal.ToString(), rowformat, MiniReciept);
                        if (column.ShowLastRowValue)
                            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, column.LastRowValue.ToString(), rowformat, MiniReciept);
                    }
                    if (column.ShowPageTotal) column.PageTotal = 0;
                }
                yPoint += rowHeight;
            }
        }

        public void AddTableRows(ref double xPoint, ref double yPoint, PdfDocument pdf, XGraphics oGraphics, List<PDFColumn> pdfColumns, DataTable oDt, ref List<XGraphics> listGraphics, int emptyRowsCount, bool ShowRowHeader, bool saveInk = false, bool IsContinuous = false, bool MiniReciept = false, bool isDetailedInvoice = false, bool IsSupplierInvoice = false)
        {
            int iCounter = 0;
            int noOfLinesInRow = 1;
            int noOfLinesInHeader = 1;
            bool showPageTotal = false;
            bool showReportTotal = false;
            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;
            double rowHeight = pdfColumns[0].Height;
            XRect rectText = new XRect();
            XRect headerRect;
            int tableWidth = 0;
            foreach (PDFColumn column in pdfColumns)
            {
                tableWidth += column.Width;
                if (Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width)) > noOfLinesInHeader)
                {
                    noOfLinesInHeader = Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width));
                }
            }
            XPen pen = new XPen(_borderColor, _borderWidth);

            if (saveInk)
            {
                pen = new XPen(_borderColorLightGray, _borderWidth);
            }
            else
            {
                pen = new XPen(_borderColor, _borderWidth);
            }
            //add the rows
            foreach (DataRow oDr in oDt.Rows)
            {
                //if(isDetailedInvoice && Convert.ToString(oDr.ItemArray.LastOrDefault())=="0")

                xPoint = 5;
                iCounter = 0;
                noOfLinesInRow = GetNoOfLinesInRow(pdfColumns, oDr, Convert.ToInt32(_fontTableRow.Size), oGraphics, _fontTableRow);

                if (isDetailedInvoice && Convert.ToString(oDr.ItemArray.LastOrDefault()) == "0")
                    noOfLinesInRow = 1;

                //if end of page is reached, create new page and add the table row header
                double nextRowHeight = 0;
                if (noOfLinesInRow == 2)
                    nextRowHeight = noOfLinesInRow * pdfColumns[0].Height * 0.82f;
                else if (noOfLinesInRow >= 3)
                    nextRowHeight = noOfLinesInRow * pdfColumns[0].Height * 0.75f;
                else
                    nextRowHeight = pdfColumns[0].Height;

                if (showPageTotal || showReportTotal)
                    nextRowHeight += pdfColumns[0].Height;

                if (yPoint + nextRowHeight > (oGraphics.PdfPage.Height - footerHeight))
                {
                    //draw page total
                    if (showPageTotal) DrawPageTotal(ref yPoint, pdfColumns, oGraphics);

                    PdfPage pdfPage = pdf.AddPage();
                    pdfPage.Size = PageSize.A4;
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

                    xPoint = 5;
                    yPoint = headerHeight + 10;
                    if (IsContinuous)
                    {
                        yPoint = 0;
                    }

                    rowformat.Alignment = XStringAlignment.Center;
                    rowformat.LineAlignment = XLineAlignment.Center;
                    if (ShowRowHeader)
                    {
                        rowHeight = pdfColumns[0].Height;
                        headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);
                        oGraphics.DrawRectangle(bgColor, headerRect);
                        foreach (PDFColumn column in pdfColumns)
                        {
                            var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                            rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                            xPoint += column.Width;
                            column.Rect = rect;

                            oGraphics.DrawRectangle(pen, rect);
                            //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, column.Value, rowformat, MiniReciept);
                            iCounter += 1;
                        }

                        yPoint += rowHeight * noOfLinesInHeader;
                    }
                }
                string strText = "";
                string strColumnName = string.Empty;
                // this is agent visa report pdf
                foreach (PDFColumn column in pdfColumns)
                {


                    strText = oDr[column.DataField].ToString();
                    strColumnName = column.DataField;

                    if (column.IsCurrency) strText = Settings.ConvertToCurrency(strText);

                    var rect = column.Rect;

                    if (IsSupplierInvoice)
                    {
                        if (strColumnName.Equals("GroupCode") && isDetailedInvoice && Convert.ToString(oDr.ItemArray.LastOrDefault()) == "0")
                        {

                            rect.Y = yPoint;
                            rect.Width = xPoint + 514;

                            //rect.Height = column.Height;
                            //rectText.Width -= column.Padding * 2;
                            //rectText.Height = noOfLinesInRow * column.Height;
                        }
                        else
                        {

                            rectText.Height = noOfLinesInRow * column.Height;
                        }


                        if (isDetailedInvoice && Convert.ToString(oDr.ItemArray.LastOrDefault()) ==
                            "0" &&
                             (strColumnName.Equals("Country", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("PAdultQuantity", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("PChildQuantity", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("PAdultRate", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("AdultSubTotal", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("PInfantQuantity", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("PInfantRate", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("InfantSubTotal", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("PTotalVisa", StringComparison.OrdinalIgnoreCase)
                            //|| strColumnName.Equals("debit", StringComparison.OrdinalIgnoreCase)
                            ))

                            //if (strColumnName.Equals("Nationality", StringComparison.OrdinalIgnoreCase) ||
                            //strColumnName.Equals("Adult Qty", StringComparison.OrdinalIgnoreCase))
                            continue;

                        else
                        {
                            if (strColumnName.Equals("GroupCode") && isDetailedInvoice && Convert.ToString(oDr.ItemArray.LastOrDefault()) == "0")
                            {

                                noOfLinesInRow = 1;

                                //rectText = new XRect(xPoint, yPoint + pdfColumns[0].Padding, column.Width, rowHeight);
                                rectText = column.Rect;
                                //xPoint += column.Width;
                                rect.Height = column.Height;
                                rectText.Y = yPoint + column.Padding; ;
                                rectText.X += column.Padding;
                                rectText.Width = xPoint + 519;
                                rectText.Width -= column.Padding * 2;

                                //rectText.Width = column.Width * 12;
                                //rowformat.Alignment = XStringAlignment.Far;
                                //rowformat.LineAlignment = XLineAlignment.Near;
                                //rectText.Height = noOfLinesInRow;


                            }
                            else
                            {
                                rect.Y = yPoint;
                                if (noOfLinesInRow == 2)
                                    rect.Height = noOfLinesInRow * column.Height * 0.82f;
                                else if (noOfLinesInRow >= 3)
                                    rect.Height = noOfLinesInRow * column.Height * 0.75f;
                                else
                                    rect.Height = column.Height;
                                rectText = column.Rect;
                                rectText.Y = yPoint + column.Padding;
                                rectText.X += column.Padding;
                                rectText.Width -= column.Padding * 2;
                                rectText.Height = noOfLinesInRow * column.Height;
                            }
                            //if (!column.GroupRows || oDr[column.GroupField].ToString() =="0")
                            if (!column.GroupRows)
                            {
                                oGraphics.DrawRectangle(pen, rect);
                            }
                            else
                            {
                                if (column.GroupText == oDr[column.GroupField].ToString())
                                {
                                    rect.Y = yPoint - column.Height * (column.GroupCount);
                                    rectText.Y = yPoint - column.Height * (column.GroupCount);
                                    column.GroupCount += 1;
                                    rectText.Y += column.Padding + column.Height * (column.GroupCount / 2);
                                    rect.Height = column.GroupCount * column.Height;
                                    oGraphics.DrawRectangle(pen, XBrushes.White, rect);
                                    strText = column.GroupColumnText;
                                }
                                else
                                {
                                    column.GroupCount = 1;
                                    column.GroupText = oDr[column.GroupField].ToString();
                                    column.GroupColumnText = oDr[column.DataField].ToString();
                                    oGraphics.DrawRectangle(pen, rect);
                                }
                            }
                        }

                    }
                    else
                    {
                        if (strColumnName.Equals("GroupCode") && isDetailedInvoice && Convert.ToString(oDr.ItemArray.LastOrDefault()) == "0")
                        {

                            rect.Y = yPoint;
                            rect.Width = xPoint + 579;

                            //  rect.Height = column.Height;
                            //rectText.Width -= column.Padding * 2;
                            //rectText.Height = noOfLinesInRow * column.Height;
                        }
                        else
                        {

                            rectText.Height = noOfLinesInRow * column.Height;
                        }


                        if (isDetailedInvoice && Convert.ToString(oDr.ItemArray.LastOrDefault()) ==
                            "0" &&
                             (strColumnName.Equals("Country", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("SAdultQuantity", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("SChildQuantity", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("SAdultRate", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("AdultSubTotal", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("SInfantQuantity", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("SInfantRate", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("InfantSubTotal", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("STotalVisa", StringComparison.OrdinalIgnoreCase)
                            || strColumnName.Equals("Debit", StringComparison.OrdinalIgnoreCase)))

                            //if (strColumnName.Equals("Nationality", StringComparison.OrdinalIgnoreCase) ||
                            //strColumnName.Equals("Adult Qty", StringComparison.OrdinalIgnoreCase))
                            continue;

                        else
                        {
                            if (strColumnName.Equals("GroupCode") && isDetailedInvoice && Convert.ToString(oDr.ItemArray.LastOrDefault()) == "0")
                            {

                                noOfLinesInRow = 1;

                                //rectText = new XRect(xPoint, yPoint + pdfColumns[0].Padding, column.Width, rowHeight);
                                rectText = column.Rect;
                                xPoint += column.Width;
                                rect.Height = column.Height;
                                rectText.Y = yPoint + column.Padding; ;
                                rectText.X += column.Padding;
                                rectText.Width = xPoint + 579;
                                //rectText.Width -= column.Padding * 2;

                                //rectText.Width = column.Width * 12;
                                //rowformat.Alignment = XStringAlignment.Far;
                                //rowformat.LineAlignment = XLineAlignment.Near;
                                //rectText.Height = noOfLinesInRow;


                            }
                            else
                            {
                                rect.Y = yPoint;
                                if (noOfLinesInRow == 2)
                                    rect.Height = noOfLinesInRow * column.Height * 0.82f;
                                else if (noOfLinesInRow >= 3)
                                    rect.Height = noOfLinesInRow * column.Height * 0.75f;
                                else
                                    rect.Height = column.Height;
                                rectText = column.Rect;
                                rectText.Y = yPoint + column.Padding;
                                rectText.X += column.Padding;
                                rectText.Width -= column.Padding * 2;
                                rectText.Height = noOfLinesInRow * column.Height;
                            }
                            //if (!column.GroupRows || oDr[column.GroupField].ToString() =="0")
                            if (!column.GroupRows)
                            {
                                oGraphics.DrawRectangle(pen, rect);
                            }
                            else
                            {
                                if (column.GroupText == oDr[column.GroupField].ToString())
                                {
                                    rect.Y = yPoint - column.Height * (column.GroupCount);
                                    rectText.Y = yPoint - column.Height * (column.GroupCount);
                                    column.GroupCount += 1;
                                    rectText.Y += column.Padding + column.Height * (column.GroupCount / 2);
                                    rect.Height = column.GroupCount * column.Height;
                                    oGraphics.DrawRectangle(pen, XBrushes.White, rect);
                                    strText = column.GroupColumnText;
                                }
                                else
                                {
                                    column.GroupCount = 1;
                                    column.GroupText = oDr[column.GroupField].ToString();
                                    column.GroupColumnText = oDr[column.DataField].ToString();
                                    oGraphics.DrawRectangle(pen, rect);
                                }
                            }
                        }
                    }


                    if (column.Alignment == PDFColumn.TextAlignment.Left)
                    {
                        rowformat.Alignment = XStringAlignment.Near;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Center)
                    {
                        rowformat.Alignment = XStringAlignment.Center;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Right)
                    {
                        rowformat.Alignment = XStringAlignment.Far;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, strText, rowformat, MiniReciept);
                    //if (oDt.Columns[1].ColumnName.ToUpper() == "SLNO" && oDr["SLNO"].ToString() != "0")
                    //{
                    //    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    //else if (oDt.Columns[1].ColumnName.ToUpper() != "SLNO")
                    //{
                    //    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    if (column.ShowLastRowValue) column.LastRowValue = oDr[column.DataField].ToString();
                    if (column.ShowLastRowValue) column.LastRowValue = oDr[column.DataField].ToString();
                    //if (oDt.Columns[1].ColumnName.ToUpper() != "SLNO" || (oDt.Columns[1].ColumnName.ToUpper() == "SLNO" && oDr["SLNO"].ToString() != "0"))
                    //{
                    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    iCounter += 1;
                    if (noOfLinesInRow == 2)
                        rowHeight = noOfLinesInRow * column.Height * 0.82f;
                    else if (noOfLinesInRow >= 3)
                        rowHeight = noOfLinesInRow * column.Height * 0.75f;
                    else
                        rowHeight = column.Height;
                }

                yPoint += rowHeight;
            }
        }

        public void AddTableRowsMulti(ref double xPoint, ref double yPoint, PdfDocument pdf, XGraphics oGraphics, List<PDFColumn> pdfColumns, DataTable oDt, ref List<XGraphics> listGraphics, int emptyRowsCount, bool ShowRowHeader, bool saveInk = false, bool IsContinuous = false, bool MiniReciept = false)
        {
            int iCounter = 0;
            int noOfLinesInRow1 = 1;
            int noOfLinesInRow2 = 1;
            int noOfLinesInHeader = 1;
            bool showPageTotal = false;
            bool showReportTotal = false;
            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;
            double rowHeight = pdfColumns[0].Height;
            double rowHeight1 = pdfColumns[0].Height;
            double rowHeight2 = pdfColumns[0].Height;
            XRect rectText = new XRect();
            XRect headerRect;
            int tableWidth = 0;
            foreach (PDFColumn column in pdfColumns)
            {
                tableWidth += column.Width;
                if (Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width)) > noOfLinesInHeader)
                {
                    noOfLinesInHeader = Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width));
                }
            }
            XPen pen = new XPen(_borderColor, _borderWidth);

            if (saveInk)
            {
                pen = new XPen(_borderColorLightGray, _borderWidth);
            }
            else
            {
                pen = new XPen(_borderColor, _borderWidth);
            }
            //add the rows
            foreach (DataRow oDr in oDt.Rows)
            {
                xPoint = 5;
                iCounter = 0;
                noOfLinesInRow1 = GetNoOfLinesInRow1(pdfColumns, oDr, Convert.ToInt32(_fontTableRow.Size), oGraphics, _fontTableRow);
                noOfLinesInRow2 = GetNoOfLinesInRow2(pdfColumns, oDr, Convert.ToInt32(_fontTableRow.Size), oGraphics, _fontTableRow);
                //if end of page is reached, create new page and add the table row header
                double nextRowHeight = 0;
                if (noOfLinesInRow1 == 2)
                    rowHeight1 = noOfLinesInRow1 * pdfColumns[0].Height * 0.82f;
                else if (noOfLinesInRow1 >= 3)
                    rowHeight1 = noOfLinesInRow1 * pdfColumns[0].Height * 0.65f;
                else
                    rowHeight1 = pdfColumns[0].Height;

                if (noOfLinesInRow2 == 2)
                    rowHeight2 = noOfLinesInRow2 * pdfColumns[0].Height * 0.82f;
                else if (noOfLinesInRow2 >= 3)
                    rowHeight2 = noOfLinesInRow2 * pdfColumns[0].Height * 0.65f;
                else
                    rowHeight2 = pdfColumns[0].Height;

                nextRowHeight = rowHeight1 + rowHeight2;
                if (showPageTotal || showReportTotal)
                    nextRowHeight += pdfColumns[0].Height;

                if (yPoint + nextRowHeight > (oGraphics.PdfPage.Height - footerHeight))
                {
                    //draw page total
                    if (showPageTotal) DrawPageTotal(ref yPoint, pdfColumns, oGraphics);

                    PdfPage pdfPage = pdf.AddPage();
                    pdfPage.Size = PageSize.A4;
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

                    xPoint = 5;
                    yPoint = headerHeight + 10;
                    if (IsContinuous)
                    {
                        yPoint = 0;
                    }

                    rowformat.Alignment = XStringAlignment.Center;
                    rowformat.LineAlignment = XLineAlignment.Center;
                    if (ShowRowHeader)
                    {
                        rowHeight = pdfColumns[0].Height;
                        headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);
                        oGraphics.DrawRectangle(bgColor, headerRect);
                        foreach (PDFColumn column in pdfColumns)
                        {
                            var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                            rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                            xPoint += column.Width;
                            column.Rect = rect;

                            oGraphics.DrawRectangle(pen, rect);
                            //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, column.Value, rowformat, MiniReciept);
                            iCounter += 1;
                        }

                        yPoint += rowHeight * noOfLinesInHeader;
                    }
                }
                string strText = "";
                foreach (PDFColumn column in pdfColumns)
                {
                    strText = oDr[column.DataField].ToString();
                    if (column.IsCurrency) strText = Settings.ConvertToCurrency(strText);
                    var rect = column.Rect;
                    rect.Y = yPoint;
                    if (column.DataField1 == "")
                        rect.Height = nextRowHeight;
                    else
                        rect.Height = rowHeight1;
                    rectText = column.Rect;
                    rectText.Y = yPoint + column.Padding;
                    rectText.X += column.Padding;
                    rectText.Width -= column.Padding * 2;
                    if (column.DataField1 == "")
                        rectText.Height = nextRowHeight;
                    else
                        rectText.Height = rowHeight1;
                    //if (!column.GroupRows || oDr[column.GroupField].ToString() =="0")
                    oGraphics.DrawRectangle(pen, rect);

                    if (column.Alignment == PDFColumn.TextAlignment.Left)
                    {
                        rowformat.Alignment = XStringAlignment.Near;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Center)
                    {
                        rowformat.Alignment = XStringAlignment.Center;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Right)
                    {
                        rowformat.Alignment = XStringAlignment.Far;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    //1stRow
                    if (column.DataField1 == "")
                    {
                        rectText.Y = rectText.Y + (nextRowHeight / 2) - 8;
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, strText, rowformat, MiniReciept);
                    }
                    else
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, strText, rowformat, MiniReciept);

                    //2nd row
                    if (column.DataField1 != "")
                    {
                        strText = oDr[column.DataField1].ToString();
                        rect.Y = yPoint + rowHeight1;
                        rect.Height = rowHeight2;
                        oGraphics.DrawRectangle(pen, rect);

                        rectText.Y = yPoint + column.Padding + rowHeight1;
                        rectText.Height = rowHeight2;
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, strText, rowformat, MiniReciept);
                    }
                    //if (oDt.Columns[1].ColumnName.ToUpper() == "SLNO" && oDr["SLNO"].ToString() != "0")
                    //{
                    //    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    //else if (oDt.Columns[1].ColumnName.ToUpper() != "SLNO")
                    //{
                    //    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    if (column.ShowLastRowValue) column.LastRowValue = oDr[column.DataField].ToString();
                    if (column.ShowLastRowValue) column.LastRowValue = oDr[column.DataField].ToString();
                    //if (oDt.Columns[1].ColumnName.ToUpper() != "SLNO" || (oDt.Columns[1].ColumnName.ToUpper() == "SLNO" && oDr["SLNO"].ToString() != "0"))
                    //{
                    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    iCounter += 1;
                }

                yPoint += nextRowHeight;
            }
        }

        private void BuildTabularAreaTwo(ref double xPoint, ref double yPoint, PdfDocument pdf, XGraphics oGraphics, List<PDFColumn> pdfColumns, DataTable oDt, ref List<XGraphics> listGraphics, int emptyRowsCount, bool ShowRowHeader, bool saveInk = false, bool IsContinuous = false, bool MiniReciept = false, int tableCounter = 0)
        {
            if (_language == Language.Arabic)
            {
                pdfColumns.Reverse();
            }
            List<XRect> columnRects = new List<XRect>();

            XPen pen = new XPen(_borderColor, _borderWidth);

            if (saveInk)
            {
                pen = new XPen(_borderColorLightGray, _borderWidth);
            }
            else
            {
                pen = new XPen(_borderColor, _borderWidth);
            }



            int padding = pdfColumns[0].Padding;
            double rowHeight = pdfColumns[0].Height;
            double pageTotalHeight = 0;

            int iCounter = 0;
            int noOfLinesInRow = 1;
            double noOfLinesInHeader = 1;
            int tableWidth = 0;
            bool showPageTotal = false;
            bool showReportTotal = false;
            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            iCounter = 0;
            noOfLinesInRow = 1;
            noOfLinesInHeader = 1;
            tableWidth = 0;
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            //calcualte the no of lines requried in header
            foreach (PDFColumn column in pdfColumns)
            {
                tableWidth += column.Width;
                if (Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width)) > noOfLinesInHeader)
                {
                    noOfLinesInHeader = Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width));
                }
            }

            if (_language == Language.Arabic && noOfLinesInHeader > 1)
            {
                noOfLinesInHeader = noOfLinesInHeader * 0.75;
            }

            //color the header row
            var headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);


            if (saveInk)
            {
                //bgColor = bgColorWT;
                //_ColorTableHeader = _ColorTableHeaderLightGray;
                //_ColorTableRow = _ColorTableRowLightGray;
                _fillColor = _fillColorLightGray;
            }

            if (ShowRowHeader)
                oGraphics.DrawRectangle(bgColor, headerRect);

            //add the header column names and border
            XRect rectText = new XRect();

            foreach (PDFColumn column in pdfColumns)
            {
                var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                xPoint += column.Width;
                column.Rect = rect;
                if (ShowRowHeader)
                {
                    oGraphics.DrawRectangle(pen, rect);

                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, column.Value, rowformat, MiniReciept);
                }
                iCounter += 1;
                if (showPageTotal == false) showPageTotal = column.ShowPageTotal;
                if (showReportTotal == false) showReportTotal = column.ShowReportTotal;
            }

            if (showPageTotal) pageTotalHeight = 14;
            if (ShowRowHeader) yPoint += rowHeight * noOfLinesInHeader;

            //add the rows
            foreach (DataRow oDr in oDt.Rows)
            {
                xPoint = 5;
                iCounter = 0;
                noOfLinesInRow = GetNoOfLinesInRow(pdfColumns, oDr, 8, oGraphics, _fontTableRow);
                //if end of page is reached, create new page and add the table row header
                double nextRowHeight = 0;
                if (noOfLinesInRow == 2)
                    nextRowHeight = noOfLinesInRow * pdfColumns[0].Height * 0.82f;
                else if (noOfLinesInRow >= 3)
                    nextRowHeight = noOfLinesInRow * pdfColumns[0].Height * 0.75f;
                else
                    nextRowHeight = pdfColumns[0].Height;

                if (showPageTotal || showReportTotal)
                    nextRowHeight += pdfColumns[0].Height;

                if (yPoint + nextRowHeight > (oGraphics.PdfPage.Height - footerHeight))
                {
                    //draw page total
                    if (showPageTotal) DrawPageTotal(ref yPoint, pdfColumns, oGraphics);
                    xPoint = 5;
                    yPoint = headerHeight + 10;

                    if (tableCounter == 2)
                    {
                        xPoint = (pdf.Pages[0].Width / 2) + 10;
                        int x = 0;
                        foreach (XGraphics xGraphic in listGraphics)
                        {
                            if (oGraphics == xGraphic)
                            {
                                if ((x + 1) < listGraphics.Count)
                                    oGraphics = listGraphics[x + 1];
                                else
                                    tableCounter = 1;
                                break;
                            }

                            x += 1;
                        }
                    }

                    if (tableCounter == 1)
                    {
                        PdfPage pdfPage = pdf.AddPage();
                        pdfPage.Size = PageSize.A4;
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
                    }


                    if (IsContinuous)
                    {
                        yPoint = 0;
                    }

                    rowformat.Alignment = XStringAlignment.Center;
                    rowformat.LineAlignment = XLineAlignment.Center;
                    if (ShowRowHeader)
                    {
                        headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);
                        oGraphics.DrawRectangle(bgColor, headerRect);
                        foreach (PDFColumn column in pdfColumns)
                        {
                            var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                            rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                            xPoint += column.Width;
                            column.Rect = rect;

                            oGraphics.DrawRectangle(pen, rect);
                            //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, column.Value, rowformat, MiniReciept);
                            iCounter += 1;
                        }

                        yPoint += rowHeight * noOfLinesInHeader;
                    }
                }
                string strText = "";
                foreach (PDFColumn column in pdfColumns)
                {
                    strText = oDr[column.DataField].ToString();
                    if (column.IsCurrency) strText = Settings.ConvertToCurrency(strText);
                    var rect = column.Rect;
                    rect.Y = yPoint;
                    if (noOfLinesInRow == 2)
                        rect.Height = noOfLinesInRow * column.Height * 0.82f;
                    else if (noOfLinesInRow >= 3)
                        rect.Height = noOfLinesInRow * column.Height * 0.75f;
                    else
                        rect.Height = column.Height;
                    rectText = column.Rect;
                    rectText.Y = yPoint + column.Padding;
                    rectText.X += column.Padding;
                    rectText.Width -= column.Padding * 2;
                    rectText.Height = noOfLinesInRow * column.Height;
                    //if (!column.GroupRows || oDr[column.GroupField].ToString() =="0")
                    if (!column.GroupRows)
                    {
                        if (strText != "")
                            oGraphics.DrawRectangle(pen, rect);
                    }
                    else
                    {
                        if (column.GroupText == oDr[column.GroupField].ToString())
                        {
                            rect.Y = yPoint - column.Height * (column.GroupCount);
                            rectText.Y = yPoint - column.Height * (column.GroupCount);
                            column.GroupCount += 1;
                            rectText.Y += column.Padding + column.Height * (column.GroupCount / 2);
                            rect.Height = column.GroupCount * column.Height;
                            oGraphics.DrawRectangle(pen, XBrushes.White, rect);
                            strText = column.GroupColumnText;
                        }
                        else
                        {
                            column.GroupCount = 1;
                            column.GroupText = oDr[column.GroupField].ToString();
                            column.GroupColumnText = oDr[column.DataField].ToString();
                            oGraphics.DrawRectangle(pen, rect);
                        }
                    }
                    if (column.Alignment == PDFColumn.TextAlignment.Left)
                    {
                        rowformat.Alignment = XStringAlignment.Near;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Center)
                    {
                        rowformat.Alignment = XStringAlignment.Center;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Right)
                    {
                        rowformat.Alignment = XStringAlignment.Far;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, strText, rowformat, MiniReciept);
                    //if (oDt.Columns[1].ColumnName.ToUpper() == "SLNO" && oDr["SLNO"].ToString() != "0")
                    //{
                    //    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    //else if (oDt.Columns[1].ColumnName.ToUpper() != "SLNO")
                    //{
                    //    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    if (column.ShowLastRowValue) column.LastRowValue = oDr[column.DataField].ToString();
                    if (column.ShowLastRowValue) column.LastRowValue = oDr[column.DataField].ToString();
                    //if (oDt.Columns[1].ColumnName.ToUpper() != "SLNO" || (oDt.Columns[1].ColumnName.ToUpper() == "SLNO" && oDr["SLNO"].ToString() != "0"))
                    //{
                    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    //}
                    iCounter += 1;
                    if (noOfLinesInRow == 2)
                        rowHeight = noOfLinesInRow * column.Height * 0.82f;
                    else if (noOfLinesInRow >= 3)
                        rowHeight = noOfLinesInRow * column.Height * 0.75f;
                    else
                        rowHeight = column.Height;
                }

                yPoint += rowHeight;
            }

            rowHeight = pdfColumns[0].Height;
            //add empty rows
            for (int r = 0; r < emptyRowsCount; r++)
            {
                foreach (PDFColumn column in pdfColumns)
                {
                    var rect = column.Rect;
                    rect.Y = yPoint;
                    rect.Height = noOfLinesInRow * column.Height * 0.92f;
                    rectText = column.Rect;
                    rectText.Y = yPoint + padding;
                    rectText.X += padding;
                    rectText.Width -= padding * 2;
                    rectText.Height = noOfLinesInRow * column.Height;
                    oGraphics.DrawRectangle(pen, rect);
                }
                yPoint += rowHeight;
            }

            //add the page totals
            if (showPageTotal && (yPoint + pdfColumns[0].Height) < (oGraphics.PdfPage.Height - footerHeight - 5))
            {
                DrawPageTotal(ref yPoint, pdfColumns, oGraphics);

            }
            //end
            //add report total
            if (showReportTotal)
            {
                rowHeight = pdfColumns[0].Height;
                if (showPageTotal) yPoint += pdfColumns[0].Height;
                xPoint = 5;

                if ((yPoint + pageTotalHeight) > (oGraphics.PdfPage.Height - footerHeight - 5))
                {
                    PdfPage pdfPage = pdf.AddPage();
                    pdfPage.Size = PageSize.A4;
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

                    xPoint = 5;
                    yPoint = headerHeight + 10;
                    rowformat.Alignment = XStringAlignment.Center;
                    rowformat.LineAlignment = XLineAlignment.Center;
                    headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);
                    oGraphics.DrawRectangle(bgColor, headerRect);
                    foreach (PDFColumn column in pdfColumns)
                    {
                        var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                        rectText = new XRect(xPoint, yPoint + pdfColumns[0].Padding, column.Width, rowHeight);
                        xPoint += column.Width;
                        column.Rect = rect;

                        oGraphics.DrawRectangle(pen, rect);
                        //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, column.Value, rowformat, MiniReciept);
                        iCounter += 1;
                    }
                    xPoint = 5;
                    yPoint += rowHeight * noOfLinesInHeader;
                }
                foreach (PDFColumn column in pdfColumns)
                {
                    var rect = new XRect(xPoint, yPoint, column.Width, rowHeight);
                    rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                    xPoint += column.Width;
                    column.Rect = rect;

                    if (column.ShowReportTotal || column.ShowLastRowValue)
                    {
                        if (column.Alignment == PDFColumn.TextAlignment.Left)
                        {
                            rowformat.Alignment = XStringAlignment.Near;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        else if (column.Alignment == PDFColumn.TextAlignment.Center)
                        {
                            rowformat.Alignment = XStringAlignment.Center;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        else if (column.Alignment == PDFColumn.TextAlignment.Right)
                        {
                            rowformat.Alignment = XStringAlignment.Far;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        oGraphics.DrawRectangle(pen, rect);

                        rectText.Y = yPoint + column.Padding;
                        rectText.X += column.Padding;
                        rectText.Width -= column.Padding * 2;
                        rectText.Height = 1 * column.Height * 0.92f;
                        //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                        if (column.ShowReportTotal)
                            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, column.ReportTotal.ToString(), rowformat, MiniReciept);
                        if (column.ShowLastRowValue)
                            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, column.LastRowValue.ToString(), rowformat, MiniReciept);
                    }
                    if (column.ShowPageTotal) column.PageTotal = 0;
                }
                yPoint += rowHeight;
            }
        }

        private void BuildTabularTitle(ref double xPoint, ref double yPoint, XGraphics oGraphics, TableRow row, bool saveInk)
        {

            double width = 0;
            double rowHeight = 0;
            xPoint = 5;
            foreach (PDFColumn column in row.Columns)
            {
                width += column.Width;
                rowHeight = column.Height;
            }

            var rect = new XRect(xPoint, yPoint, width, rowHeight);
            var rectText = new XRect(xPoint, yPoint, width, rowHeight);
            xPoint += width;
            oGraphics.DrawRectangle(bgColor, rect);
            XPen pen = new XPen(_borderColor, _borderWidth);
            oGraphics.DrawRectangle(pen, rect);

            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            if (saveInk)
            {
                _ColorTableHeader = _ColorTableHeaderLightGray;
            }

            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, row.Title, rowformat);
            yPoint += rowHeight;
        }

        private void BuildNotesArea(ref double xPoint, ref double yPoint, PdfDocument pdf, XGraphics oGraphics, ref List<XGraphics> listGraphics, List<Notes> notes)
        {
            XPen pen = new XPen(_borderColor, _borderWidth);
            //pen.Overprint = false;

            XRect rectContainer = new XRect();
            XRect rectText = new XRect();

            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Center;
            format.LineAlignment = XLineAlignment.Center;

            XStringFormat columnformat = new XStringFormat();
            columnformat.Alignment = XStringAlignment.Center;
            columnformat.LineAlignment = XLineAlignment.Center;

            int noOfLines = 0;
            int noOfLinesChecker = 0;
            double posX = xPoint;

            double width = 0;
            double rowHeight = 14;
            if (oGraphics.PdfPage.Orientation == PageOrientation.Portrait)
            {
                width = 570;
            }
            else
            {
                width = 830;
            }

            //get the height required 
            double heightRequired = 0;
            foreach (Notes note in notes)
            {
                if (note.ShowTitle)
                {
                    heightRequired += 18;
                }

                foreach (NotesRow row in note.rows)
                {
                    posX = xPoint;
                    noOfLines = 1;
                    noOfLines = GetNoOfLinesRequired(row.Text, width, oGraphics, _fontTableRow);
                    heightRequired += rowHeight * noOfLines;
                }

                heightRequired += note.SpaceAfterTable;
            }

            if (yPoint + heightRequired > (oGraphics.PdfPage.Height - footerHeight))
            {
                AddPage(ref xPoint, ref yPoint, pdf, ref listGraphics);
                oGraphics = listGraphics[listGraphics.Count - 1];
            }

            foreach (Notes note in notes)
            {
                if (note.ShowTitle)
                {
                    BuildNotesTitle(ref xPoint, ref yPoint, oGraphics, note);
                    yPoint += note.rows[0].Padding;
                }

                double startPos = yPoint - note.rows[0].Padding;
                int noOfLinesTaken = 0;
                foreach (NotesRow row in note.rows)
                {
                    posX = xPoint;
                    noOfLines = 1;
                    noOfLines = GetNoOfLinesRequired(row.Text, width, oGraphics, _fontTableRow);
                    noOfLinesTaken += noOfLines;
                    if (row.Alignment == NotesRow.TextAlignment.Left)
                    {
                        columnformat.Alignment = XStringAlignment.Near;
                        columnformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (row.Alignment == NotesRow.TextAlignment.Center)
                    {
                        columnformat.Alignment = XStringAlignment.Center;
                        columnformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (row.Alignment == NotesRow.TextAlignment.Right)
                    {
                        columnformat.Alignment = XStringAlignment.Far;
                        columnformat.LineAlignment = XLineAlignment.Near;
                    }

                    rectText = new XRect(posX + row.Padding, yPoint, width - row.Padding * 2, rowHeight);
                    if (note.Title.ToLower() == "bank details")
                        DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableRow, rectText, row.Text, columnformat);
                    else
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, row.Text, columnformat);
                    yPoint += rowHeight * noOfLines;
                }

                var rect = new XRect(xPoint, startPos, width, rowHeight * noOfLinesTaken + note.rows[0].Padding);
                oGraphics.DrawRectangle(pen, rect);

                yPoint += note.SpaceAfterTable;
            }
        }

        private void BuildNotesTitle(ref double xPoint, ref double yPoint, XGraphics oGraphics, Notes note)
        {
            double width = 0;
            double rowHeight = 18;
            xPoint = 5;
            if (oGraphics.PdfPage.Orientation == PageOrientation.Portrait)
            {
                width = 570;
            }
            else
            {
                width = 830;
            }


            var rect = new XRect(xPoint, yPoint, width, rowHeight);
            var rectText = new XRect(xPoint, yPoint, width, rowHeight);
            oGraphics.DrawRectangle(bgColor, rect);
            XPen pen = new XPen(_borderColor, _borderWidth);
            oGraphics.DrawRectangle(pen, rect);

            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, note.Title, rowformat);
            yPoint += rowHeight;
        }

        private void BuildSignatureArea(ref double xPoint, ref double yPoint, PdfDocument pdf, XGraphics oGraphics, ref List<XGraphics> listGraphics)
        {
            double width = 0;
            double rowHeight = 16;
            xPoint = 5;
            if (oGraphics.PdfPage.Orientation == PageOrientation.Portrait)
            {
                width = 570;
            }
            else
            {
                width = 830;
            }
            int heightRequired = 42;
            if (yPoint + heightRequired > (oGraphics.PdfPage.Height - footerHeight))
            {
                AddPage(ref xPoint, ref yPoint, pdf, ref listGraphics);
                oGraphics = listGraphics[listGraphics.Count - 1];
            }

            width = width - 220;
            yPoint += 10;
            var rect = new XRect(xPoint, yPoint, width, rowHeight);
            var rectText = new XRect(xPoint, yPoint, width, rowHeight);
            //oGraphics.DrawRectangle(bgColor, rect);
            XPen pen = new XPen(_borderColor, _borderWidth);
            //oGraphics.DrawRectangle(pen, rect);

            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Near;
            rowformat.LineAlignment = XLineAlignment.Center;

            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Name : " + SignatoryName, rowformat);
            yPoint += rowHeight;

            rectText = new XRect(xPoint, yPoint, width, rowHeight);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Signature : ", rowformat);
            rowformat.Alignment = XStringAlignment.Far;
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Stamp : ", rowformat);
            yPoint += rowHeight;
        }
        private void BuildSignatureArea_LedgerReport(ref double xPoint, ref double yPoint, PdfDocument pdf, XGraphics oGraphics, ref List<XGraphics> listGraphics)
        {
            double width = 0;
            double rowHeight = 16;
            xPoint = 70;
            if (oGraphics.PdfPage.Orientation == PageOrientation.Portrait)
            {
                width = 570;
            }
            else
            {
                width = 830;
            }
            int heightRequired = 42;
            if (yPoint + heightRequired > (oGraphics.PdfPage.Height - footerHeight))
            {
                AddPage(ref xPoint, ref yPoint, pdf, ref listGraphics);
                oGraphics = listGraphics[listGraphics.Count - 1];
            }

            width = width - 220;
            yPoint += 50;
            var rect = new XRect(xPoint, yPoint, width, rowHeight);
            var rectText = new XRect(xPoint, yPoint, width, rowHeight);
            //oGraphics.DrawRectangle(bgColor, rect);
            XPen pen = new XPen(_borderColor, _borderWidth);
            //oGraphics.DrawRectangle(pen, rect);

            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Near;
            rowformat.LineAlignment = XLineAlignment.Center;
            if (_language == Language.English)
            {
                DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Accountant " + SignatoryName, rowformat);
                yPoint += rowHeight;

                rowformat.Alignment = XStringAlignment.Far;
                DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Accountant Manager ", rowformat);
                yPoint += rowHeight;
            }
            else
            {
                DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "المحاسب" + SignatoryName, rowformat);
                yPoint += rowHeight;

                rowformat.Alignment = XStringAlignment.Far;
                DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "مدير الحسابات", rowformat);
                yPoint += rowHeight;
            }

        }
        private void BuildTabularArea_Voucher(ref double xPoint, ref double yPoint, PdfDocument pdf, XGraphics oGraphics, List<PDFColumn> pdfColumns, DataTable oDt, ref List<XGraphics> listGraphics, int emptyRowsCount)
        {
            if (_language == Language.Arabic)
            {
                pdfColumns.Reverse();
            }
            List<XRect> columnRects = new List<XRect>();
            XPen pen = new XPen(_borderColor, _borderWidth);
            int padding = pdfColumns[0].Padding;
            double rowHeight = pdfColumns[0].Height;
            double pageTotalHeight = 0;

            int iCounter = 0;
            int noOfLinesInRow = 1;
            int noOfLinesInHeader = 1;
            int tableWidth = 0;
            bool showPageTotal = false;
            bool showReportTotal = false;
            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            iCounter = 0;
            noOfLinesInRow = 1;
            noOfLinesInHeader = 1;
            tableWidth = 0;
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            //calcualte the no of lines requried in header
            foreach (PDFColumn column in pdfColumns)
            {
                tableWidth += column.Width;
                if (Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width)) > noOfLinesInHeader)
                {
                    noOfLinesInHeader = Convert.ToInt32(Math.Ceiling(oGraphics.MeasureString(column.Value, _fontTableHeader).Width / column.Width));
                }
            }

            //color the header row
            var headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);
            oGraphics.DrawRectangle(bgColor, headerRect);

            //add the header column names and border
            XRect rectText = new XRect();
            foreach (PDFColumn column in pdfColumns)
            {
                var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                xPoint += column.Width;
                column.Rect = rect;

                oGraphics.DrawRectangle(pen, rect);

                DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, column.Value, rowformat);
                iCounter += 1;
                if (showPageTotal == false) showPageTotal = column.ShowPageTotal;
                if (showReportTotal == false) showReportTotal = column.ShowReportTotal;
            }

            if (showPageTotal) pageTotalHeight = 14;
            xPoint = 0;
            yPoint += rowHeight * noOfLinesInHeader;
            iCounter = 0;
            string strText = "";
            //add the rows
            foreach (DataRow oDr in oDt.Rows)
            {
                xPoint = 5;
                iCounter = 0;
                noOfLinesInRow = GetNoOfLinesInRow(pdfColumns, oDr, 8, oGraphics, _fontTableRow);
                //if end of page is reached, create new page and add the table row header
                double nextRowHeight = 0;
                if (noOfLinesInRow == 2)
                    nextRowHeight = noOfLinesInRow * pdfColumns[0].Height * 0.82f;
                else if (noOfLinesInRow >= 3)
                    nextRowHeight = noOfLinesInRow * pdfColumns[0].Height * 0.75f;
                else
                    nextRowHeight = pdfColumns[0].Height;

                if (showPageTotal)
                    nextRowHeight += pdfColumns[0].Height;

                if (yPoint + rowHeight + nextRowHeight > (oGraphics.PdfPage.Height - footerHeight))
                {
                    //draw page total
                    if (showPageTotal) DrawPageTotal(ref yPoint, pdfColumns, oGraphics);

                    PdfPage pdfPage = pdf.AddPage();
                    pdfPage.Size = PageSize.A4;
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

                    xPoint = 5;
                    yPoint = headerHeight + 10;

                    rowformat.Alignment = XStringAlignment.Center;
                    rowformat.LineAlignment = XLineAlignment.Center;

                    headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);
                    oGraphics.DrawRectangle(bgColor, headerRect);
                    foreach (PDFColumn column in pdfColumns)
                    {
                        var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                        rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                        xPoint += column.Width;
                        column.Rect = rect;

                        oGraphics.DrawRectangle(pen, rect);
                        //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                        DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, column.Value, rowformat);
                        iCounter += 1;
                    }

                    yPoint += rowHeight * noOfLinesInHeader;
                    iCounter = 0;
                }

                foreach (PDFColumn column in pdfColumns)
                {
                    var rect = column.Rect;
                    rect.Y = yPoint;
                    if (noOfLinesInRow == 2)
                        rect.Height = noOfLinesInRow * column.Height * 0.82f;
                    else if (noOfLinesInRow >= 3)
                        rect.Height = noOfLinesInRow * column.Height * 0.75f;
                    else
                        rect.Height = column.Height;
                    rectText = column.Rect;
                    rectText.Y = yPoint + column.Padding;
                    rectText.X += column.Padding;
                    rectText.Width -= column.Padding * 2;
                    rectText.Height = noOfLinesInRow * column.Height;
                    oGraphics.DrawRectangle(pen, rect);
                    if (column.Alignment == PDFColumn.TextAlignment.Left)
                    {
                        rowformat.Alignment = XStringAlignment.Near;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Center)
                    {
                        rowformat.Alignment = XStringAlignment.Center;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Right)
                    {
                        rowformat.Alignment = XStringAlignment.Far;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    strText = oDr[column.DataField].ToString();
                    if (column.IsCurrency) strText = Settings.ConvertToCurrency(strText);
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, strText, rowformat);
                    if (column.ShowPageTotal) column.PageTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    if (column.ShowReportTotal) column.ReportTotal += Convert.ToDecimal(oDr[column.DataField].ToString());
                    iCounter += 1;
                    if (noOfLinesInRow == 2)
                        rowHeight = noOfLinesInRow * column.Height * 0.82f;
                    else if (noOfLinesInRow >= 3)
                        rowHeight = noOfLinesInRow * column.Height * 0.75f;
                    else
                        rowHeight = column.Height;
                }

                yPoint += rowHeight;


                //description Row
                var rectDesc = new XRect(5, yPoint, 585, rowHeight);
                var rectDescH = new XRect(5, yPoint, 60, rowHeight);
                var rectDescD = new XRect(65, yPoint, 520, rowHeight);

                oGraphics.DrawRectangle(pen, rectDesc);

                rowformat.Alignment = XStringAlignment.Far;
                rowformat.LineAlignment = XLineAlignment.Center;
                if (_language == Language.English)
                {
                    rowformat.Alignment = XStringAlignment.Far;
                    rowformat.LineAlignment = XLineAlignment.Center;
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectDescH, "Description : ", rowformat);
                    rowformat.Alignment = XStringAlignment.Near;
                }
                else
                {
                    rectDescH = new XRect(540, yPoint, 40, rowHeight);
                    rectDescD = new XRect(5, yPoint, 530, rowHeight);
                    rowformat.Alignment = XStringAlignment.Near;
                    rowformat.LineAlignment = XLineAlignment.Center;
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectDescH, "البيان : ", rowformat);
                    rowformat.Alignment = XStringAlignment.Far;
                }


                DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectDescD, oDr["Description"].ToString(), rowformat);

                yPoint += rowHeight;
            }

            rowHeight = pdfColumns[0].Height;
            //add empty rows
            for (int r = 0; r < emptyRowsCount; r++)
            {
                foreach (PDFColumn column in pdfColumns)
                {
                    var rect = column.Rect;
                    rect.Y = yPoint;
                    rect.Height = noOfLinesInRow * column.Height * 0.92f;
                    rectText = column.Rect;
                    rectText.Y = yPoint + padding;
                    rectText.X += padding;
                    rectText.Width -= padding * 2;
                    rectText.Height = noOfLinesInRow * column.Height;
                    oGraphics.DrawRectangle(pen, rect);
                }
                yPoint += rowHeight;
            }

            //add the page totals
            if (showPageTotal && (yPoint + pdfColumns[0].Height) < (oGraphics.PdfPage.Height - footerHeight - 5))
            {
                DrawPageTotal(ref yPoint, pdfColumns, oGraphics);
            }
            //end
            //add report total
            if (showReportTotal)
            {
                rowHeight = pdfColumns[0].Height;
                xPoint = 5;
                yPoint += rowHeight;

                if ((yPoint + pageTotalHeight) > (oGraphics.PdfPage.Height - footerHeight - 5))
                {
                    PdfPage pdfPage = pdf.AddPage();
                    pdfPage.Size = PageSize.A4;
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

                    xPoint = 5;
                    yPoint = headerHeight + 10;
                    rowformat.Alignment = XStringAlignment.Center;
                    rowformat.LineAlignment = XLineAlignment.Center;
                    headerRect = new XRect(xPoint, yPoint, tableWidth, rowHeight * noOfLinesInHeader);
                    oGraphics.DrawRectangle(bgColor, headerRect);
                    foreach (PDFColumn column in pdfColumns)
                    {
                        var rect = new XRect(xPoint, yPoint, column.Width, rowHeight * noOfLinesInHeader);
                        rectText = new XRect(xPoint, yPoint + pdfColumns[0].Padding, column.Width, rowHeight);
                        xPoint += column.Width;
                        column.Rect = rect;

                        oGraphics.DrawRectangle(pen, rect);
                        //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, column.Value, rowformat);
                        iCounter += 1;
                    }
                    xPoint = 5;
                    yPoint += rowHeight * noOfLinesInHeader;
                }
                foreach (PDFColumn column in pdfColumns)
                {
                    var rect = new XRect(xPoint, yPoint, column.Width, rowHeight);
                    rectText = new XRect(xPoint, yPoint, column.Width, rowHeight);
                    xPoint += column.Width;
                    column.Rect = rect;

                    if (column.ShowPageTotal)
                    {
                        if (column.Alignment == PDFColumn.TextAlignment.Left)
                        {
                            rowformat.Alignment = XStringAlignment.Near;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        else if (column.Alignment == PDFColumn.TextAlignment.Center)
                        {
                            rowformat.Alignment = XStringAlignment.Center;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        else if (column.Alignment == PDFColumn.TextAlignment.Right)
                        {
                            rowformat.Alignment = XStringAlignment.Far;
                            rowformat.LineAlignment = XLineAlignment.Near;
                        }
                        oGraphics.DrawRectangle(pen, rect);

                        rectText.Y = yPoint + column.Padding;
                        rectText.X += column.Padding;
                        rectText.Width -= column.Padding * 2;
                        rectText.Height = 1 * column.Height * 0.92f;
                        //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, Settings.ConvertToCurrency(column.ReportTotal.ToString()), rowformat);
                    }
                    if (column.ShowPageTotal) column.PageTotal = 0;
                }
            }
        }

        public void DrawPageTotal(ref double yPoint, List<PDFColumn> pdfColumns, XGraphics oGraphics)
        {
            double xPoint = 5;
            XRect rectText = new XRect();
            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;
            XPen pen = new XPen(_borderColor, _borderWidth);
            foreach (PDFColumn column in pdfColumns)
            {
                var rect = new XRect(xPoint, yPoint, column.Width, column.Height);
                rectText = new XRect(xPoint, yPoint, column.Width, column.Height);
                xPoint += column.Width;
                column.Rect = rect;

                if (column.ShowPageTotal || column.ShowLastRowValue)
                {
                    if (column.Alignment == PDFColumn.TextAlignment.Left)
                    {
                        rowformat.Alignment = XStringAlignment.Near;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Center)
                    {
                        rowformat.Alignment = XStringAlignment.Center;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    else if (column.Alignment == PDFColumn.TextAlignment.Right)
                    {
                        rowformat.Alignment = XStringAlignment.Far;
                        rowformat.LineAlignment = XLineAlignment.Near;
                    }
                    oGraphics.DrawRectangle(pen, rect);

                    rectText.Y = yPoint + column.Padding;
                    rectText.X += column.Padding;
                    rectText.Width -= column.Padding * 2;
                    rectText.Height = 1 * column.Height;
                    //oGraphics.DrawString(column.Value, font_header, XBrushes.Black, rect, format);
                    if (column.ShowPageTotal)
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, Settings.ConvertToCurrency(column.PageTotal.ToString()), rowformat);
                    if (column.ShowLastRowValue)
                        DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableRow, rectText, Settings.ConvertToCurrency(column.LastRowValue.ToString()), rowformat);
                }
                if (column.ShowPageTotal) column.PageTotal = 0;
            }
        }

        public void DrawMultiRowString(XGraphics oGraphics, XFont font, XBrush brush, XRect rectText, string strText, XStringFormat rowformat, bool MiniReciept = false)
        {
            if (strText == "LE MARIDIAN HOTEL")
            {
                string test = "";
            }
            XSize stringSize = oGraphics.MeasureString(strText, font);
            int noOfLines = Convert.ToInt32(Math.Ceiling(stringSize.Width / (rectText.Width - 10)));
            string[] sWords = strText.Split(' ');
            string sRowText = "";
            double rowHeight = 10;//rectText.Height / noOfLines;
            int icounter = 0;

            foreach (string word in sWords)
            {
                if (oGraphics.MeasureString(sRowText.TrimStart(' ') + " " + word, font).Width > rectText.Width)
                {
                    if (MiniReciept)
                    {
                        rowHeight = 23;
                    }
                    rectText.Y = rectText.Y + icounter * rowHeight;// * .8f;

                    if (HasArabicCharacter(sRowText))
                        oGraphics.DrawString(ArabicText.Process(sRowText.TrimStart(' ')), font, brush, rectText, rowformat);
                    else
                    {
                        if (_language == Language.English)
                            oGraphics.DrawString(sRowText.TrimStart(' '), font, brush, rectText, rowformat);
                        else
                        {
                            var fontNew = new XFont(font.FontFamily.Name, 7, font.Style);
                            oGraphics.DrawString(sRowText.TrimStart(' '), fontNew, brush, rectText, rowformat);
                        }
                    }
                    sRowText = word;
                    icounter = 1;
                }
                else
                {
                    sRowText += " " + word;
                }
            }
            if (sRowText.TrimStart(' ').Length > 0)
            {
                rectText.Y = rectText.Y + icounter * rowHeight;//* .8f;

                if (HasArabicCharacter(sRowText))
                    oGraphics.DrawString(ArabicText.Process(sRowText), font, brush, rectText, rowformat);
                else
                {
                    if (_language == Language.English)
                        oGraphics.DrawString(sRowText.TrimStart(' '), font, brush, rectText, rowformat);
                    else
                    {
                        var fontNew = new XFont(font.FontFamily.Name, 7, font.Style);
                        oGraphics.DrawString(sRowText.TrimStart(' '), fontNew, brush, rectText, rowformat);
                    }
                }

            }
        }

        public int GetNoOfLinesRequired(string text, double width, XGraphics oGraphics, XFont font)
        {
            double widthPerLetter = 10;
            int noOfLines = 1;
            int fontSize = Convert.ToInt32(font.Size);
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


            XSize stringSize = oGraphics.MeasureString(text, font);
            if (Math.Ceiling(stringSize.Width / width) > noOfLines)
            {
                noOfLines = Convert.ToInt32(Math.Ceiling(stringSize.Width / width));
            }
            return noOfLines;
        }

        private void ReverseInfoColumns(ref List<InfoRow> rows)
        {
            foreach (InfoRow row in rows)
            {
                InfoRow reverseColRow = new InfoRow();
                row.Columns.Reverse();
            }
        }

        private bool HasArabicCharacter(string input)
        {
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("[\u0600-\u06ff]|[\u0750-\u077f]|[\ufb50-\ufc3f]|[\ufe70-\ufefc]");
            return regex.IsMatch(input);
        }

        private XGraphics AddPage(ref double xPoint, ref double yPoint, PdfDocument pdf, ref List<XGraphics> listGraphics)
        {
            PdfPage pdfPage = pdf.AddPage();
            pdfPage.Size = PageSize.A4;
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

            xPoint = 5;
            yPoint = headerHeight + 10;

            return oGraphicsN;
        }

        protected void PageHeader_EN_Qasswa_Package(XGraphics oGraphics, string logoPath, string headerText, DataRow headerRow)
        {
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_cHeaderB = new XFont(_fontFamily, 14, XFontStyleEx.Bold);
            XFont font_cHeaderR = new XFont(_fontFamily, 12, XFontStyleEx.Regular);
            XFont font_cHeaderB1 = new XFont(_fontFamily, 10, XFontStyleEx.Bold);
            XFont font_cHeaderR1 = new XFont(_fontFamily, 10, XFontStyleEx.Regular);
            XFont font_cHeaderI = new XFont(_fontFamily, 9, XFontStyleEx.Italic);
            XPen pen = new XPen(_borderColor, _borderWidth);

            //header Left content
            XRect lHeaderRect = new XRect(0, 0, oGraphics.PdfPage.Width.Point, 90);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            if (logoPath != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath);
                oGraphics.DrawImage(companyLogo, lHeaderRect);
            }

            //reservation details
            XRect rectText = new XRect(20, 80, 248, 20);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, "Invoice No : " + headerRow["InvoiceNo"].ToString(), format);
            rectText = new XRect(248, 80, 120, 20);

            XPoint point1 = new XPoint() { X = 5, Y = 100 };
            XPoint point2 = new XPoint() { X = oGraphics.PdfPage.Width.Point, Y = 100 };
            oGraphics.DrawLine(pen, point1, point2);

            //header details
            rectText = new XRect(20, 93, 248, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, headerText, format);
            rectText = new XRect(248, 93, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, "Reservation No", format);
            rectText = new XRect(420, 93, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, "Print Date :   " + headerRow["CurrentDate"].ToString(), format);

            rectText = new XRect(20, 112, 248, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, headerRow["AgentName"].ToString(), format);
            rectText = new XRect(248, 112, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, headerRow["TripNo"].ToString(), format);
            rectText = new XRect(420, 112, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, "Print Time :   " + headerRow["CurrentTime"].ToString(), format);

            //reservation details
            rectText = new XRect(5, 145, oGraphics.PdfPage.Width.Point - 10, 30);
            oGraphics.DrawRectangle(pen, rectText);

            rectText = new XRect(20, 140, 248, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Reservation Date: " + headerRow["TripRequestDate"].ToString(), format);
            rectText = new XRect(248, 140, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "New", format);
            rectText = new XRect(420, 140, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Executive: " + headerRow["CreatedByUser"].ToString(), format);

            //reservation details
            rectText = new XRect(5, 185, oGraphics.PdfPage.Width.Point - 10, 55);
            oGraphics.DrawRectangle(pen, rectText);

            rectText = new XRect(20, 180, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Guest Name", format);
            format.Alignment = XStringAlignment.Center;
            rectText = new XRect(248, 180, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Nationality", format);
            rectText = new XRect(360, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Adult", format);
            rectText = new XRect(400, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Child", format);
            rectText = new XRect(440, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Infant", format);
            rectText = new XRect(480, 180, 110, 40);
            if (headerRow["ItineraryStatusText"].ToString() == "Tentative")
                DrawMultiRowString(oGraphics, font_cHeaderB1, XBrushes.Red, rectText, "Option Date", format);

            rectText = new XRect(20, 193, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, headerRow["GroupLeaderName"].ToString(), format);
            rectText = new XRect(248, 193, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Nationality"].ToString(), format);
            rectText = new XRect(360, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Adult"].ToString(), format);
            rectText = new XRect(400, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["child"].ToString(), format);
            rectText = new XRect(440, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Infant"].ToString(), format);
            rectText = new XRect(480, 193, 110, 40);
            if (headerRow["ItineraryStatusText"].ToString() == "Tentative")
                DrawMultiRowString(oGraphics, font_cHeaderR1, XBrushes.Red, rectText, headerRow["OptionDate"].ToString(), format);

            rectText = new XRect(20, 209, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderI, _ColorTableHeader, rectText, "Special Requirements:", format);

            rectText = new XRect(120, 209, 400, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderI, _ColorTableHeader, rectText, headerRow["Remarks1"].ToString(), format);

            rectText = new XRect(20, 233, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, "To: " + headerRow["AgentName"].ToString(), format);

            rectText = new XRect(20, 248, 555, 40);
            if (headerRow["ItineraryStatusText"].ToString() == "Tentative")
                DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, "Thank you for choosing Qasswa for Haj and Umra.With reference to your reservation request, we have the pleasure to confirm the following on tentative basis: ", format);
            else
                DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, "Thank you for choosing Qasswa for Haj and Umra.With reference to your reservation confirmation, please find below confirmed services: ", format);


        }
        public void GeneratePDF_Qasswa_Package(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath, string headerText, DataRow headerRow, List<TableRow> tableRows, List<TableRow> summaryRows, string lFooterText, string cFooterText, int emptyRowsCount, bool showNotes = false)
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }
            //for customer sizes
            //PageSize[] pageSizes = (PageSize[])Enum.GetValues(typeof(PageSize));
            //XSize size = PageSizeConverter.ToSize(PdfSharp.PageSize.A3);
            //if (pdfPage.Orientation == PageOrientation.Landscape)
            //{
            //    pdfPage.Width = size.Height;
            //    pdfPage.Height = size.Width;
            //}
            //else
            //{
            //    pdfPage.Width = size.Width;
            //    pdfPage.Height = size.Height;
            //}
            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);

            //EZFontResolver fontResolver = EZFontResolver.Get;
            //GlobalFontSettings.FontResolver = fontResolver;
            //fontResolver.AddFont("DroidKufi-Regular", XFontStyleEx.Regular, System.Web.HttpContext.Current.Server.MapPath("~/") + @"\Content\app\fonts\DroidKufi-Regular.ttf", true, true);

            int pageNumber = 1;
            headerHeight = 280;
            _fontTableHeader = new XFont(_fontFamily, 7.5, XFontStyleEx.Bold, options);
            _fontTableRow = new XFont(_fontFamily, 7.5, XFontStyleEx.Regular);
            bgColor = new XSolidBrush(XColor.FromArgb(255, 255, 255, 255));
            PageDataTables(pdf, xGraphics, tableRows, new List<InfoRow>(), ref listGraphics, emptyRowsCount, showNotes, headerText);
            if (_language == Language.Arabic)
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN_Qasswa_Package(oGraphics, logoPath, headerText, headerRow);
                    //PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            else
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN_Qasswa_Package(oGraphics, logoPath, headerText, headerRow);
                    //PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            LastPage_EN_Qasswa_Package(pdf, listGraphics[listGraphics.Count - 1], ref listGraphics, headerRow["AgentName"].ToString(), summaryRows);
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }
        public void LastPage_EN_Qasswa_Package(PdfDocument pdf, XGraphics oGraphics, ref List<XGraphics> listGraphics, string agentName, List<TableRow> summaryRows)
        {
            if ((oGraphics.PdfPage.Height.Point - pagePointY) < 270)
            {
                PdfPage pdfPage = pdf.AddPage();
                pdfPage.Size = PageSize.A4;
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
                pagePointY = 0;
            }

            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Center;

            XPen pen = new XPen(_borderColor, _borderWidth);

            _fontTableHeader = new XFont(_fontFamily, 9, XFontStyleEx.Bold, options);
            _fontTableRow = new XFont(_fontFamily, 9, XFontStyleEx.Regular);

            pagePointY += 20;
            double startPointForSummary = pagePointY;
            XRect rectText = new XRect(25, pagePointY, 248, 40);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Terms and Conditions:", format);
            pagePointY += 30;
            XPoint point1 = new XPoint() { X = 10, Y = pagePointY };
            XPoint point2 = new XPoint() { X = 140, Y = pagePointY };
            oGraphics.DrawLine(pen, point1, point2);

            pagePointY += 5;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "HOTEL CHECK-IN & CHECK-OUT TIMINGS:", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "- Standard Check-in Time: 1600 Hrs/ - Standard Check-out Time: 1400 Hrs", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "- Ramadan Check-in Time: 1800 Hrs/ - Ramadan Check-out Time: 1400 Hrs", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Notes:- The above timings are irrespective of Flight Arrival & Departure Timings. ", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Early check-in and/or late check-out are to be dealt with direclty with the hotel", format);

            pagePointY += 20;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "VEHICLE WAITING TIME PERIODS:", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "- 60 Minutes at Airport/ - 120 Minutes at Haj Terminal / - 30 Minutes at Hotels.", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "- All Transporations from Jeddah Airport, Haj Terminal, & Madinah Airport will be by Taxi only arraged by qasswa.", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Mazarat (Ziyarat) can be provided only Sat-Thu in the morning hours (08:00AM - 10:00 AM), Fridays are Excluded.", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Transportation timing/vehicle type cannot be changed unless informed before 24 Hrs. Additional charges may apply.", format);

            pagePointY += 20;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "IMPORTANT CONTACTS:", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "For Assistance, feel free to call Qasswa's 24/7 Hotline mobile #", format);
            rectText = new XRect(265, pagePointY, 200, 20);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "+966508650650", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            //DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "For Transporation re-confirmation/re-scheduling, please call +96626654848x501 (12:00 hrs-24:00 hrs)/+9662", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            //DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "6654848x500(24:00 hrs-12:00 hrs)", format);

            format.Alignment = XStringAlignment.Center;
            pagePointY += 20;
            rectText = new XRect(10, pagePointY, 280, 20);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Guest Signature", format);
            rectText = new XRect(300, pagePointY, 280, 20);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, agentName, format);

            pagePointY += 18;
            point1 = new XPoint() { X = 100, Y = pagePointY };
            point2 = new XPoint() { X = 220, Y = pagePointY };
            oGraphics.DrawLine(pen, point1, point2);

            point1 = new XPoint() { X = 330, Y = pagePointY };
            point2 = new XPoint() { X = 540, Y = pagePointY };
            oGraphics.DrawLine(pen, point1, point2);

            //summary rows
            pagePointY = startPointForSummary;

            point1 = new XPoint() { X = 0, Y = 0 };
            point2 = new XPoint() { X = 0, Y = 0 };

            rectText = new XRect(335, pagePointY, 255, 108);
            oGraphics.DrawRectangle(pen, rectText);

            rectText = new XRect(335, pagePointY, 155, 108);
            oGraphics.DrawRectangle(pen, rectText);
            pagePointY -= 15;
            int counter = 0;
            foreach (DataRow oDr in summaryRows[0].DataTable.Rows)
            {
                pagePointY += 4;
                counter += 1;
                if (counter > 4)
                {
                    rectText = new XRect(338, pagePointY, 155, 40);
                    format.Alignment = XStringAlignment.Near;
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, oDr["Details"].ToString(), format);
                    rectText = new XRect(338 + 155, pagePointY, 95, 40);
                    format.Alignment = XStringAlignment.Far;
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, oDr["Total"].ToString(), format);
                }
                else
                {
                    rectText = new XRect(338, pagePointY, 155, 40);
                    format.Alignment = XStringAlignment.Near;
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Details"].ToString(), format);
                    rectText = new XRect(338 + 155, pagePointY, 95, 40);
                    format.Alignment = XStringAlignment.Far;
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Total"].ToString(), format);
                }
                pagePointY += 11;
            }

            point1 = new XPoint() { X = 335, Y = pagePointY + 2 };
            point2 = new XPoint() { X = 590, Y = pagePointY + 2 };
            oGraphics.DrawLine(pen, point1, point2);
        }

        protected void PageHeader_EN_Qasswa_Invoice(XGraphics oGraphics, string logoPath, string headerText, DataRow headerRow)
        {
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_cHeaderB = new XFont(_fontFamily, 14, XFontStyleEx.Bold);
            XFont font_cHeaderR = new XFont(_fontFamily, 12, XFontStyleEx.Regular);
            XFont font_cHeaderB1 = new XFont(_fontFamily, 10, XFontStyleEx.Bold);
            XFont font_cHeaderR1 = new XFont(_fontFamily, 10, XFontStyleEx.Regular);
            XFont font_cHeaderI = new XFont(_fontFamily, 9, XFontStyleEx.Italic);
            XPen pen = new XPen(_borderColor, _borderWidth);

            //header Left content
            XRect lHeaderRect = new XRect(0, 0, oGraphics.PdfPage.Width.Point, 90);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            if (logoPath != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath);
                oGraphics.DrawImage(companyLogo, lHeaderRect);
            }

            //reservation details
            XRect rectText = new XRect(20, 80, 248, 20);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, "Invoice No : " + headerRow["InvoiceNo"].ToString(), format);
            rectText = new XRect(248, 80, 120, 20);

            XPoint point1 = new XPoint() { X = 5, Y = 100 };
            XPoint point2 = new XPoint() { X = oGraphics.PdfPage.Width.Point, Y = 100 };
            oGraphics.DrawLine(pen, point1, point2);

            //header details
            rectText = new XRect(20, 93, 248, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, headerText, format);
            rectText = new XRect(248, 93, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, "Reservation No", format);
            rectText = new XRect(420, 93, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, "Print Date :   " + headerRow["CurrentDate"].ToString(), format);

            rectText = new XRect(20, 112, 248, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, headerRow["AgentName"].ToString(), format);
            rectText = new XRect(248, 112, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, headerRow["TripNo"].ToString(), format);
            rectText = new XRect(420, 112, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, "Print Time :   " + headerRow["CurrentTime"].ToString(), format);

            //reservation details
            rectText = new XRect(5, 145, oGraphics.PdfPage.Width.Point - 10, 30);
            oGraphics.DrawRectangle(pen, rectText);

            rectText = new XRect(20, 140, 248, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Reservation Date: " + headerRow["TripRequestDate"].ToString(), format);
            rectText = new XRect(248, 140, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "New", format);
            rectText = new XRect(420, 140, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Executive: " + headerRow["CreatedByUser"].ToString(), format);

            //reservation details
            rectText = new XRect(5, 185, oGraphics.PdfPage.Width.Point - 10, 55);
            oGraphics.DrawRectangle(pen, rectText);

            rectText = new XRect(20, 180, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Guest Name", format);
            format.Alignment = XStringAlignment.Center;
            rectText = new XRect(248, 180, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Nationality", format);
            rectText = new XRect(360, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Adult", format);
            rectText = new XRect(400, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Child", format);
            rectText = new XRect(440, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Infant", format);
            rectText = new XRect(480, 180, 110, 40);
            if (headerRow["ItineraryStatusText"].ToString() == "Tentative")
                DrawMultiRowString(oGraphics, font_cHeaderB1, XBrushes.Red, rectText, "Option Date", format);

            rectText = new XRect(20, 193, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, headerRow["GroupLeaderName"].ToString(), format);
            rectText = new XRect(248, 193, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Nationality"].ToString(), format);
            rectText = new XRect(360, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Adult"].ToString(), format);
            rectText = new XRect(400, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["child"].ToString(), format);
            rectText = new XRect(440, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Infant"].ToString(), format);
            rectText = new XRect(480, 193, 110, 40);
            if (headerRow["ItineraryStatusText"].ToString() == "Tentative")
                DrawMultiRowString(oGraphics, font_cHeaderR1, XBrushes.Red, rectText, headerRow["OptionDate"].ToString(), format);

            rectText = new XRect(20, 209, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderI, _ColorTableHeader, rectText, "Special Requirements:", format);

            rectText = new XRect(120, 209, 400, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderI, _ColorTableHeader, rectText, headerRow["Remarks1"].ToString(), format);

            rectText = new XRect(20, 233, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, "To: " + headerRow["AgentName"].ToString(), format);

            rectText = new XRect(20, 248, 555, 40);
            if (headerRow["ItineraryStatusText"].ToString() == "Tentative")
                DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, "Thank you for choosing Qasswa for Haj and Umra.With reference to your reservation request, we have the pleasure to confirm the following on tentative basis: ", format);
            else
                DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, "Thank you for choosing Qasswa for Haj and Umra.With reference to your reservation confirmation, please find below confirmed services: ", format);



        }
        public void GeneratePDF_Qasswa_Invoice(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath, string headerText, DataRow headerRow, List<TableRow> tableRows, List<TableRow> summaryRows, string lFooterText, string cFooterText, int emptyRowsCount, bool showNotes = false)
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }
            //for customer sizes
            //PageSize[] pageSizes = (PageSize[])Enum.GetValues(typeof(PageSize));
            //XSize size = PageSizeConverter.ToSize(PdfSharp.PageSize.A3);
            //if (pdfPage.Orientation == PageOrientation.Landscape)
            //{
            //    pdfPage.Width = size.Height;
            //    pdfPage.Height = size.Width;
            //}
            //else
            //{
            //    pdfPage.Width = size.Width;
            //    pdfPage.Height = size.Height;
            //}
            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);

            //EZFontResolver fontResolver = EZFontResolver.Get;
            //GlobalFontSettings.FontResolver = fontResolver;
            //fontResolver.AddFont("DroidKufi-Regular", XFontStyleEx.Regular, System.Web.HttpContext.Current.Server.MapPath("~/") + @"\Content\app\fonts\DroidKufi-Regular.ttf", true, true);

            int pageNumber = 1;
            headerHeight = 280;
            _fontTableHeader = new XFont(_fontFamily, 7.5, XFontStyleEx.Bold, options);
            _fontTableRow = new XFont(_fontFamily, 7.5, XFontStyleEx.Regular);
            bgColor = new XSolidBrush(XColor.FromArgb(255, 255, 255, 255));
            PageDataTables(pdf, xGraphics, tableRows, new List<InfoRow>(), ref listGraphics, emptyRowsCount, showNotes, headerText);
            LastPage_EN_Qasswa_Invoice(pdf, listGraphics[listGraphics.Count - 1], ref listGraphics, headerRow["AgentName"].ToString(), headerRow["TripNo"].ToString(), summaryRows);
            if (_language == Language.Arabic)
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN_Qasswa_Voucher(oGraphics, logoPath, headerText, headerRow);
                    //PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            else
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN_Qasswa_Invoice(oGraphics, logoPath, headerText, headerRow);
                    //PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }

            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }
        public void LastPage_EN_Qasswa_Invoice(PdfDocument pdf, XGraphics oGraphics, ref List<XGraphics> listGraphics, string agentName, string invoiceNo, List<TableRow> summaryRows)
        {
            double xPoint = 10;
            double yPoint = 290;
            PdfPage pdfPage;
            XGraphics oGraphicsN;
            if ((oGraphics.PdfPage.Height.Point - pagePointY) < 180)
            {
                pdfPage = pdf.AddPage();
                pdfPage.Size = PageSize.A4;
                if (_pageFormat == PageFormat.Potrait)
                {
                    pdfPage.Orientation = PageOrientation.Portrait;
                }
                else
                {
                    pdfPage.Orientation = PageOrientation.Landscape;
                }
                oGraphicsN = XGraphics.FromPdfPage(pdfPage);
                listGraphics.Add(oGraphicsN);
                oGraphics = oGraphicsN;
                pagePointY = 0;

                pagePointY = 290;
                xPoint = 10;
                yPoint = 290;
            }
            else
            {
                xPoint = 10;
                yPoint = pagePointY;
            }

            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Center;

            XPen pen = new XPen(_borderColor, _borderWidth);


            XRect rectText = new XRect(5, pagePointY, 330, 20);
            format.Alignment = XStringAlignment.Center;
            if (summaryRows[0].DataTable.Rows.Count > 0)
            {
                DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "FLIGHT DETAILS", format);
            }
            rectText = new XRect(340, pagePointY, 255, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Total Charges", format);

            pagePointY += 18;
            yPoint += 18;

            //summary tables
            if (summaryRows[0].DataTable.Rows.Count > 0)
            {
                BuildTabularArea(ref xPoint, ref yPoint, pdf, oGraphics, summaryRows[0].Columns, summaryRows[0].DataTable, ref listGraphics, 0, true);
            }

            XPoint point1 = new XPoint() { X = 0, Y = 0 };
            XPoint point2 = new XPoint() { X = 0, Y = 0 };

            rectText = new XRect(335, pagePointY, 255, 170);
            oGraphics.DrawRectangle(pen, rectText);

            rectText = new XRect(335, pagePointY, 155, 170);
            oGraphics.DrawRectangle(pen, rectText);
            pagePointY -= 15;
            int counter = 0;
            foreach (DataRow oDr in summaryRows[1].DataTable.Rows)
            {
                pagePointY += 4;
                counter += 1;
                if (counter > 8)
                {
                    rectText = new XRect(338, pagePointY, 155, 40);
                    format.Alignment = XStringAlignment.Near;
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, oDr["Details"].ToString(), format);
                    rectText = new XRect(338 + 155, pagePointY, 95, 40);
                    format.Alignment = XStringAlignment.Far;
                    DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, oDr["Total"].ToString(), format);
                }
                else
                {
                    rectText = new XRect(338, pagePointY, 155, 40);
                    format.Alignment = XStringAlignment.Near;
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Details"].ToString(), format);
                    rectText = new XRect(338 + 155, pagePointY, 95, 40);
                    format.Alignment = XStringAlignment.Far;
                    DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Total"].ToString(), format);
                }
                pagePointY += 11;
            }

            point1 = new XPoint() { X = 335, Y = pagePointY + 2 };
            point2 = new XPoint() { X = 590, Y = pagePointY + 2 };
            oGraphics.DrawLine(pen, point1, point2);

            point1 = new XPoint() { X = 335, Y = pagePointY - 14 };
            point2 = new XPoint() { X = 590, Y = pagePointY - 14 };
            oGraphics.DrawLine(pen, point1, point2);

            point1 = new XPoint() { X = 335, Y = pagePointY - 30 };
            point2 = new XPoint() { X = 590, Y = pagePointY - 30 };
            oGraphics.DrawLine(pen, point1, point2);

            _fontTableHeader = new XFont(_fontFamily, 9, XFontStyleEx.Bold, options);
            _fontTableRow = new XFont(_fontFamily, 9, XFontStyleEx.Regular);


            //invoice notes and details
            if ((oGraphics.PdfPage.Height.Point - pagePointY) < 250)
            {
                pdfPage = pdf.AddPage();
                pdfPage.Size = PageSize.A4;
                if (_pageFormat == PageFormat.Potrait)
                {
                    pdfPage.Orientation = PageOrientation.Portrait;
                }
                else
                {
                    pdfPage.Orientation = PageOrientation.Landscape;
                }
                oGraphicsN = XGraphics.FromPdfPage(pdfPage);
                listGraphics.Add(oGraphicsN);
                oGraphics = oGraphicsN;

                pagePointY = 290;
                xPoint = 10;
                yPoint = 290;
            }
            else
            {
                pagePointY += 20;

            }

            rectText = new XRect(5, pagePointY, 320, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Thank you for your valuable business", format);
            pagePointY += 20;

            rectText = new XRect(5, pagePointY, 520, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Please, transfer the full amount before the Option Date. Kindly, e-mail a scan/copy of the transfer to", format);
            pagePointY += 14;

            rectText = new XRect(5, pagePointY, 520, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "B.Ahmed@qasswa.com or fax to +966 12 63 96 505", format);
            pagePointY += 20;

            rectText = new XRect(30, pagePointY, 40, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "VAT ID:", format);
            rectText = new XRect(70, pagePointY, 100, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "3001247169003", format);
            pagePointY += 18;

            rectText = new XRect(30, pagePointY, 400, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Bank Account Details", format);
            pagePointY += 16;
            point1 = new XPoint() { X = 28, Y = pagePointY };
            point2 = new XPoint() { X = 150, Y = pagePointY };
            oGraphics.DrawLine(pen, point1, point2);
            pagePointY += 5;

            rectText = new XRect(30, pagePointY, 100, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Account Name", format);
            rectText = new XRect(140, pagePointY, 400, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Qasswa for Haj and Umra", format);
            pagePointY += 14;

            rectText = new XRect(30, pagePointY, 100, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "IBAN", format);
            rectText = new XRect(140, pagePointY, 400, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "SA 32100000 62214272000103", format);
            pagePointY += 14;

            rectText = new XRect(30, pagePointY, 100, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Bank Name", format);
            rectText = new XRect(140, pagePointY, 400, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "National Commercial Bank", format);
            pagePointY += 14;

            rectText = new XRect(30, pagePointY, 100, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Branch Name", format);
            rectText = new XRect(140, pagePointY, 400, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Balad Branch Jeddah -KSA", format);
            pagePointY += 24;

            rectText = new XRect(5, pagePointY, 520, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "All Transportations from Madinah Airport & Haj Terminal, Jeddah Airport, will be by TAXI only, arranged by Qasswa.", format);
            pagePointY += 12;

            rectText = new XRect(5, pagePointY, 520, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Vehicle Waiting Time: * Airports: 60 Mins * Haj Terminal: 120 Mins * Hotels: 30 Mins", format);
            pagePointY += 12;

            rectText = new XRect(5, pagePointY, 520, 20);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Beyond these periods, the vehicle will leave and No-Show penalty will be charged for that particular sector.", format);
            pagePointY += 30;

            rectText = new XRect(5, pagePointY, 585, 20);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "****** End of Invoice for Reservation #" + invoiceNo + " ******", format);
            pagePointY += 20;

        }

        protected void PageHeader_EN_Qasswa_Voucher(XGraphics oGraphics, string logoPath, string headerText, DataRow headerRow)
        {
            XTextFormatter txtfrmt = new XTextFormatter(oGraphics);
            XBrush brush = XBrushes.Black;
            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Center;
            XFont font_cHeaderB = new XFont(_fontFamily, 12, XFontStyleEx.Bold);
            XFont font_cHeaderR = new XFont(_fontFamily, 12, XFontStyleEx.Regular);
            XFont font_cHeaderB1 = new XFont(_fontFamily, 10, XFontStyleEx.Bold);
            XFont font_cHeaderR1 = new XFont(_fontFamily, 10, XFontStyleEx.Regular);
            XFont font_cHeaderI = new XFont(_fontFamily, 9, XFontStyleEx.Italic);
            XPen pen = new XPen(_borderColor, _borderWidth);

            //header Left content
            XRect lHeaderRect = new XRect(0, 0, oGraphics.PdfPage.Width.Point, 90);
            //oGraphics.DrawRectangle(XBrushes.Black, lHeaderRect);
            if (logoPath != "")
            {
                XImage companyLogo = ReportImages.FromFile(logoPath);
                oGraphics.DrawImage(companyLogo, lHeaderRect);
            }

            //header details
            XRect rectText = new XRect(20, 90, 348, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, headerText, format);
            rectText = new XRect(300, 90, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, "Reservation No", format);
            rectText = new XRect(450, 90, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, "Print Date :   " + headerRow["CurrentDate"].ToString(), format);

            rectText = new XRect(20, 110, 248, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB, _ColorTableHeader, rectText, headerRow["AgentName"].ToString(), format);
            rectText = new XRect(300, 110, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, headerRow["TripNo"].ToString(), format);
            rectText = new XRect(450, 110, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderR, _ColorTableHeader, rectText, "Print Time :   " + headerRow["CurrentTime"].ToString(), format);

            //reservation details
            rectText = new XRect(5, 145, oGraphics.PdfPage.Width.Point - 10, 30);
            oGraphics.DrawRectangle(pen, rectText);

            rectText = new XRect(20, 140, 248, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Reservation Date: " + headerRow["TripRequestDate"].ToString(), format);
            rectText = new XRect(248, 140, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "New", format);
            rectText = new XRect(420, 140, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Executive: " + headerRow["CreatedByUser"].ToString(), format);

            //reservation details
            rectText = new XRect(5, 185, oGraphics.PdfPage.Width.Point - 10, 55);
            oGraphics.DrawRectangle(pen, rectText);

            rectText = new XRect(20, 180, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Guest Name", format);
            format.Alignment = XStringAlignment.Center;
            rectText = new XRect(248, 180, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Nationality", format);
            rectText = new XRect(360, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Adult", format);
            rectText = new XRect(400, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Child", format);
            rectText = new XRect(440, 180, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, "Infant", format);
            rectText = new XRect(480, 180, 110, 40);
            //if (headerRow["ItineraryStatusText"].ToString() == "Tentative")
            //    DrawMultiRowString(oGraphics, font_cHeaderB1, XBrushes.Red, rectText, "Option Date", format);

            rectText = new XRect(20, 193, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderB1, _ColorTableHeader, rectText, headerRow["GroupLeaderName"].ToString(), format);
            rectText = new XRect(248, 193, 120, 40);
            format.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Nationality"].ToString(), format);
            rectText = new XRect(360, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Adult"].ToString(), format);
            rectText = new XRect(400, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["child"].ToString(), format);
            rectText = new XRect(440, 193, 40, 40);
            DrawMultiRowString(oGraphics, font_cHeaderR1, _ColorTableHeader, rectText, headerRow["Infant"].ToString(), format);
            rectText = new XRect(480, 193, 110, 40);
            //if (headerRow["ItineraryStatusText"].ToString() == "Tentative")
            //    DrawMultiRowString(oGraphics, font_cHeaderR1, XBrushes.Red, rectText, headerRow["OptionDate"].ToString(), format);

            rectText = new XRect(20, 209, 248, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderI, _ColorTableHeader, rectText, "Special Requirements:", format);
            rectText = new XRect(120, 209, 400, 40);
            format.Alignment = XStringAlignment.Near;
            DrawMultiRowString(oGraphics, font_cHeaderI, _ColorTableHeader, rectText, headerRow["Remarks1"].ToString(), format);
        }
        public void GeneratePDF_Qasswa_Voucher(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath, string headerText, DataRow headerRow, List<TableRow> tableRows, List<InfoRow> infoRows, string lFooterText, string cFooterText, int emptyRowsCount, bool showNotes = false)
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }
            //for customer sizes
            //PageSize[] pageSizes = (PageSize[])Enum.GetValues(typeof(PageSize));
            //XSize size = PageSizeConverter.ToSize(PdfSharp.PageSize.A3);
            //if (pdfPage.Orientation == PageOrientation.Landscape)
            //{
            //    pdfPage.Width = size.Height;
            //    pdfPage.Height = size.Width;
            //}
            //else
            //{
            //    pdfPage.Width = size.Width;
            //    pdfPage.Height = size.Height;
            //}
            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);

            //EZFontResolver fontResolver = EZFontResolver.Get;
            //GlobalFontSettings.FontResolver = fontResolver;
            //fontResolver.AddFont("DroidKufi-Regular", XFontStyleEx.Regular, System.Web.HttpContext.Current.Server.MapPath("~/") + @"\Content\app\fonts\DroidKufi-Regular.ttf", true, true);

            int pageNumber = 1;
            headerHeight = 240;
            _fontTableHeader = new XFont(_fontFamily, 7.5, XFontStyleEx.Bold, options);
            _fontTableRow = new XFont(_fontFamily, 7.5, XFontStyleEx.Regular);
            bgColor = new XSolidBrush(XColor.FromArgb(255, 255, 255, 255));
            PageDataTables(pdf, xGraphics, tableRows, infoRows, ref listGraphics, emptyRowsCount, showNotes, headerText);
            if (_language == Language.Arabic)
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN_Qasswa_Voucher(oGraphics, logoPath, headerText, headerRow);
                    //PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            else
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN_Qasswa_Voucher(oGraphics, logoPath, headerText, headerRow);
                    //PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            LastPage_EN_Qasswa_Voucher(pdf, listGraphics[listGraphics.Count - 1], ref listGraphics, headerRow["AgentName"].ToString());
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }
        public void LastPage_EN_Qasswa_Voucher(PdfDocument pdf, XGraphics oGraphics, ref List<XGraphics> listGraphics, string agentName)
        {
            if ((oGraphics.PdfPage.Height.Point - pagePointY) < 270)
            {
                PdfPage pdfPage = pdf.AddPage();
                pdfPage.Size = PageSize.A4;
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
                pagePointY = 0;
            }

            XStringFormat format = new XStringFormat();
            format.Alignment = XStringAlignment.Near;
            format.LineAlignment = XLineAlignment.Center;

            XPen pen = new XPen(_borderColor, _borderWidth);

            _fontTableHeader = new XFont(_fontFamily, 9, XFontStyleEx.Bold, options);
            _fontTableRow = new XFont(_fontFamily, 9, XFontStyleEx.Regular);

            pagePointY += 20;

            XRect rectText = new XRect(25, pagePointY, 248, 40);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Terms and Conditions:", format);
            pagePointY += 30;
            XPoint point1 = new XPoint() { X = 10, Y = pagePointY };
            XPoint point2 = new XPoint() { X = 140, Y = pagePointY };
            oGraphics.DrawLine(pen, point1, point2);

            pagePointY += 5;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "HOTEL CHECK-IN & CHECK-OUT TIMINGS:", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "- Standard Check-in Time: 1600 Hrs/ - Standard Check-out Time: 1400 Hrs", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "- Ramadan Check-in Time: 1800 Hrs/ - Ramadan Check-out Time: 1400 Hrs", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Notes:- The above timings are irrespective of Flight Arrival & Departure Timings. ", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Early check-in and/or late check-out are to be dealt with direclty with the hotel", format);

            pagePointY += 20;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "VEHICLE WAITING TIME PERIODS:", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "- 60 Minutes at Airport/ - 120 Minutes at Haj Terminal / - 30 Minutes at Hotels.", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "- All Transporations from Jeddah Airport, Haj Terminal, & Madinah Airport will be by Taxi only arraged by qasswa.", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Mazarat (Ziyarat) can be provided only Sat-Thu in the morning hours (08:00AM - 10:00 AM), Fridays are Excluded.", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Transportation timing/vehicle type cannot be changed unless informed before 24 Hrs. Additional charges may apply.", format);

            pagePointY += 20;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "IMPORTANT CONTACTS:", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "For Assistance, feel free to call Qasswa's 24/7 Hotline mobile #", format);
            rectText = new XRect(265, pagePointY, 200, 20);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "+966508650650", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            //DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "For Transporation re-confirmation/re-scheduling, please call +96626654848x501 (12:00 hrs-24:00 hrs)/+9662", format);
            pagePointY += 10;
            rectText = new XRect(10, pagePointY, 500, 20);
            //DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "6654848x500(24:00 hrs-12:00 hrs)", format);

            format.Alignment = XStringAlignment.Center;
            pagePointY += 20;
            rectText = new XRect(10, pagePointY, 280, 20);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Guest Signature", format);
            rectText = new XRect(300, pagePointY, 280, 20);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, agentName, format);

            pagePointY += 18;
            point1 = new XPoint() { X = 100, Y = pagePointY };
            point2 = new XPoint() { X = 220, Y = pagePointY };
            oGraphics.DrawLine(pen, point1, point2);


            point1 = new XPoint() { X = 330, Y = pagePointY };
            point2 = new XPoint() { X = 540, Y = pagePointY };
            oGraphics.DrawLine(pen, point1, point2);
        }

        public void GenerateMutamerMovementPDF(string filePath, string pdfTitle, PageFormat pageFormat, string logoPath, string cHeaderText1, string cHeaderText2, string rHeaderText1, string rHeaderText2, string rHeaderText3, DataTable oDt, string lFooterText, string cFooterText)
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
            else
            {
                pdfPage.Orientation = PageOrientation.Landscape;
            }
            //for customer sizes
            //PageSize[] pageSizes = (PageSize[])Enum.GetValues(typeof(PageSize));
            //XSize size = PageSizeConverter.ToSize(PdfSharp.PageSize.A3);
            //if (pdfPage.Orientation == PageOrientation.Landscape)
            //{
            //    pdfPage.Width = size.Height;
            //    pdfPage.Height = size.Width;
            //}
            //else
            //{
            //    pdfPage.Width = size.Width;
            //    pdfPage.Height = size.Height;
            //}
            XGraphics xGraphics = XGraphics.FromPdfPage(pdfPage);
            List<XGraphics> listGraphics = new List<XGraphics>();
            listGraphics.Add(xGraphics);

            int pageNumber = 1;
            //PageDataTables(pdf, xGraphics, tableRows, infoRows, ref listGraphics, emptyRowsCount, showNotes);
            BuildMutamerMovementPDF(pdf, xGraphics, oDt, ref listGraphics);
            if (_language == Language.Arabic)
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_AR(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                    PageFooter_AR(oGraphics, lFooterText, cFooterText, ("الصفحة " + pageNumber + "/" + listGraphics.Count), "");

                    pageNumber += 1;
                }
            }
            else
            {
                foreach (XGraphics oGraphics in listGraphics)
                {
                    PageHeader_EN(oGraphics, logoPath, cHeaderText1, cHeaderText2, rHeaderText1, rHeaderText2, rHeaderText3);
                    PageFooter_EN(oGraphics, lFooterText, cFooterText, "Page " + pageNumber + "/" + listGraphics.Count, "");
                    pageNumber += 1;
                }
            }
            pdf.Save(filePath);
            xGraphics.Dispose();
            pdf.Dispose();
        }

        private void BuildMutamerMovementPDF(PdfDocument pdf, XGraphics oGraphics, DataTable oDt, ref List<XGraphics> listGraphics)
        {
            double xPoint = 5;
            double yPoint = headerHeight + 10;
            List<XRect> columnRects = new List<XRect>();
            XPen pen = new XPen(_borderColor, _borderWidth);
            int padding = 3;
            double rowHeight = 16;
            double pageTotalHeight = 0;

            int iCounter = 0;
            int noOfLinesInRow = 1;
            int noOfLinesInHeader = 1;
            int tableWidth = 0;
            bool showPageTotal = false;
            bool showReportTotal = false;
            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            iCounter = 0;
            noOfLinesInRow = 1;
            noOfLinesInHeader = 1;
            tableWidth = 0;
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;


            _fontTableHeader = new XFont(_fontFamily, 8, XFontStyleEx.Bold, options);
            _fontTableRow = new XFont(_fontFamily, 8, XFontStyleEx.Regular);

            MM_HeaderRow(oGraphics, ref yPoint);
            yPoint += rowHeight;
            int firstRow = 1;
            int secondRow = 1;
            int thirdRow = 1;
            foreach (DataRow oDr in oDt.Rows)
            {
                MM_NoOfRows(oDr, oGraphics, ref firstRow, ref secondRow, ref thirdRow);
                if (yPoint + (rowHeight * (firstRow + secondRow + thirdRow)) > (oGraphics.PdfPage.Height - footerHeight))
                {
                    PdfPage pdfPage = pdf.AddPage();
                    pdfPage.Size = PageSize.A4;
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

                    xPoint = 5;
                    yPoint = headerHeight + 10;

                    MM_HeaderRow(oGraphics, ref yPoint);
                    yPoint += rowHeight;
                }

                MM_Row1(oGraphics, ref yPoint, oDr, firstRow, secondRow, firstRow + secondRow + thirdRow);
                yPoint += rowHeight * firstRow;
                MM_Row2(oGraphics, ref yPoint, oDr, secondRow);
                yPoint += rowHeight * secondRow;
                MM_Row3(oGraphics, ref yPoint, oDr, thirdRow);
                yPoint += rowHeight * thirdRow;

                yPoint += 10;
            }


        }

        public void MM_NoOfRows(DataRow oDr, XGraphics oGraphics, ref int firstRow, ref int secondRow, ref int thirdRow)
        {

            firstRow = 1;
            if (GetNoOfLinesRequired(oDr["AgentName"].ToString(), 122, oGraphics, _fontTableRow) > 1) firstRow = 2;
            if (GetNoOfLinesRequired(oDr["PickUpPoint"].ToString(), 100, oGraphics, _fontTableRow) > 1) firstRow = 2;
            if (GetNoOfLinesRequired(oDr["Nationality"].ToString(), 50, oGraphics, _fontTableRow) > 1) firstRow = 2;
            if (GetNoOfLinesRequired(oDr["Transport"].ToString(), 67, oGraphics, _fontTableRow) > 1) firstRow = 2;

            secondRow = 1;
            if (GetNoOfLinesRequired(oDr["GroupLeaderName"].ToString(), 122, oGraphics, _fontTableRow) > 1) secondRow = 2;
            if (GetNoOfLinesRequired(oDr["DropPoint"].ToString(), 97, oGraphics, _fontTableRow) > 1) secondRow = 2;
            if (GetNoOfLinesRequired(oDr["GroupLeaderMobile"].ToString(), 67, oGraphics, _fontTableRow) > 1) secondRow = 2;
            if (GetNoOfLinesRequired(oDr["VehicleName"].ToString(), 67, oGraphics, _fontTableRow) > 1) firstRow = 2;

            thirdRow = 1;
            if (GetNoOfLinesRequired("Visa Supplier : " + oDr["VisaSupplier"].ToString(), 172, oGraphics, _fontTableRow) > 1) thirdRow = 2;
            if (GetNoOfLinesRequired("OP Comments : " + oDr["OPComments"].ToString(), 212, oGraphics, _fontTableRow) > 1) thirdRow = 2;
            if (GetNoOfLinesRequired("Remarks : " + oDr["Remarks1"].ToString(), 192, oGraphics, _fontTableRow) > 1) thirdRow = 2;
            if (GetNoOfLinesRequired("QT Comments : " + oDr["QTComments"].ToString(), 227, oGraphics, _fontTableRow) > 1) thirdRow = 2;

        }
        private void MM_HeaderRow(XGraphics oGraphics, ref double yPoint)
        {
            double xPoint = 5;
            double rowHeight = 16;
            int noOfLinesInHeader = 1;

            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Center;
            rowformat.LineAlignment = XLineAlignment.Center;

            XPen pen = new XPen(_borderColor, _borderWidth);

            var headerRect = new XRect(xPoint, yPoint, 830, rowHeight * 2);
            oGraphics.DrawRectangle(bgColor, headerRect);

            XRect rectText = new XRect();
            var rect = new XRect(xPoint, yPoint, 15, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 15, rowHeight);
            xPoint += 15;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "#", rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 50, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Res.No", rowformat);

            rect = new XRect(xPoint, yPoint, 125, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 125, rowHeight);
            xPoint += 125;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Agent Name", rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 50, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Nationality", rowformat);

            rect = new XRect(xPoint, yPoint, 70, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 70, rowHeight);
            xPoint += 70;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Service Type", rowformat);

            rect = new XRect(xPoint, yPoint, 60, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 60, rowHeight);
            xPoint += 60;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Flight No", rowformat);

            rect = new XRect(xPoint, yPoint, 35, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 35, rowHeight);
            xPoint += 35;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "ETA", rowformat);

            rect = new XRect(xPoint, yPoint, 45, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 45, rowHeight);
            xPoint += 45;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Pick Date", rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 50, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "City", rowformat);

            rect = new XRect(xPoint, yPoint, 100, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 100, rowHeight);
            xPoint += 100;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "From Location", rowformat);

            rect = new XRect(xPoint, yPoint, 70, rowHeight);
            rectText = new XRect(xPoint, yPoint, 70, rowHeight);
            xPoint += 70;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Transport Type", rowformat);

            rect = new XRect(xPoint, yPoint, 160, rowHeight * 2);
            rectText = new XRect(xPoint, yPoint, 160, rowHeight);
            xPoint += 170;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Driver / Mobile / Supplier", rowformat);

            xPoint = 5;
            yPoint += rowHeight;
            rect = new XRect(xPoint, yPoint, 15, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 15, rowHeight);
            xPoint += 15;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "", rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 50, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Exec", rowformat);

            rect = new XRect(xPoint, yPoint, 125, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 125, rowHeight);
            xPoint += 125;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Guest Name", rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 50, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Adlt  Child", rowformat);

            rect = new XRect(xPoint, yPoint, 70, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 70, rowHeight);
            xPoint += 70;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Guest Mobile", rowformat);

            rect = new XRect(xPoint, yPoint, 60, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 60, rowHeight);
            xPoint += 60;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "City", rowformat);

            rect = new XRect(xPoint, yPoint, 35, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 35, rowHeight);
            xPoint += 35;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "ETD", rowformat);

            rect = new XRect(xPoint, yPoint, 45, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 45, rowHeight);
            xPoint += 45;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Time", rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 50, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "City", rowformat);

            rect = new XRect(xPoint, yPoint, 100, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 100, rowHeight);
            xPoint += 100;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "To Location", rowformat);

            rect = new XRect(xPoint, yPoint, 70, rowHeight);
            rectText = new XRect(xPoint, yPoint, 70, rowHeight);
            xPoint += 70;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableHeader, _ColorTableHeader, rectText, "Vehicle", rowformat);
        }

        private void MM_Row1(XGraphics oGraphics, ref double yPoint, DataRow oDr, int firstRow, int secondRow, int totalNoOfRows)
        {
            double xPoint = 5;
            double rowHeight = 16;
            int noOfLinesInHeader = firstRow;

            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Near;
            rowformat.LineAlignment = XLineAlignment.Center;

            XPen pen = new XPen(_borderColor, _borderWidth);

            xPoint = 5;
            //double actualHeight = noOfLinesInHeader == 1 ? rowHeight : rowHeight * 0.82f;
            var rect = new XRect(xPoint, yPoint, 15, rowHeight * totalNoOfRows);
            var rectText = new XRect(xPoint + 3, yPoint, 15 - 3, rowHeight);
            xPoint += 15;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["RowNumber"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 50 - 3, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["TripNo"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 125, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 125 - 3, rowHeight);
            xPoint += 125;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["AgentName"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 50 - 3, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Nationality"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 70, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 70 - 3, rowHeight);
            xPoint += 70;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["ServiceType"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 60, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 60 - 3, rowHeight);
            xPoint += 60;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["FlightNo"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 35, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 35 - 3, rowHeight);
            xPoint += 35;
            oGraphics.DrawRectangle(pen, rect);
            rowformat.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["ETA"].ToString(), rowformat);
            rowformat.Alignment = XStringAlignment.Near;

            rect = new XRect(xPoint, yPoint, 45, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint, yPoint, 45, rowHeight);
            xPoint += 45;
            oGraphics.DrawRectangle(pen, rect);
            rowformat.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["PickDate"].ToString(), rowformat);
            rowformat.Alignment = XStringAlignment.Near;

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 50 - 3, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["FromLocationCode"].ToString(), rowformat);


            rect = new XRect(xPoint, yPoint, 100, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 100 - 3, rowHeight);
            xPoint += 100;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["PickUpPoint"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 70, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 70 - 3, rowHeight);
            xPoint += 70;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Transport"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 160, rowHeight * (firstRow + secondRow));
            rectText = new XRect(xPoint + 3, yPoint, 160 - 3, rowHeight * (firstRow + secondRow));
            xPoint += 160;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["DriverName"].ToString() + " / " + oDr["DriverMobile"].ToString() + " / " + oDr["SupplierName"].ToString(), rowformat);
        }

        private void MM_Row2(XGraphics oGraphics, ref double yPoint, DataRow oDr, int noOfRows)
        {
            double xPoint = 5;
            double rowHeight = 16;
            int noOfLinesInHeader = noOfRows;

            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Near;
            rowformat.LineAlignment = XLineAlignment.Center;

            XPen pen = new XPen(_borderColor, _borderWidth);

            xPoint = 5;

            var rect = new XRect(xPoint, yPoint, 15, rowHeight * noOfLinesInHeader);
            var rectText = new XRect(xPoint, yPoint, 15, rowHeight);
            xPoint += 15;
            //oGraphics.DrawRectangle(pen, rect);
            //DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["RowNumber"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 50 - 3, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Executive"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 125, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 125 - 3, rowHeight);
            xPoint += 125;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["GroupLeaderName"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 25, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 25 - 3, rowHeight);
            xPoint += 25;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Adult"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 25, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 25 - 3, rowHeight);
            xPoint += 25;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Child"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 70, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 70 - 3, rowHeight);
            xPoint += 70;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["GroupLeaderMobile"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 60, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 60 - 3, rowHeight);
            xPoint += 60;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["FlightCity"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 35, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 35 - 3, rowHeight);
            xPoint += 35;
            oGraphics.DrawRectangle(pen, rect);
            rowformat.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["ETD"].ToString(), rowformat);
            rowformat.Alignment = XStringAlignment.Near;

            rect = new XRect(xPoint, yPoint, 45, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 45 - 3, rowHeight);
            xPoint += 45;
            oGraphics.DrawRectangle(pen, rect);
            rowformat.Alignment = XStringAlignment.Center;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["PickTime"].ToString(), rowformat);
            rowformat.Alignment = XStringAlignment.Near;

            rect = new XRect(xPoint, yPoint, 50, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 50 - 3, rowHeight);
            xPoint += 50;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["ToLocationCode"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 100, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 100 - 3, rowHeight);
            xPoint += 100;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["DropPoint"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 70, rowHeight * noOfRows);
            rectText = new XRect(xPoint + 3, yPoint, 70 - 3, rowHeight * noOfRows);
            xPoint += 70;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["VehicleName"].ToString(), rowformat);
        }

        private void MM_Row3(XGraphics oGraphics, ref double yPoint, DataRow oDr, int noOfRows)
        {
            double xPoint = 5;
            double rowHeight = 16;
            int noOfLinesInHeader = noOfRows;

            XStringFormat rowformat = new XStringFormat();
            rowformat.Alignment = XStringAlignment.Near;
            rowformat.LineAlignment = XLineAlignment.Center;

            XPen pen = new XPen(_borderColor, _borderWidth);

            xPoint = 5;

            var rect = new XRect(xPoint, yPoint, 15, rowHeight * noOfLinesInHeader);
            var rectText = new XRect(xPoint, yPoint, 15, rowHeight);
            xPoint += 15;
            //oGraphics.DrawRectangle(pen, rect);
            //DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["RowNumber"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 175, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 60 - 3, rowHeight);
            xPoint += 57;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Visa Supplier : ", rowformat);

            rectText = new XRect(xPoint, yPoint, 125 - 3, rowHeight);
            xPoint += 118;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["VisaSupplier"].ToString(), rowformat);

            rect = new XRect(xPoint, yPoint, 215, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 60 - 3, rowHeight);
            xPoint += 63;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "OP Comments : ", rowformat);

            rectText = new XRect(xPoint, yPoint, 150 - 3, rowHeight);
            xPoint += 152;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["OPComments"].ToString(), rowformat);


            rect = new XRect(xPoint, yPoint, 195, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 40 - 3, rowHeight);
            xPoint += 40;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "Remarks : ", rowformat);

            rectText = new XRect(xPoint + 3, yPoint, 155 - 3, rowHeight);
            xPoint += 155;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["Remarks1"].ToString(), rowformat);


            rect = new XRect(xPoint, yPoint, 230, rowHeight * noOfLinesInHeader);
            rectText = new XRect(xPoint + 3, yPoint, 60 - 3, rowHeight);
            xPoint += 60;
            oGraphics.DrawRectangle(pen, rect);
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, "QT Comments : ", rowformat);

            rectText = new XRect(xPoint + 3, yPoint, 155 - 3, rowHeight);
            xPoint += 165;
            DrawMultiRowString(oGraphics, _fontTableRow, _ColorTableHeader, rectText, oDr["QTComments"].ToString(), rowformat);
        }


        public Bitmap QRStringToImage(string inputString)
        {
            try
            {

                var base64Data = Regex.Match(inputString, @"data:image/(?<type>.+?),(?<data>.+)").Groups["data"].Value;

                byte[] imageBytes = Convert.FromBase64String(base64Data);


                using (MemoryStream ms = new MemoryStream(imageBytes))
                {
                    return new Bitmap(ms);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }
    }

    public class TableRow
    {
        public TableRow()
        {
            ShowTitle = false;
            Title = "";
            ShowRowHeader = true;
            MinHeightOnPage = 32;
        }

        public bool ShowTitle { get; set; }

        public string Title { get; set; }

        public DataTable DataTable { get; set; }

        public List<PDFColumn> Columns = new List<PDFColumn>();

        public int SpaceAfterTable { get; set; }

        public bool ShowRowHeader { get; set; }

        public int MinHeightOnPage { get; set; }

        public bool IsContinuous { get; set; }

        public bool MiniReciept { get; set; }
    }

    public class PDFColumn
    {
        public PDFColumn()
        {
            ShowPageTotal = false;
            ShowReportTotal = false;
            ShowLastRowValue = false;
            PageTotal = 0;
            ReportTotal = 0;
            DataField1 = "";
        }
        public enum TextAlignment
        {
            Left, Right, Center
        };
        public int Width { get; set; }
        public int Height { get; set; }
        public string Value { get; set; }
        public string DataField { get; set; }
        public string DataField1 { get; set; }
        public TextAlignment Alignment { get; set; }
        public int Padding { get; set; }
        public XRect Rect { get; set; }
        public bool ShowLastRowValue { get; set; }
        public bool ShowPageTotal { get; set; }
        public bool ShowReportTotal { get; set; }
        public decimal PageTotal { get; set; }
        public decimal ReportTotal { get; set; }
        public bool GroupRows { get; set; }
        public string GroupField { get; set; }
        public string GroupText { get; set; }
        public string GroupColumnText { get; set; }
        public int GroupCount { get; set; }
        public string LastRowValue { get; set; }
        public bool IsCurrency { get; set; }
    }

    public class InfoColumn
    {
        public InfoColumn()
        {
            FillColor = XColor.FromArgb(255, 183, 221, 232);
            QR = false;
        }
        public enum TextAlignment
        {
            Left, Right, Center
        };
        public int Width { get; set; }
        public int Height { get; set; }
        public int Padding { get; set; }
        public string Text { get; set; }
        public TextAlignment Alignment { get; set; }
        public bool Border { get; set; }
        public bool Fill { get; set; }
        public bool Header { get; set; }
        public XColor FillColor { get; set; }
        public void SetFillColor(int r, int g, int b)
        {
            FillColor = XColor.FromArgb(255, r, g, b);
        }
        public int FontSize { get; set; }
        public bool QR { get; set; }
        public int QRWidth { get; set; }
        public int QRHeight { get; set; }
        public XBrush ForeColor { get; set; }
    }

    public class InfoRow
    {
        public InfoRow()
        {
            Bottom = false;
            RePosition = 0;
        }
        public bool MiniReciept { get; set; }
        public bool Bottom { get; set; }
        public int RePosition { get; set; }
        public List<InfoColumn> Columns = new List<InfoColumn>();
    }

    public class Notes
    {
        public Notes()
        {
            ShowTitle = false;
            Title = "";
            MinHeightOnPage = 32;
            Border = true;
        }

        public bool ShowTitle { get; set; }

        public string Title { get; set; }

        public List<NotesRow> rows = new List<NotesRow>();

        public int SpaceAfterTable { get; set; }

        public int MinHeightOnPage { get; set; }

        public bool Border { get; set; }
    }

    public class NotesRow
    {
        public NotesRow()
        {
        }

        public enum TextAlignment
        {
            Left, Right, Center
        };
        public int Padding { get; set; }
        public string Text { get; set; }
        public TextAlignment Alignment { get; set; }
    }
}
