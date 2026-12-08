using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class AssociateDateTimePicker : Control
{
	public static readonly DependencyProperty TextDecorationsProperty;

	public static readonly DependencyProperty SelectedDateTimeProperty;

	public static readonly DependencyProperty SelectedDateProperty;

	public static readonly DependencyProperty SelectedTimeProperty;

	public static readonly DependencyProperty DateTimeFormatProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

	private TextBox tb;

	private Button btnUp;

	private Button btnDown;

	private Calendar calendar;

	private string OldSelectedDateTime;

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

	public string SelectedDateTime
	{
		get
		{
			return (string)GetValue(SelectedDateTimeProperty);
		}
		set
		{
			SetValue(SelectedDateTimeProperty, value);
		}
	}

	public DateTime SelectedDate
	{
		get
		{
			return (DateTime)GetValue(SelectedDateProperty);
		}
		set
		{
			SetValue(SelectedDateProperty, value);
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

	public string DateTimeFormat
	{
		get
		{
			return (string)GetValue(DateTimeFormatProperty);
		}
		set
		{
			SetValue(DateTimeFormatProperty, value);
		}
	}

	public DropShadowEffect OuterShadow
	{
		get
		{
			return (DropShadowEffect)GetValue(OuterShadowProperty);
		}
		set
		{
			SetValue(OuterShadowProperty, value);
		}
	}

	public DropShadowEffect InnerShadow
	{
		get
		{
			return (DropShadowEffect)GetValue(InnerShadowProperty);
		}
		set
		{
			value.ShadowDepth = 0.0;
			SetValue(InnerShadowProperty, value);
		}
	}

	public Thickness InnerShadowThickness
	{
		get
		{
			return (Thickness)GetValue(InnerShadowThicknessProperty);
		}
		set
		{
			SetValue(InnerShadowThicknessProperty, value);
		}
	}

	public static void SelectedDateTimePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && dobj != null && dobj is AssociateDateTimePicker uc && DateTime.TryParse(e.NewValue as string, out var dt))
		{
			uc.SelectedDate = dt.Date;
			uc.SelectedTime = dt.ToString("HH:mm:ss");
		}
	}

	public static void SelectedDatePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && dobj != null && dobj is AssociateDateTimePicker uc)
		{
			DateTime dtDate = (DateTime)e.NewValue;
			if (DateTime.TryParse(uc.SelectedDateTime, out var dtDateTime))
			{
				uc.SelectedDateTime = dtDate.AddHours(dtDateTime.Hour).AddMinutes(dtDateTime.Minute).AddSeconds(dtDateTime.Second)
					.ToString(uc.DateTimeFormat);
			}
		}
	}

	public static void SelectedTimePropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue && dobj != null && dobj is AssociateDateTimePicker { SelectedDate: { Date: var date } } uc && DateTime.TryParse(date.ToString("yyyy-MM-dd") + " " + e.NewValue, out var dtDateTime))
		{
			uc.SelectedDateTime = dtDateTime.ToString(uc.DateTimeFormat);
		}
	}

	private static void DateTimeFormatPropertyChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		if (dobj != null && dobj is AssociateDateTimePicker uc && DateTime.TryParse(uc.SelectedDateTime, out var dt))
		{
			uc.SelectedDateTime = dt.ToString(e.NewValue.ToString());
		}
	}

	static AssociateDateTimePicker()
	{
		TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(AssociateDateTimePicker), new PropertyMetadata(null));
		SelectedDateTimeProperty = DependencyProperty.Register("SelectedDateTime", typeof(string), typeof(AssociateDateTimePicker), new PropertyMetadata(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), SelectedDateTimePropertyChanged));
		SelectedDateProperty = DependencyProperty.Register("SelectedDate", typeof(DateTime), typeof(AssociateDateTimePicker), new PropertyMetadata(DateTime.Now, SelectedDatePropertyChanged));
		SelectedTimeProperty = DependencyProperty.Register("SelectedTime", typeof(string), typeof(AssociateDateTimePicker), new PropertyMetadata(DateTime.Now.ToString("HH:mm:ss"), SelectedTimePropertyChanged));
		DateTimeFormatProperty = DependencyProperty.Register("DateTimeFormat", typeof(string), typeof(AssociateDateTimePicker), new PropertyMetadata("yyyy-MM-dd HH:mm:ss", DateTimeFormatPropertyChanged));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(AssociateDateTimePicker), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(AssociateDateTimePicker), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(AssociateDateTimePicker), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(AssociateDateTimePicker), new FrameworkPropertyMetadata(typeof(AssociateDateTimePicker)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		GotFocus += AssociateDateTimePicker_GotFocus;
		LostFocus += AssociateDateTimePicker_LostFocus;
		calendar = Template.FindName("Calendar", this) as Calendar;
		if (calendar != null)
		{
			calendar.PreviewMouseUp += Calendar_PreviewMouseUp;
		}
		tb = Template.FindName("TextBox_Time", this) as TextBox;
		if (tb != null)
		{
			tb.Loaded += Tb_Loaded;
			tb.PreviewMouseLeftButtonUp += Tb_PreviewMouseLeftButtonUp;
		}
		btnUp = Template.FindName("Button_Up", this) as Button;
		if (btnUp != null)
		{
			btnUp.Click += BtnUp_Click;
		}
		btnDown = Template.FindName("Button_Down", this) as Button;
		if (btnDown != null)
		{
			btnDown.Click += BtnDown_Click;
		}
	}

	private void AssociateDateTimePicker_LostFocus(object sender, RoutedEventArgs e)
	{
		DateTime dt = DateTime.Now;
		if (!DateTime.TryParse(SelectedDateTime, out dt))
		{
			SelectedDateTime = OldSelectedDateTime;
		}
	}

	private void AssociateDateTimePicker_GotFocus(object sender, RoutedEventArgs e)
	{
		OldSelectedDateTime = SelectedDateTime;
	}

	private void Calendar_PreviewMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (Mouse.Captured is CalendarItem)
		{
			Mouse.Capture(null);
		}
	}

	private void BtnDown_Click(object sender, RoutedEventArgs e)
	{
		AddTime(-1);
	}

	private void BtnUp_Click(object sender, RoutedEventArgs e)
	{
		AddTime(1);
	}

	public void AddTime(int argTime)
	{
		int start = tb.SelectionStart;
		DateTime dt2;
		if (DateTime.TryParse(SelectedTime, out var dt))
		{
			dt = DateTime.Parse(SelectedDate.ToString("yyyy-MM-dd") + " " + SelectedTime);
			dt = start switch
			{
				0 => dt.AddHours(argTime), 
				3 => dt.AddMinutes(argTime), 
				6 => dt.AddSeconds(argTime), 
				_ => dt.AddHours(argTime), 
			};
			SelectedDate = dt.Date;
			SelectedTime = dt.ToString("HH:mm:ss");
			SelectedDateTime = dt.ToString(DateTimeFormat);
		}
		else if (DateTime.TryParse(SelectedDateTime, out dt2))
		{
			SelectedTime = dt2.ToString("HH:mm:ss");
		}
		else
		{
			_ = DateTime.Now;
			SelectedDate = dt.Date;
			SelectedTime = dt.ToString("HH:mm:ss");
			SelectedDateTime = dt.ToString(DateTimeFormat);
		}
		SetTextBoxSelection(start);
	}

	private void Tb_Loaded(object sender, RoutedEventArgs e)
	{
		tb.Focus();
		SetTextBoxSelection(0);
	}

	private void Tb_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		int start = tb.SelectionStart;
		int len = tb.SelectionLength;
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
		tb.SelectionStart = argSelectionStart;
		tb.SelectionLength = argSelectionLength;
	}
}
