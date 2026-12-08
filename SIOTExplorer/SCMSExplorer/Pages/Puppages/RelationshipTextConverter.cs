using System;
using System.Globalization;
using System.Windows.Data;
using SYC.Common;

namespace SCMSExplorer.Pages.Puppages;

public class RelationshipTextConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string result = "#ffffff";
		if (value is ComboBoxItem<LogicalOperationEnum> comboBoxItem)
		{
			if (comboBoxItem.Value == LogicalOperationEnum.And)
			{
				result = "#C68289";
			}
			else if (comboBoxItem.Value == LogicalOperationEnum.Or)
			{
				result = "#40A18D";
			}
		}
		else
		{
			string text = value?.ToString();
			if (text == "与")
			{
				result = "#C68289";
			}
			else if (text == "或")
			{
				result = "#40A18D";
			}
		}
		return result;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
