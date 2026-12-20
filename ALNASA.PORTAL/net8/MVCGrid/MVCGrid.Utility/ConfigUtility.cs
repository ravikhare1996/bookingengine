using System.ComponentModel;
using System.Configuration;

namespace MVCGrid.Utility;

internal class ConfigUtility
{
	internal const string ShowErrorsAppSettingName = "MVCGridShowErrorDetail";

	internal static T GetAppSetting<T>(string name, T defaultValue)
	{
		string value = ConfigurationManager.AppSettings[name];
		if (string.IsNullOrWhiteSpace(value))
		{
			return defaultValue;
		}
		TypeConverter converter = TypeDescriptor.GetConverter(typeof(T));
		object obj = converter.ConvertFrom(value);
		return (T)obj;
	}

	internal static bool GetShowErrorDetailsSetting()
	{
		return GetAppSetting("MVCGridShowErrorDetail", defaultValue: false);
	}
}
