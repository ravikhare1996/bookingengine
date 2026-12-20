using System;
using System.Reflection;
using System.Text;
using MVCGrid.Interfaces;
using MVCGrid.Models;

namespace MVCGrid.Templating;

public class SimpleTemplatingEngine : IMVCGridTemplatingEngine
{
	public string Process(string template, TemplateModel model)
	{
		if (string.IsNullOrWhiteSpace(template))
		{
			return "";
		}
		return Format(template, model);
	}

	private string Format(string format, TemplateModel model)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder();
		StringBuilder stringBuilder2 = new StringBuilder();
		int num2 = 0;
		bool flag = false;
		int length = format.Length;
		do
		{
			char c = format[num];
			switch (c)
			{
			case '{':
				if (flag)
				{
					FormatError();
				}
				else if (num < length - 1 && format[num + 1] == '{')
				{
					stringBuilder.Append('{');
					num++;
				}
				else
				{
					num2 = num;
					flag = true;
				}
				break;
			case '}':
			{
				if (num < length - 1 && format[num + 1] == '}')
				{
					stringBuilder.Append('}');
					num++;
					break;
				}
				if (!flag)
				{
					FormatError();
				}
				flag = false;
				string text = stringBuilder2.ToString();
				Console.WriteLine(text);
				stringBuilder2.Clear();
				stringBuilder.Append(EvaluateParameter(text, model));
				break;
			}
			default:
				if (flag)
				{
					stringBuilder2.Append(c);
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			}
			num++;
		}
		while (num != format.Length);
		if (flag)
		{
			FormatError();
		}
		return stringBuilder.ToString();
	}

	private object EvaluateParameter(string name, TemplateModel model)
	{
		object obj = "";
		if (string.Compare(name, "value", ignoreCase: true) == 0)
		{
			return model.Value;
		}
		int num = name.IndexOf(".");
		if (num == -1)
		{
			throw new FormatException("Format item missing prefix: " + name);
		}
		string text = name.Substring(0, num).Trim().ToLower();
		string text2 = name.Substring(num + 1);
		string text3 = text;
		if (!(text3 == "model"))
		{
			if (text3 == "row")
			{
				if (!model.Row.Cells.ContainsKey(text2))
				{
					throw new Exception("Cannot access cell '" + text2 + "' in current row. It does not exist or has not yet been evaluated");
				}
				return model.Row.Cells[text2].HtmlText;
			}
			throw new Exception("Invalid prefix in format string: " + text);
		}
		return ReflectPropertyValue(model.Item, text2);
	}

	private static object ReflectPropertyValue(object source, string property)
	{
		object obj = source;
		string[] array = property.Split('.');
		foreach (string text in array)
		{
			PropertyInfo property2 = obj.GetType().GetProperty(text);
			if (property2 == null)
			{
				throw new Exception($"Property {text} not found on object {source.GetType().ToString()}");
			}
			obj = property2.GetValue(obj, null);
			if (obj == null)
			{
				obj = null;
				break;
			}
		}
		return obj;
	}

	private static void FormatError()
	{
		throw new FormatException("Input string was not in a correct format.");
	}
}
