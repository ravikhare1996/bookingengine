using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OfficeOpenXml;
using System.Data;
using System.IO;
using OfficeOpenXml.Style;
using OfficeOpenXml.Drawing;
using System.Drawing;
using System.Data.OleDb;
using CsvHelper;
using System.Globalization;

namespace ALNASA.PORTAL.Common
{
    public static class ExcelFile
    {
        public static DataTable GetDataTableFromExcel(string filePath, bool hasHeader = true)
        {
            try
            {

                using (var pck = new OfficeOpenXml.ExcelPackage())
                {
                    using (var stream = File.OpenRead(filePath))
                    {
                        pck.Load(stream);
                    }
                    var ws = pck.Workbook.Worksheets.First();
                    DataTable tbl = new DataTable();
                    foreach (var firstRowCell in ws.Cells[1, 1, 1, ws.Dimension.End.Column])
                    {
                        tbl.Columns.Add(hasHeader ? firstRowCell.Text.ToLower() : string.Format("Column {0}", firstRowCell.Start.Column));
                    }
                    var startRow = hasHeader ? 2 : 1;
                    for (int rowNum = startRow; rowNum <= ws.Dimension.End.Row; rowNum++)
                    {
                        var wsRow = ws.Cells[rowNum, 1, rowNum, ws.Dimension.End.Column];
                        DataRow row = tbl.Rows.Add();
                        foreach (var cell in wsRow)
                        {
                            row[cell.Start.Column - 1] = cell.Text;
                        }
                    }
                    return tbl;
                }
            }
            catch
            {
                return ReadXLSFiles(filePath);
            }
        }

        private static DataTable ReadXLSFiles(string filePath)
        {
            DataSet myDataSet = new DataSet();
            string strFileName = Path.GetFileName(filePath);
            int intFileNameLength = strFileName.Length;
            string[] FileExtention = strFileName.Split('.');
            string filename = Path.GetFileName(strFileName);
            string excelConnectionString = "";
            if (strFileName.EndsWith("xlsx"))
                excelConnectionString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0; data source={0}; Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\";", filePath);
            else if (strFileName.EndsWith("xls"))
                //excelConnectionString = string.Format("Provider=Microsoft.Jet.OLEDB.4.0; data source={0}; Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=1\";", filePath);
                excelConnectionString = string.Format("Provider=Microsoft.ACE.OLEDB.12.0;Data Source={0};Extended Properties='Excel 12.0;HDR=NO;IMEX=1;'", filePath);

            OleDbConnection excelConnection = new OleDbConnection(excelConnectionString);
            try
            {
                //Create Connection to Excel work book
                excelConnection.Open();
                System.Data.DataTable dtschema = null;

                StringBuilder sqlXL = new StringBuilder();
                dtschema = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                String firstsheetname = "";
                firstsheetname = dtschema.Rows[0]["TABLE_NAME"].ToString();

                sqlXL.Append("select * from [" + firstsheetname + "]");
                OleDbDataAdapter myCommand = new OleDbDataAdapter(sqlXL.ToString(), excelConnection);


                myCommand.Fill(myDataSet, "XLData");
                DataRow oDr = myDataSet.Tables[0].Rows[0];
                foreach (DataColumn oDc in myDataSet.Tables[0].Columns)
                {
                    oDc.ColumnName = oDr[oDc.ColumnName].ToString();
                }
                myDataSet.Tables[0].Rows[0].Delete();
                myDataSet.AcceptChanges();
                excelConnection.Close();
            }
            catch (Exception exc)
            {
                try { excelConnection.Close(); } catch { }
                //throw new System.ArgumentException("Microsoft.ACE.OLEDB.12.0/Microsoft.Jet.OLEDB.4.0 no installed", "original");
                throw new System.ArgumentException(exc.Message, exc.StackTrace.ToString());
            }
            finally
            {
                //if (System.IO.File.Exists(FilePath)) { System.IO.File.Delete(FilePath); }
            }

            return myDataSet.Tables[0];
        }

