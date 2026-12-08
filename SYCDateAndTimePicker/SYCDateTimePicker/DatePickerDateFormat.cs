using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;

namespace SYCDateTimePicker;

public class DatePickerDateFormat
{
	private class DatePickerDateTimeConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
		{
			string item = ((Tuple<DatePicker, string>)parameter).Item2;
			DateTime? selectedDate = (DateTime?)value;
			return DateTimeToString(item, selectedDate);
		}

		public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
		{
			Tuple<DatePicker, string> tupleParam = (Tuple<DatePicker, string>)parameter;
			string dateStr = (string)value;
			return StringToDateTime(tupleParam.Item1, tupleParam.Item2, dateStr);
		}

		public static string DateTimeToString(string formatStr, DateTime? selectedDate)
		{
			if (!selectedDate.HasValue)
			{
				return null;
			}
			return selectedDate.Value.ToString(formatStr);
		}

		public static DateTime? StringToDateTime(DatePicker datePicker, string formatStr, string dateStr)
		{
			bool canParse = DateTime.TryParseExact(dateStr, formatStr, CultureInfo.CurrentCulture, DateTimeStyles.None, out var date);
			if (!canParse)
			{
				canParse = DateTime.TryParse(dateStr, CultureInfo.CurrentCulture, DateTimeStyles.None, out date);
			}
			if (!canParse)
			{
				return datePicker.SelectedDate;
			}
			return date;
		}
	}

	public static readonly DependencyProperty DateFormatProperty = DependencyProperty.RegisterAttached("DateFormat", typeof(string), typeof(DatePickerDateFormat), new PropertyMetadata(OnDateFormatChanged));

	public static string GetDateFormat(DependencyObject dobj)
	{
		return (string)dobj.GetValue(DateFormatProperty);
	}

	public static void SetDateFormat(DependencyObject dobj, string value)
	{
		dobj.SetValue(DateFormatProperty, value);
	}

	private static void OnDateFormatChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		DatePicker datePicker = (DatePicker)dobj;
		Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action<DatePicker>(ApplyDateFormat), datePicker);
	}

	private static void ApplyDateFormat(DatePicker datePicker)
	{
		Binding binding = new Binding("SelectedDate")
		{
			RelativeSource = new RelativeSource
			{
				AncestorType = typeof(DatePicker)
			},
			Converter = new DatePickerDateTimeConverter(),
			ConverterParameter = new Tuple<DatePicker, string>(datePicker, GetDateFormat(datePicker))
		};
		TextBox templateTextBox = GetTemplateTextBox(datePicker);
		templateTextBox.SetBinding(TextBox.TextProperty, binding);
		templateTextBox.PreviewKeyDown -= TextBoxOnPreviewKeyDown;
		templateTextBox.PreviewKeyDown += TextBoxOnPreviewKeyDown;
		datePicker.CalendarOpened -= DatePickerOnCalendarOpened;
		datePicker.CalendarOpened += DatePickerOnCalendarOpened;
	}

	private static TextBox GetTemplateTextBox(Control control)
	{
		control.ApplyTemplate();
		return (TextBox)control.Template.FindName("PART_TextBox", control);
	}

	private static void TextBoxOnPreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return)
		{
			e.Handled = true;
			TextBox textBox = (TextBox)sender;
			DatePicker datePicker = (DatePicker)textBox.TemplatedParent;
			string dateStr = textBox.Text;
			string formatStr = GetDateFormat(datePicker);
			datePicker.SelectedDate = DatePickerDateTimeConverter.StringToDateTime(datePicker, formatStr, dateStr);
		}
	}

	private static void DatePickerOnCalendarOpened(object sender, RoutedEventArgs e)
	{
		DatePicker datePicker = (DatePicker)sender;
		TextBox templateTextBox = GetTemplateTextBox(datePicker);
		string formatStr = GetDateFormat(datePicker);
		templateTextBox.Text = DatePickerDateTimeConverter.DateTimeToString(formatStr, datePicker.SelectedDate);
	}
}
