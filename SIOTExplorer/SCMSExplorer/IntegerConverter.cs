using System;
using System.Globalization;
using System.Windows.Data;
using SYC.CustomMessageBox;

namespace SCMSExplorer;

public class IntegerConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return value;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		if (value.ToString() == "")
		{
			SYCMessageBox.Show("抱歉，该项输入不可为空!");
			return 0;
		}
		int result = 0;
		if (int.TryParse(value.ToString(), out result) && result > 0)
		{
			return result;
		}
		SYCMessageBox.Show("抱歉，该项只能输入正数，请重新输入!");
		return 0;
	}
}
