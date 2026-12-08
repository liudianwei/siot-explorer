using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;

namespace SYCDateTimePicker;

public class DatePickerCalendar
{
	public static readonly DependencyProperty IsYearProperty = DependencyProperty.RegisterAttached("IsYear", typeof(bool), typeof(DatePickerCalendar), new PropertyMetadata(false, OnIsMonthYearChanged));

	public static readonly DependencyProperty IsMonthYearProperty = DependencyProperty.RegisterAttached("IsMonthYear", typeof(bool), typeof(DatePickerCalendar), new PropertyMetadata(OnIsMonthYearChanged));

	public static bool GetIsYear(DependencyObject obj)
	{
		return (bool)obj.GetValue(IsYearProperty);
	}

	public static void SetIsYear(DependencyObject obj, bool value)
	{
		obj.SetValue(IsYearProperty, value);
	}

	public static bool GetIsMonthYear(DependencyObject dobj)
	{
		return (bool)dobj.GetValue(IsMonthYearProperty);
	}

	public static void SetIsMonthYear(DependencyObject dobj, bool value)
	{
		dobj.SetValue(IsMonthYearProperty, value);
	}

	private static void OnIsMonthYearChanged(DependencyObject dobj, DependencyPropertyChangedEventArgs e)
	{
		DatePicker datePicker = (DatePicker)dobj;
		Application.Current.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action<DatePicker, DependencyPropertyChangedEventArgs>(SetCalendarEventHandlers), datePicker, e);
	}

	private static void SetCalendarEventHandlers(DatePicker datePicker, DependencyPropertyChangedEventArgs e)
	{
		if (e.NewValue != e.OldValue)
		{
			if ((bool)e.NewValue)
			{
				datePicker.CalendarOpened += DatePickerOnCalendarOpened;
				datePicker.CalendarClosed += DatePickerOnCalendarClosed;
			}
			else
			{
				datePicker.CalendarOpened -= DatePickerOnCalendarOpened;
				datePicker.CalendarClosed -= DatePickerOnCalendarClosed;
			}
		}
	}

	private static void DatePickerOnCalendarOpened(object sender, RoutedEventArgs routedEventArgs)
	{
		Calendar calendar = GetDatePickerCalendar(sender);
		if (GetIsYear(sender as DatePicker))
		{
			calendar.DisplayMode = CalendarMode.Decade;
		}
		else
		{
			calendar.DisplayMode = CalendarMode.Year;
		}
		calendar.DisplayModeChanged += CalendarOnDisplayModeChanged;
	}

	private static void DatePickerOnCalendarClosed(object sender, RoutedEventArgs routedEventArgs)
	{
		DatePicker datePicker = (DatePicker)sender;
		Calendar calendar = GetDatePickerCalendar(sender);
		datePicker.SelectedDate = calendar.SelectedDate;
		calendar.DisplayModeChanged -= CalendarOnDisplayModeChanged;
	}

	private static void CalendarOnDisplayModeChanged(object sender, CalendarModeChangedEventArgs e)
	{
		Calendar calendar = (Calendar)sender;
		DatePicker datePicker = GetCalendarsDatePicker(calendar);
		if ((!GetIsYear(datePicker) || calendar.DisplayMode == CalendarMode.Year) && (!GetIsMonthYear(datePicker) || calendar.DisplayMode == CalendarMode.Month))
		{
			calendar.SelectedDate = GetSelectedCalendarDate(calendar.DisplayDate);
			datePicker.IsDropDownOpen = false;
		}
	}

	private static Calendar GetDatePickerCalendar(object sender)
	{
		DatePicker datePicker = (DatePicker)sender;
		return (Calendar)((Popup)datePicker.Template.FindName("PART_Popup", datePicker)).Child;
	}

	private static DatePicker GetCalendarsDatePicker(FrameworkElement child)
	{
		FrameworkElement parent = (FrameworkElement)child.Parent;
		if (parent.Name == "PART_Root")
		{
			return (DatePicker)parent.TemplatedParent;
		}
		return GetCalendarsDatePicker(parent);
	}

	private static DateTime? GetSelectedCalendarDate(DateTime? selectedDate)
	{
		if (!selectedDate.HasValue)
		{
			return null;
		}
		return new DateTime(selectedDate.Value.Year, selectedDate.Value.Month, 1);
	}
}
