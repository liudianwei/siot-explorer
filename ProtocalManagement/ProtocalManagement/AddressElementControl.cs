using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ProtocalManagement;

public class AddressElementControl : Control
{
	public static readonly DependencyProperty TitleProperty;

	public static readonly DependencyProperty TypeProperty;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty SelectValuesProperty;

	public static readonly DependencyProperty SelectValueProperty;

	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, value);
		}
	}

	public string Type
	{
		get
		{
			return (string)GetValue(TypeProperty);
		}
		set
		{
			SetValue(TypeProperty, value);
		}
	}

	public string Text
	{
		get
		{
			return (string)GetValue(TextProperty);
		}
		set
		{
			SetValue(TextProperty, value);
		}
	}

	public List<Element_SelectValue> SelectValues
	{
		get
		{
			return (List<Element_SelectValue>)GetValue(SelectValuesProperty);
		}
		set
		{
			SetValue(SelectValuesProperty, value);
		}
	}

	public Element_SelectValue SelectValue
	{
		get
		{
			return (Element_SelectValue)GetValue(SelectValueProperty);
		}
		set
		{
			SetValue(SelectValueProperty, value);
		}
	}

	public static event EventHandler<SelectedValueChangedEventArgs> Combobox_SelectedChanged;

	static AddressElementControl()
	{
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(AddressElementControl), new PropertyMetadata(null));
		TypeProperty = DependencyProperty.Register("Type", typeof(string), typeof(AddressElementControl), new PropertyMetadata(null, TypeChanged));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(AddressElementControl), new PropertyMetadata(null));
		SelectValuesProperty = DependencyProperty.Register("SelectValues", typeof(List<Element_SelectValue>), typeof(AddressElementControl), new PropertyMetadata(null));
		SelectValueProperty = DependencyProperty.Register("SelectValue", typeof(Element_SelectValue), typeof(AddressElementControl), new PropertyMetadata(null, SelectValueChanged));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(AddressElementControl), new FrameworkPropertyMetadata(typeof(AddressElementControl)));
	}

	private static void TypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((AddressElementControl)d)?.ChangedStyle();
	}

	private static void SelectValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		AddressElementControl paramControl = (AddressElementControl)d;
		if (paramControl != null && e.OldValue != null && e.NewValue is Element_SelectValue newValue && paramControl.DataContext is DesignerUIElement dc)
		{
			Combobox_SelectedChanged?.Invoke(paramControl, new SelectedValueChangedEventArgs(dc.key, newValue.Key));
		}
	}

	private void ChangedStyle()
	{
		string type = Type;
		if (type == "value" || !(type == "select"))
		{
			Style = FindResource("AddressElementControlValueStyle") as Style;
		}
		else
		{
			Style = FindResource("AddressElementControlSelectStyle") as Style;
		}
	}
}
