using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SYCDateAndTimePicker;

public partial class SYCDateTimePicker : UserControl, IComponentConnector
{
	public static readonly DependencyProperty TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(SYCDateTimePicker), new PropertyMetadata(null));

	public static readonly DependencyProperty SelectedItemProperty = DependencyProperty.Register("SelectedItem", typeof(string), typeof(SYCDateTimePicker), new PropertyMetadata(SelectedItemPropertyChanged));

	public static readonly DependencyProperty SelectedDatesProperty = DependencyProperty.Register("SelectedDates", typeof(string), typeof(SYCDateTimePicker), new PropertyMetadata(SelectedDatesPropertyChanged));

	public static readonly DependencyProperty SelectedTimeProperty = DependencyProperty.Register("SelectedTime", typeof(string), typeof(SYCDateTimePicker), new PropertyMetadata(SelectedTimePropertyChanged));

	public static readonly DependencyProperty SYCFormatProperty = DependencyProperty.Register("SYCFormat", typeof(string), typeof(SYCDateTimePicker), new PropertyMetadata("yyyy-MM-dd HH:mm:ss", SYCFormatPropertyChanged));

	public static readonly DependencyProperty SYCLanguageProperty = DependencyProperty.Register("SYCLanguage", typeof(SYCLanguageEnum), typeof(SYCDateTimePicker), new PropertyMetadata(SYCLanguageEnum.CN));

	public static readonly DependencyProperty SYCShowModelProperty = DependencyProperty.Register("SYCShowModel", typeof(SYCShowModelEnum), typeof(SYCDateTimePicker), new PropertyMetadata(SYCShowModelEnum.All));

	public static readonly DependencyProperty SYCTypeProperty = DependencyProperty.Register("SYCType", typeof(SYCTypeEnum), typeof(SYCDateTimePicker), new PropertyMetadata(SYCTypeEnum.DateTimePicker, SYCTypePropertyChanged));

	public TextDecorationCollection TextDecorations
	{
		get
		{
			return (TextDecorationCollection)GetValue(TextDecorationsProperty);
		}
		set
		{
			SetValue(TextDecorationsProperty, value);
		}
	}

	public string SelectedItem
	{
		get
		{
			return (string)GetValue(SelectedItemProperty);
		}
		set
		{
			SetValue(SelectedItemProperty, value);
		}
	}

	public string SelectedDates
	{
		get
		{
			return (string)GetValue(SelectedDatesProperty);
		}
		set
		{
			SetValue(SelectedDatesProperty, value);
		}
	}

	public string SelectedTime
	{
		get
		{
			return (string)GetValue(SelectedTimeProperty);
		}
		set
		{
			SetValue(SelectedTimeProperty, value);
		}
	}

	public string SYCFormat
	{
		get
		{
			return (string)GetValue(SYCFormatProperty);
		}
		set
		{
			SetValue(SYCFormatProperty, value);
		}
	}

	public SYCLanguageEnum SYCLanguage
	{
		get
		{
			return (SYCLanguageEnum)GetValue(SYCLanguageProperty);
		}
		set
		{
			SetValue(SYCLanguageProperty, value);
		}
	}

	public SYCShowModelEnum SYCShowModel
	{
		get
		{
			return (SYCShowModelEnum)GetValue(SYCShowModelProperty);
		}
		set
		{
			SetValue(SYCShowModelProperty, value);
		}
	}

	public SYCTypeEnum SYCType
	{
		get
		{
			return (SYCTypeEnum)GetValue(SYCTypeProperty);
		}
		set
		{
			SetValue(SYCTypeProperty, value);
		}
	}

	public static void SelectedItemPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && dobj != null && dobj is SYCDateTimePicker uc && !string.IsNullOrEmpty(uc.SelectedItem))
		{
			string stringSelectedItem = uc.SelectedItem;
			if (uc.SelectedItem.Length == 4 && int.TryParse(uc.SelectedItem, out var year))
			{
				stringSelectedItem = year + "-01-01";
			}
			if (DateTime.TryParse(stringSelectedItem, out var dt))
			{
				uc.SelectedDates = dt.Date.ToString("yyyy-MM-dd");
				uc.SelectedTime = dt.ToString("HH:mm:ss");
				uc.SelectedItem = dt.ToString(uc.SYCFormat);
			}
		}
	}

	public static void SelectedDatesPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && dobj != null && dobj is SYCDateTimePicker uc && !string.IsNullOrEmpty(uc.SelectedDates) && DateTime.TryParse(uc.SelectedDates, out var dtDate))
		{
			string str = dtDate.Date.ToString("yyyy-MM-dd");
			uc.SelectedDates = str;
			string stringSelectedItem = uc.SelectedItem;
			if (uc.SelectedItem.Length == 4 && int.TryParse(uc.SelectedItem, out var year))
			{
				stringSelectedItem = year + "-01-01";
			}
			if (DateTime.TryParse(stringSelectedItem, out var dtDateTime))
			{
				uc.SelectedItem = dtDate.AddHours(dtDateTime.Hour).AddMinutes(dtDateTime.Minute).AddSeconds(dtDateTime.Second)
					.ToString(uc.SYCFormat);
			}
		}
	}

	public static void SelectedTimePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && dobj != null && dobj is SYCDateTimePicker uc && !string.IsNullOrEmpty(uc.SelectedDates) && DateTime.TryParse(uc.SelectedDates, out var dtDate))
		{
			dtDate.Date.ToString("yyyy-MM-dd");
			if (DateTime.TryParse(uc.SelectedDates + e.NewValue, out var dtDateTime))
			{
				uc.SelectedItem = dtDateTime.ToString(uc.SYCFormat);
			}
		}
	}

	private static void SYCFormatPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is SYCDateTimePicker uc && DateTime.TryParse(uc.SelectedItem, out var dt))
		{
			uc.SelectedItem = dt.ToString(uc.SYCFormat);
		}
	}

	private static void SYCTypePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is SYCDateTimePicker uc)
		{
			if (uc.SYCType == SYCTypeEnum.DatePicker)
			{
				uc.border.Visibility = Visibility.Collapsed;
				uc.selectedTimeGrid.Visibility = Visibility.Collapsed;
			}
			else if (uc.SYCType == SYCTypeEnum.DateTimePicker)
			{
				uc.border.Visibility = Visibility.Visible;
				uc.selectedTimeGrid.Visibility = Visibility.Visible;
			}
		}
	}

	public SYCDateTimePicker()
	{
		InitializeComponent();
		PART_TextBox.DataContext = this;
		calendar.DataContext = this;
		textbox.DataContext = this;
	}

	private void _calendarToggleButton_Click(object sender, RoutedEventArgs e)
	{
		string stringSelectedItem = SelectedItem;
		if (SelectedItem.Length == 4 && int.TryParse(SelectedItem, out var year))
		{
			stringSelectedItem = year + "-01-01";
		}
		if (DateTime.TryParse(stringSelectedItem, out var dt))
		{
			SelectedDates = dt.Date.ToString("yyyy-MM-dd");
			SelectedTime = dt.ToString("HH:mm:ss");
		}
		else
		{
			SelectedDates = DateTime.Now.Date.ToString("yyyy-MM-dd");
			SelectedItem = DateTime.Now.ToString(SYCFormat);
			SelectedTime = DateTime.Now.ToString("HH:mm:ss");
		}
	}

	private void UpButton_Click(object sender, RoutedEventArgs e)
	{
		AddTime(1);
	}

	private void DownButton_Click(object sender, RoutedEventArgs e)
	{
		AddTime(-1);
	}

	public void AddTime(int argTime)
	{
		int start = textbox.SelectionStart;
		DateTime dt2;
		if (DateTime.TryParse(SelectedTime, out var dt))
		{
			dt = DateTime.Parse(SelectedDates + " " + SelectedTime);
			dt = start switch
			{
				0 => dt.AddHours(argTime), 
				3 => dt.AddMinutes(argTime), 
				6 => dt.AddSeconds(argTime), 
				_ => dt.AddHours(argTime), 
			};
			SelectedDates = dt.Date.ToString("yyyy-MM-dd");
			SelectedItem = dt.ToString(SYCFormat);
			SelectedTime = dt.ToString("HH:mm:ss");
		}
		else if (DateTime.TryParse(SelectedItem, out dt2))
		{
			SelectedTime = dt2.ToString("HH:mm:ss");
		}
		else
		{
			DateTime nowdt = DateTime.Now;
			SelectedDates = nowdt.Date.ToString("yyyy-MM-dd");
			SelectedItem = nowdt.ToString(SYCFormat);
			SelectedTime = nowdt.ToString("HH:mm:ss");
		}
		SetTextBoxSelection(start);
	}

	private void textbox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (DateTime.TryParse(SelectedDates + " " + (sender as TextBox).Text, out var dt))
		{
			SelectedTime = (sender as TextBox).Text;
			SelectedItem = dt.ToString(SYCFormat);
		}
	}

	private void PART_TextBox_LostFocus(object sender, RoutedEventArgs e)
	{
		if (DateTime.TryParse((sender as TextBox).Text, out var _))
		{
			SelectedItem = (sender as TextBox).Text;
		}
	}

	private void textbox_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		int start = textbox.SelectionStart;
		int len = textbox.SelectionLength;
		int end = start + len;
		if (!DateTime.TryParse(SelectedTime, out var _))
		{
			return;
		}
		switch (len)
		{
		case 0:
			if (end >= 0 && end <= 2)
			{
				SetTextBoxSelection(0);
			}
			else if (end >= 3 && end <= 5)
			{
				SetTextBoxSelection(3);
			}
			else if (end >= 6 && end <= 8)
			{
				SetTextBoxSelection(6);
			}
			return;
		case 1:
		case 2:
		case 3:
			if (end >= 0 && end <= 3)
			{
				SetTextBoxSelection(0);
			}
			else if (end >= 4 && end <= 6)
			{
				SetTextBoxSelection(3);
			}
			else if (end >= 7 && end <= 8)
			{
				SetTextBoxSelection(6);
			}
			return;
		}
		if (len <= 3)
		{
			return;
		}
		switch (start)
		{
		case 0:
			SetTextBoxSelection(0);
			return;
		case 1:
		case 2:
		case 3:
			SetTextBoxSelection(3);
			return;
		}
		if (start >= 4 && start <= 8)
		{
			SetTextBoxSelection(6);
		}
	}

	private void SetTextBoxSelection(int argSelectionStart, int argSelectionLength = 2)
	{
		textbox.SelectionStart = argSelectionStart;
		textbox.SelectionLength = argSelectionLength;
	}

	private void textbox_Loaded(object sender, RoutedEventArgs e)
	{
		textbox.Focus();
		SetTextBoxSelection(0);
	}
}
