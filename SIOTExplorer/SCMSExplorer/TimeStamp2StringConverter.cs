using System;
using System.Globalization;
using System.Windows.Data;
using SYC.Common;

namespace SCMSExplorer;

public class TimeStamp2StringConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string result = null;
		if (value is long timeStamp)
		{
			result = TimeStampHelper.TimeStampToDateTime(timeStamp).ToString(DebugViewModel.DateTimeStringFormat);
		}
		return result;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}
}
