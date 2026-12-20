using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using ALNASA.PORTAL.Common;
using ALNASA.PORTAL.BOL.Admin;
using Microsoft.Extensions.Configuration;
using Midwest.Security.RijndaelEncryptionAlg;
using OfficeOpenXml;
using ExcelColumn = ALNASA.PORTAL.Common.ExcelColumn;
using PdfSharp.Fonts;
using PdfSharp.Pdf.IO;

int failures = 0;
string artifacts = Path.Combine(AppContext.BaseDirectory, "artifacts");
Directory.CreateDirectory(artifacts);
void Check(string name, Action action)
{
    try { action(); Console.WriteLine("PASS " + name); }
    catch (Exception error) { failures++; Console.WriteLine("FAIL " + name + ": " + error.ToString()); }
}
void Require(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

Check("Existing password ciphertext remains compatible with Framework", () =>
{
    using var fixture = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "legacy-password-fixture.json")));
    var sample = fixture.RootElement.GetProperty("sample").GetString();
    var expected = fixture.RootElement.GetProperty("expected").GetString();
    Require(RijndaelEncryption.Encrypt(sample) == expected, "Existing accounts would produce different password ciphertext.");
});

Check("Database settings come from native configuration and fail clearly when missing", () =>
{
    PortalConfiguration.Initialize(new ConfigurationBuilder().Build());
    try { new ALNASA.PORTAL.DAL.DBObject().GetConnStr(); throw new Exception("Missing database configuration was accepted."); }
    catch (InvalidOperationException error) { Require(error.Message.Contains("ConnectionStrings:ConnStr"), "Missing configuration error was unclear."); }
    const string sample = "Server=localhost;Database=MigrationChecks;Integrated Security=true;Encrypt=true";
    PortalConfiguration.Initialize(new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string> { ["ConnectionStrings:ConnStr"] = sample }).Build());
    Require(new ALNASA.PORTAL.DAL.DBObject().GetConnStr() == sample, "Configured SQL connection was ignored.");
});

Check("English and Arabic model resources load without System.Web", () =>
{
    foreach (var name in new[] { "en", "ar" })
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
        var user = new tUsers();
        Require(CultureInfo.CurrentCulture.TwoLetterISOLanguageName == name, "Request culture was not retained.");
        var display = typeof(tUsers).GetProperty("UserName").GetCustomAttributes(typeof(DisplayAttribute), false).Cast<DisplayAttribute>().Single();
        Require(!string.IsNullOrWhiteSpace(display.GetName()), "Localized model resources were not embedded.");
    }
    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
});

Check("QR generation produces an actual PNG", () =>
{
    var value = QRCodeHandler.GetQRCode("https://example.invalid/migration/123");
    var bytes = Convert.FromBase64String(value.Substring(value.IndexOf(',') + 1));
    Require(bytes.Take(8).SequenceEqual(new byte[] {137,80,78,71,13,10,26,10}), "QR output is not PNG.");
    File.WriteAllBytes(Path.Combine(artifacts, "qr.png"), bytes);
});

Check("Existing Excel export and import preserve report values", () =>
{
    string file = Path.Combine(artifacts, "report.xlsx");
    using (var workbook = new ExcelPackage())
    {
        workbook.Workbook.Worksheets.Add("Report");
        workbook.SaveAs(new FileInfo(file));
    }
    var table = new DataTable();
    table.Columns.Add("name", typeof(string));
    table.Columns.Add("amount", typeof(decimal));
    table.Rows.Add("Migration", 123.45m);
    ExcelFile.DataTableToExcel(table, file, new List<ExcelColumn> { new ExcelColumn("Name", "name", 20), new ExcelColumn("Amount", "amount", 15) });
    var imported = ExcelFile.GetDataTableFromExcel(file);
    Require(imported.Rows.Count == 1 && imported.Rows[0][0].ToString() == "Migration", "Excel values did not survive export/import.");
    Require(imported.Rows[0][1].ToString().Contains("123.45"), "Excel amount changed.");
});

Check("Arabic shaping preserves mixed Latin identifiers", () =>
{
    string arabic = "\u0645\u0631\u062d\u0628\u0627 INV-123";
    string shaped = ArabicText.Process(arabic);
    Require(shaped.Contains("INV-123"), "Mixed Latin invoice identifier was reversed.");
    Require(shaped.Any(c => c >= '\ufe70' && c <= '\ufeff'), "Arabic glyphs were not shaped.");
    Require(ArabicText.Process("INV-123") == "INV-123", "Latin text was changed.");
});

Check("Report template generates a readable PDF with deployed fonts", () =>
{
    GlobalFontSettings.FontResolver = new PortalFontResolver(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts"));
    string file = Path.Combine(artifacts, "report.pdf");
    var table = new DataTable();
    table.Columns.Add("name");
    table.Rows.Add("Migration check");
    var column = new PDFColumn { Value = "Name", DataField = "name", Width = 150 };
    new PDFTemplate_EN().GeneratePDF(file, "Migration check", PDFTemplate_EN.PageFormat.Potrait, Path.Combine(artifacts, "qr.png"), "ALNASA", "Migration check", "", "", "", new List<PDFColumn> {column}, table, "", "");
    using var pdf = PdfReader.Open(file, PdfDocumentOpenMode.Import);
    Require(pdf.PageCount >= 1 && new FileInfo(file).Length > 500, "Generated report is empty or unreadable.");
});

Console.WriteLine($"Migration checks finished: {failures} failure(s).");
return failures == 0 ? 0 : 1;