        public static void DataTableToExcel(DataTable dt, string filePath, List<ExcelColumn> excelColumns)
        {
            ExcelPackage package = new ExcelPackage(new FileInfo(filePath));
            ExcelWorkbook file = package.Workbook;
            string[] columns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG" };
            if (file != null)
            {
                if (file.Worksheets.Count > 0)
                {
                    ExcelWorksheet sheet = file.Worksheets[0];
                    int rowNum = 1;
                    //= "&24&U&\"Arial,Regular Bold\" YourTitle";

                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 64, 99, 128));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Font.Color.SetColor(Color.FromArgb(0, 255, 255, 255));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Font.Bold = true;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    sheet.Row(1).Height = 20;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Top.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Bottom.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Left.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Right.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    //header
                    int column = 1;
                    foreach (ExcelColumn excelColumn in excelColumns)
                    {
                        sheet.SetValue(rowNum, column, excelColumn.DataTextField);
                        sheet.Column(column).Width = excelColumn.Width;
                        if (excelColumn.Alignment == ExcelColumn.TextAlignment.Right)
                        {
                            sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        }
                        else if (excelColumn.Alignment == ExcelColumn.TextAlignment.Center)
                        {
                            sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }
                        column += 1;
                    }
                    rowNum++;
                    foreach (DataRow oDr in dt.Rows)
                    {
                        column = 1;
                        foreach (ExcelColumn excelColumn in excelColumns)
                        {
                            sheet.SetValue(rowNum, column, excelColumn.IsCurrency ? Settings.ConvertToCurrency(oDr[excelColumn.DataValueField].ToString()) : oDr[excelColumn.DataValueField].ToString());
                            column += 1;
                        }
                        rowNum++;
                    }
                    package.Save();
                }
            }
        }
        public static void DataTableToExcelWithLogo(DataTable dt, string filePath, List<ExcelColumn> excelColumns, string logopath, string fromdate, string todate)
        {
            ExcelPackage package = new ExcelPackage(new FileInfo(filePath));
            ExcelWorkbook file = package.Workbook;
            string[] columns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG" };
            if (file != null)
            {
                if (file.Worksheets.Count > 0)
                {
                    ExcelWorksheet sheet = file.Worksheets[0];
                    System.IO.FileInfo info = new System.IO.FileInfo(logopath);
                    string fileName = info.Name;
                    var picture = sheet.Drawings.AddPicture(info.Name, info);

                    sheet.SetValue(1, 1, "From  : " + fromdate + "   To  : " + todate);

                    picture.SetSize(45);
                    picture.SetPosition(0, 0, 1, 180);

                    int rowNum = 2;
                    //= "&24&U&\"Arial,Regular Bold\" YourTitle";

                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 64, 99, 128));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Font.Color.SetColor(Color.FromArgb(0, 255, 255, 255));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Font.Bold = true;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    sheet.Row(1).Height = 100;
                    sheet.Row(1).Merged = true;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Top.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Bottom.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Left.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Right.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    //header
                    int column = 1;
                    foreach (ExcelColumn excelColumn in excelColumns)
                    {
                        sheet.SetValue(rowNum, column, excelColumn.DataTextField);
                        sheet.Column(column).Width = excelColumn.Width;
                        if (excelColumn.Alignment == ExcelColumn.TextAlignment.Right)
                        {
                            sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        }
                        else if (excelColumn.Alignment == ExcelColumn.TextAlignment.Center)
                        {
                            sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }
                        column += 1;
                    }
                    rowNum++;
                    foreach (DataRow oDr in dt.Rows)
                    {
                        column = 1;
                        foreach (ExcelColumn excelColumn in excelColumns)
                        {
                            sheet.SetValue(rowNum, column, excelColumn.IsCurrency ? Settings.ConvertToCurrency(oDr[excelColumn.DataValueField].ToString()) : oDr[excelColumn.DataValueField].ToString());
                            column += 1;
                        }
                        rowNum++;
                    }
                    package.Save();
                }
            }
        }

        public static void GenerateExcel(string filePath, DataTable dt, List<ExcelColumn> excelColumns, string companyName, string headerText1, string headerText2, string headerText3, bool showHeader = true)
        {
            ExcelPackage package = new ExcelPackage(new FileInfo(filePath));
            ExcelWorkbook file = package.Workbook;
            string[] columns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ" };
            if (file != null)
            {
                if (file.Worksheets.Count > 0)
                {
                    ExcelWorksheet sheet = file.Worksheets[0];

                    sheet.View.FreezePanes(9, 1);

                    //System.IO.FileInfo info = new System.IO.FileInfo(logopath);
                    //string fileName = info.Name;
                    //var picture = sheet.Drawings.AddPicture(info.Name, info);
                    //picture.SetSize(100, 100);
                    //picture.SetPosition(0, 5, 0, 5);
                    //picture.Locked = true;

                    PageHeader(ref sheet, excelColumns.Count, companyName, headerText1, headerText2, headerText3);
                    int rowNum = 8;

                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 64, 99, 128));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Font.Color.SetColor(Color.FromArgb(0, 255, 255, 255));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Font.Bold = true;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Border.Bottom.Style = ExcelBorderStyle.Thick;

                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Top.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Bottom.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Left.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Right.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt.Rows.Count + rowNum)].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    //header
                    int column = 1;

                    foreach (ExcelColumn excelColumn in excelColumns)
                    {
                        sheet.SetValue(rowNum, column, excelColumn.DataTextField);
                        sheet.Column(column).Width = excelColumn.Width;
                        if (excelColumn.Alignment == ExcelColumn.TextAlignment.Right)
                        {
                            sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        }
                        else if (excelColumn.Alignment == ExcelColumn.TextAlignment.Center)
                        {
                            sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }


                        column += 1;
                    }
                    sheet.Row(rowNum).Height = 22;
                    if (!showHeader)
                    {
                        sheet.Row(rowNum).Hidden = true;
                    }
                    rowNum++;
                    foreach (DataRow oDr in dt.Rows)
                    {
                        column = 1;
                        foreach (ExcelColumn excelColumn in excelColumns)
                        {
                            string colValue = excelColumn.IsCurrency ? Settings.ConvertToCurrency(oDr[excelColumn.DataValueField].ToString()) : oDr[excelColumn.DataValueField].ToString();
                            //sheet.SetValue(rowNum, column, colValue);
                            var cell = sheet.Cells[rowNum, column];
                            if (excelColumn.DataType == "decimal")
                            {
                                cell.Style.Numberformat.Format = "0.00";
                                cell.Value = Convert.ToDouble(colValue);
                            }
                            else if (excelColumn.DataType == "number")
                            {
                                cell.Style.Numberformat.Format = "0";
                                cell.Value = Convert.ToInt32(colValue); ;
                            }
                            else
                                cell.Value = colValue;
                            column += 1;
                        }
                        sheet.Row(rowNum).Height = 18;
                        rowNum++;
                    }
                    package.Save();
                }
            }
        }

        public static void PageHeader(ref ExcelWorksheet sheet, int noOfColumns, string companyName, string headerText1, string headerText2, string headerText3)
        {
            sheet.Row(1).Height = 25;
            sheet.Row(3).Height = 18;
            sheet.Row(4).Height = 18;
            sheet.Row(5).Height = 18;
            sheet.Row(6).Height = 18;
            sheet.Row(7).Height = 18;
            string[] strAddress = headerText1.Split('~');

            sheet.Cells[1, 1, 1, noOfColumns].Merge = true;
            sheet.Cells[1, 1, 1, noOfColumns].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            sheet.Cells[1, 1, 1, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 64, 99, 128));
            sheet.Cells[1, 1, 1, noOfColumns].Style.Font.Color.SetColor(Color.FromArgb(0, 255, 255, 255));
            sheet.Cells[1, 1, 1, noOfColumns].Style.Font.Bold = true;
            sheet.Cells[1, 1, 1, noOfColumns].Style.Font.Size = 12;
            sheet.Cells[1, 1, 1, noOfColumns].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
            sheet.Cells[1, 1, 1, noOfColumns].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            sheet.Cells[1, 1].Value = companyName;

            sheet.Cells[2, 1, 2, noOfColumns].Merge = true;
            sheet.Cells[2, 1, 2, noOfColumns].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            sheet.Cells[2, 1, 2, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 255, 255, 255));
            sheet.Cells[2, 1, 2, noOfColumns].Style.Font.Color.SetColor(Color.FromArgb(0, 255, 255, 255));
            sheet.Cells[2, 1, 2, noOfColumns].Style.Font.Bold = true;
            sheet.Cells[2, 1, 2, noOfColumns].Style.Font.Size = 12;
            sheet.Cells[2, 1, 2, noOfColumns].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
            sheet.Cells[2, 1, 2, noOfColumns].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            sheet.Cells[2, 1].Value = "";
            sheet.Row(2).Hidden = true;

            sheet.Cells[3, 1, 3, noOfColumns].Merge = true;
            sheet.Cells[3, 1, 3, noOfColumns].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            sheet.Cells[3, 1, 3, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 255, 255, 255));
            //sheet.Cells[3, 1, 3, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 145, 176, 201));
            //sheet.Cells[3, 1, 3, noOfColumns].Style.Font.Color.SetColor(Color.FromArgb(0, 51, 52, 52));
            sheet.Cells[3, 1, 3, noOfColumns].Style.Font.Bold = true;
            sheet.Cells[3, 1, 3, noOfColumns].Style.Font.Size = 11;
            sheet.Cells[3, 1, 3, noOfColumns].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
            sheet.Cells[3, 1, 3, noOfColumns].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            sheet.Cells[3, 1].Value = strAddress[0];

            sheet.Cells[4, 1, 4, noOfColumns].Merge = true;
            sheet.Cells[4, 1, 4, noOfColumns].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            sheet.Cells[4, 1, 4, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 255, 255, 255));
            //sheet.Cells[4, 1, 4, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 145, 176, 201));
            //sheet.Cells[4, 1, 4, noOfColumns].Style.Font.Color.SetColor(Color.FromArgb(0, 51, 52, 52));
            sheet.Cells[4, 1, 4, noOfColumns].Style.Font.Bold = true;
            sheet.Cells[4, 1, 4, noOfColumns].Style.Font.Size = 11;
            sheet.Cells[4, 1, 4, noOfColumns].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
            sheet.Cells[4, 1, 4, noOfColumns].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            sheet.Cells[4, 1].Value = strAddress.Length >= 2 ? strAddress[1] : "";

            sheet.Cells[5, 1, 5, noOfColumns].Merge = true;
            sheet.Cells[5, 1, 5, noOfColumns].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            sheet.Cells[5, 1, 5, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 255, 255, 255));
            //sheet.Cells[5, 1, 5, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 145, 176, 201));
            //sheet.Cells[5, 1, 5, noOfColumns].Style.Font.Color.SetColor(Color.FromArgb(0, 51, 52, 52));
            sheet.Cells[5, 1, 5, noOfColumns].Style.Font.Bold = true;
            sheet.Cells[5, 1, 5, noOfColumns].Style.Font.Size = 11;
            sheet.Cells[5, 1, 5, noOfColumns].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
            sheet.Cells[5, 1, 5, noOfColumns].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            sheet.Cells[5, 1].Value = strAddress.Length >= 3 ? strAddress[2] : ""; ;

            sheet.Cells[6, 1, 6, noOfColumns].Merge = true;
            sheet.Cells[6, 1, 6, noOfColumns].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            sheet.Cells[6, 1, 6, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 255, 255, 255));
            //sheet.Cells[5, 1, 5, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 145, 176, 201));
            //sheet.Cells[5, 1, 5, noOfColumns].Style.Font.Color.SetColor(Color.FromArgb(0, 51, 52, 52));
            sheet.Cells[6, 1, 6, noOfColumns].Style.Font.Bold = true;
            sheet.Cells[6, 1, 6, noOfColumns].Style.Font.Size = 11;
            sheet.Cells[6, 1, 6, noOfColumns].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
            sheet.Cells[6, 1, 6, noOfColumns].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            sheet.Cells[6, 1].Value = headerText2;

            sheet.Cells[7, 1, 7, noOfColumns].Merge = true;
            sheet.Cells[7, 1, 7, noOfColumns].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            sheet.Cells[7, 1, 7, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 255, 255, 255));
            //sheet.Cells[5, 1, 5, noOfColumns].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 145, 176, 201));
            //sheet.Cells[5, 1, 5, noOfColumns].Style.Font.Color.SetColor(Color.FromArgb(0, 51, 52, 52));
            sheet.Cells[7, 1, 7, noOfColumns].Style.Font.Bold = true;
            sheet.Cells[7, 1, 7, noOfColumns].Style.Font.Size = 11;
            sheet.Cells[7, 1, 7, noOfColumns].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
            sheet.Cells[7, 1, 7, noOfColumns].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            sheet.Cells[7, 1].Value = headerText3;
        }

        public static void GenerateFooter(int rowNo, string filePath, List<FooterColumn> footerColumns)
        {

            ExcelPackage package = new ExcelPackage(new FileInfo(filePath));
            ExcelWorkbook file = package.Workbook;
            string[] columns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG", "AH", "AI", "AJ", "AK", "AL", "AM", "AN", "AO", "AP", "AQ", "AR", "AS", "AT", "AU", "AV", "AW", "AX", "AY", "AZ" };
            if (file != null)
            {
                if (file.Worksheets.Count > 0)
                {
                    ExcelWorksheet sheet = file.Worksheets[0];
                    int column = 1;
                    foreach (FooterColumn footerColumn in footerColumns)
                    {
                        sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Merge = true;
                        sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 64, 99, 128));
                        sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.Font.Color.SetColor(Color.FromArgb(0, 255, 255, 255));
                        if (footerColumn.Bold)
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.Font.Bold = true;
                        sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.Font.Size = 12;
                        if (footerColumn.Alignment == FooterColumn.TextAlignment.Center)
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
                        else if (footerColumn.Alignment == FooterColumn.TextAlignment.Right)
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        else if (footerColumn.Alignment == FooterColumn.TextAlignment.Left)
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Value = footerColumn.ColumnValue;
                        if (footerColumn.DataType == "decimal")
                        {
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.Numberformat.Format = "0.00";
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Value = Convert.ToDouble(footerColumn.ColumnValue);
                        }
                        else if (footerColumn.DataType == "number")
                        {
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Style.Numberformat.Format = "0";
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Value = Convert.ToInt32(footerColumn.ColumnValue); ;
                        }
                        else
                            sheet.Cells[rowNo, column, rowNo, column + footerColumn.ColSpan - 1].Value = footerColumn.ColumnValue;
                        column += footerColumn.ColSpan;
                    }
                    package.Save();
                }
            }
        }
        public static void GenerateRoomTariffExcel(string filePath, DataTable dt1, DataTable dt2, List<ExcelColumn> excelColumns, string companyName, string headerText1, string headerText2, string headerText3, bool showHeader = true)
        {
            ExcelPackage package = new ExcelPackage(new FileInfo(filePath));
            ExcelWorkbook file = package.Workbook;
            string[] columns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG" };
            if (file != null)
            {
                if (file.Worksheets.Count > 0)
                {
                    ExcelWorksheet sheet = file.Worksheets[0];

                    sheet.View.FreezePanes(9, 1);

                    //System.IO.FileInfo info = new System.IO.FileInfo(logopath);
                    //string fileName = info.Name;
                    //var picture = sheet.Drawings.AddPicture(info.Name, info);
                    //picture.SetSize(100, 100);
                    //picture.SetPosition(0, 5, 0, 5);
                    //picture.Locked = true;

                    PageHeader(ref sheet, excelColumns.Count, companyName, headerText1, headerText2, headerText3);
                    int rowNum = 8;

                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 64, 99, 128));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Font.Color.SetColor(Color.FromArgb(0, 255, 255, 255));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Font.Bold = true;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + rowNum].Style.Border.Bottom.Style = ExcelBorderStyle.Thick;

                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.Border.Top.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.Border.Bottom.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.Border.Left.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.Border.Right.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[excelColumns.Count - 1] + (dt1.Rows.Count + rowNum) + (dt2.Rows.Count + rowNum)].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    //header
                    int column = 1;

                    foreach (ExcelColumn excelColumn in excelColumns)
                    {
                        sheet.SetValue(rowNum, column, excelColumn.DataTextField);
                        sheet.Column(column).Width = excelColumn.Width;
                        if (excelColumn.Alignment == ExcelColumn.TextAlignment.Right)
                        {
                            sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        }
                        else if (excelColumn.Alignment == ExcelColumn.TextAlignment.Center)
                        {
                            sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        }
                        column += 1;
                    }
                    sheet.Row(rowNum).Height = 22;
                    if (!showHeader)
                    {
                        sheet.Row(rowNum).Hidden = true;
                    }
                    rowNum++;
                    foreach (DataRow oDr1 in dt1.Rows)
                    {
                        sheet.Cells[rowNum, 1, rowNum, excelColumns.Count].Merge = true;
                        sheet.Cells[rowNum, 1, rowNum, excelColumns.Count].Style.HorizontalAlignment = ExcelHorizontalAlignment.Left;
                        sheet.Cells[rowNum, 1, rowNum, excelColumns.Count].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        sheet.Cells[rowNum, 1, rowNum, excelColumns.Count].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 219, 241, 251));
                        sheet.SetValue(rowNum, 1, oDr1["RoomType"].ToString());
                        sheet.Row(rowNum).Height = 18;
                        rowNum++;
                        foreach (DataRow oDr in dt2.Select("RoomTypeId=" + oDr1["RoomTypeId"].ToString()))
                        {
                            column = 1;
                            foreach (ExcelColumn excelColumn in excelColumns)
                            {
                                string colValue = excelColumn.IsCurrency ? Settings.ConvertToCurrency(oDr[excelColumn.DataValueField].ToString()) : oDr[excelColumn.DataValueField].ToString();
                                var cell = sheet.Cells[rowNum, column];
                                if (excelColumn.DataType == "decimal")
                                {
                                    cell.Style.Numberformat.Format = "0.00";
                                    cell.Value = Convert.ToDouble(colValue);
                                }
                                else if (excelColumn.DataType == "number")
                                {
                                    cell.Style.Numberformat.Format = "0";
                                    cell.Value = Convert.ToInt32(colValue); ;
                                }
                                else
                                    cell.Value = colValue;
                                //sheet.SetValue(rowNum, column, excelColumn.IsCurrency ? Settings.ConvertToCurrency(oDr[excelColumn.DataValueField].ToString()) : oDr[excelColumn.DataValueField].ToString());
                                column += 1;
                            }
                            sheet.Row(rowNum).Height = 18;
                            rowNum++;
                        }
                    }
                    package.Save();
                }
            }
        }

        public static DataTable GetDataTableFromCSV(string filePath, bool hasHeader = true)
        {
            try
            {
                var cfg = new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    HeaderValidated = null,
                    Mode = CsvMode.RFC4180,
                    //Delimiter = ","
                };
                var result = new DataTable();
                using (var sr = new StreamReader(filePath, Encoding.UTF8, false, 16384 * 2))
                {
                    using (var rdr = new CsvReader(sr, cfg))
                    using (var dataRdr = new CsvDataReader(rdr))
                    {
                        result.Load(dataRdr);
                    }
                }
                if (result.Rows.Count <= 0)
                {
                    cfg = new CsvHelper.Configuration.CsvConfiguration(CultureInfo.InvariantCulture)
                    {
                        HasHeaderRecord = false,
                        Delimiter = ","
                    };
                    result = new DataTable();
                    using (var sr = new StreamReader(filePath, Encoding.UTF8, false, 16384 * 2))
                    {
                        using (var rdr = new CsvReader(sr, cfg))
                        using (var dataRdr = new CsvDataReader(rdr))
                        {
                            result.Load(dataRdr);
                        }
                    }
                }
                return result;
            }
            catch
            {
                return new DataTable();
            }
        }

        public static void GenerateFloorPlanExcel(DataTable dt, string filePath)
        {
            ExcelPackage package = new ExcelPackage(new FileInfo(filePath));
            ExcelWorkbook file = package.Workbook;
            string[] columns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z", "AA", "AB", "AC", "AD", "AE", "AF", "AG" };
            if (file != null)
            {
                if (file.Worksheets.Count > 0)
                {
                    ExcelWorksheet sheet = file.Worksheets[0];
                    int rowNum = 1;
                    //= "&24&U&\"Arial,Regular Bold\" YourTitle";

                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + rowNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + rowNum].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 64, 99, 128));
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + rowNum].Style.Font.Color.SetColor(Color.FromArgb(0, 255, 255, 255));
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + rowNum].Style.Font.Bold = true;
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + rowNum].Style.HorizontalAlignment = ExcelHorizontalAlignment.CenterContinuous;
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + rowNum].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    sheet.Row(1).Height = 20;
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Top.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Left.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Top.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Bottom.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Left.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + (dt.Rows.Count + rowNum)].Style.Border.Right.Color.SetColor(Color.FromArgb(0, 0, 0, 0));
                    //header
                    int column = 1;
                    sheet.SetValue(rowNum, column, "Floor No");
                    sheet.Column(column).Width = 10;
                    sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    column += 1;
                    sheet.Cells["B" + rowNum + ":" + columns[dt.Columns.Count - 1] + rowNum].Merge = true;
                    sheet.SetValue(rowNum, column, "Floor Room No");
                    sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                    column = 1;
                    foreach (DataColumn tblColumn in dt.Columns)
                    {
                        sheet.Column(column).Width = 12;
                        sheet.Column(column).Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                        sheet.Column(column).Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                        if (column > (dt.Columns.Count - 7))
                            sheet.Column(column).Width = 22;
                        column += 1;
                    }

                    rowNum++;
                    foreach (DataRow oDr in dt.Rows)
                    {
                        column = 1;
                        foreach (DataColumn tblColumn in dt.Columns)
                        {
                            if (oDr[0].ToString().ToLower() == "res no" && oDr[tblColumn.ColumnName].ToString() == "" && column < dt.Columns.Count - 7)
                            {
                                sheet.Cells[columns[column] + rowNum + ":" + columns[column] + rowNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                sheet.Cells[columns[column] + rowNum + ":" + columns[column] + rowNum].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 125, 191, 145));
                            }
                            else if (oDr[0].ToString().ToLower() == "res no" && oDr[tblColumn.ColumnName].ToString() == "" && column < dt.Columns.Count - 7)
                            {
                                sheet.Cells[columns[column] + rowNum + ":" + columns[column] + rowNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                sheet.Cells[columns[column] + rowNum + ":" + columns[column] + rowNum].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 255, 255, 255));
                            }
                            else
                            {
                                sheet.Cells[columns[column] + rowNum + ":" + columns[column] + rowNum].Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                                sheet.Cells[columns[column] + rowNum + ":" + columns[column] + rowNum].Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 255, 255, 255));
                            }
                            if (oDr[0].ToString().ToLower() == "empty")
                            {
                                oDr[0] = "";
                                sheet.Cells["A" + rowNum + ":" + columns[dt.Columns.Count - 1] + rowNum].Merge = true;
                                break;
                            }
                            else
                            {
                                sheet.SetValue(rowNum, column, oDr[tblColumn.ColumnName].ToString());
                            }
                            column += 1;
                        }
                        sheet.Row(rowNum).Height = 20;
                        rowNum++;
                    }
                    package.Save();
                }
            }
        }
    }

    public class ExcelColumn
    {
        public enum TextAlignment
        {
            Left, Right, Center
        };

        public ExcelColumn(string dataTextField, string dataValueField, int width)
        {
            this.DataTextField = dataTextField;
            this.DataValueField = dataValueField;
            this.Width = width;
            this.DataType = "string";
        }
        public ExcelColumn(string dataTextField, string dataValueField, int width, TextAlignment textAlignment)
        {
            this.DataTextField = dataTextField;
            this.DataValueField = dataValueField;
            this.Width = width;
            this.Alignment = textAlignment;
            this.DataType = "string";
        }
        public ExcelColumn(string dataTextField, string dataValueField, int width, TextAlignment textAlignment, string dataType)
        {
            this.DataTextField = dataTextField;
            this.DataValueField = dataValueField;
            this.Width = width;
            this.Alignment = textAlignment;
            this.DataType = dataType;
        }

        public ExcelColumn(string dataTextField, string dataValueField, int width, TextAlignment textAlignment, bool currency)
        {
            this.DataTextField = dataTextField;
            this.DataValueField = dataValueField;
            this.Width = width;
            this.Alignment = textAlignment;
            this.IsCurrency = currency;
            this.DataType = "string";
        }
        public string DataTextField { get; set; }
        public string DataValueField { get; set; }
        public string DataType { get; set; }//"string","number","decimal"
        public int Width { get; set; }
        public TextAlignment Alignment { get; set; }

        public bool IsCurrency { get; set; }
    }

    public class FooterColumn
    {
        public enum TextAlignment
        {
            Left, Right, Center
        };

        public FooterColumn(string ColumnValue, int ColSpan, string dataType, TextAlignment textAlignment, System.Drawing.Color fillColor, System.Drawing.Color textColor, bool bold = true)
        {
            this.ColumnValue = ColumnValue;
            this.ColSpan = ColSpan;
            this.DataType = dataType;
            this.FillColor = fillColor;
            this.TextColor = textColor;
            this.Bold = bold;
            Alignment = textAlignment;
        }
        public int ColSpan { get; set; }
        public string ColumnValue { get; set; }
        public string DataType { get; set; }//"string","number","decimal"
        public System.Drawing.Color FillColor { get; set; }
        public System.Drawing.Color TextColor { get; set; }
        public bool Bold { get; set; }
        public TextAlignment Alignment { get; set; }
    }

}
