using System;
using System.IO;
using System.Text;
using System.Web;

using MVCGrid.Interfaces;
using MVCGrid.Models;

namespace MVCGrid.Rendering;

public class CsvRenderingEngine : IMVCGridRenderingEngine
{
	public bool AllowsPaging => false;

	public virtual string GetFilename()
	{
		return "export.xls";
	}

	public virtual void PrepareResponse(HttpResponse httpResponse)
	{
		httpResponse.Clear();
		httpResponse.ContentEncoding = Encoding.Unicode;
		httpResponse.BinaryWrite(Encoding.Unicode.GetPreamble());
		httpResponse.Charset = "";
		httpResponse.ContentType = "vnd.openxmlformats-officedocument.spreadsheetml.sheet";
		httpResponse.AddHeader("content-disposition", "attachment; filename=\"" + GetFilename() + "\"");
	}

	public void Render(RenderingModel model, GridContext gridContext, TextWriter outputStream)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<table><tr>");
		if (gridContext.GridName.ToLower() == "busgrid")
		{
			stringBuilder.Append("<td>رقم الحافلة</td><td>شركة النقل</td><td>رقم الاستمارة</td><td>الشركة المصنعة</td><td>سنة الصنع</td><td>رقم اللوحة</td>");
		}
		else
		{
			stringBuilder.Append("<td>الوظيفة</td><td>اسم المستخدم</td><td>رقم الهوية</td><td>رقم الجوال</td><td>المكتب</td>");
		}
		stringBuilder.Append("</tr>");
		foreach (Row row in model.Rows)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			stringBuilder2.Append("<tr>");
			foreach (Column column in model.Columns)
			{
				if (!(gridContext.QueryOptions.RenderingEngineName == "export") || !(column.Name.ToLower() == "edit"))
				{
					Cell cell = row.Cells[column.Name];
					string plainText = cell.PlainText;
					stringBuilder2.Append("<td>" + plainText + "</td>");
				}
			}
			stringBuilder2.Append("</tr>");
			stringBuilder.Append(stringBuilder2);
		}
		stringBuilder.Append("</table>");
		outputStream.Write(stringBuilder.ToString());
	}

	private string CsvEncode(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return "\"\"";
		}
		string arg = s.Replace("\"", "\"\"");
		return $"\"{arg}\"";
	}

	public void RenderContainer(ContainerRenderingModel model, TextWriter outputStream)
	{
		throw new NotImplementedException("Csv Rendering Engine has no container");
	}
}
