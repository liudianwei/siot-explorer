using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ProtocalManagement;

public class ParamControl : Control
{
	public static readonly DependencyProperty TitleProperty;

	public static readonly DependencyProperty UnitProperty;

	public static readonly DependencyProperty TypeProperty;

	public static readonly DependencyProperty ContextProperty;

	public static readonly DependencyProperty SelectValuesProperty;

	public static readonly DependencyProperty SelectValueProperty;

	public static readonly DependencyProperty IsPasswordProperty;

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

	public string Unit
	{
		get
		{
			return (string)GetValue(UnitProperty);
		}
		set
		{
			SetValue(UnitProperty, value);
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

	public string Context
	{
		get
		{
			return (string)GetValue(ContextProperty);
		}
		set
		{
			SetValue(ContextProperty, value);
		}
	}

	public List<string> SelectValues
	{
		get
		{
			return (List<string>)GetValue(SelectValuesProperty);
		}
		set
		{
			SetValue(SelectValuesProperty, value);
		}
	}

	public string SelectValue
	{
		get
		{
			return (string)GetValue(SelectValueProperty);
		}
		set
		{
			SetValue(SelectValueProperty, value);
		}
	}

	public bool IsPassword
	{
		get
		{
			return (bool)GetValue(IsPasswordProperty);
		}
		set
		{
			SetValue(IsPasswordProperty, value);
		}
	}

	static ParamControl()
	{
		TitleProperty = DependencyProperty.Register("Title", typeof(string), typeof(ParamControl), new PropertyMetadata(null));
		UnitProperty = DependencyProperty.Register("Unit", typeof(string), typeof(ParamControl), new PropertyMetadata(null));
		TypeProperty = DependencyProperty.Register("Type", typeof(string), typeof(ParamControl), new PropertyMetadata(null, TypeChanged));
		ContextProperty = DependencyProperty.Register("Context", typeof(string), typeof(ParamControl), new PropertyMetadata(null));
		SelectValuesProperty = DependencyProperty.Register("SelectValues", typeof(List<string>), typeof(ParamControl), new PropertyMetadata(new List<string>(), SelectValuesChanged));
		SelectValueProperty = DependencyProperty.Register("SelectValue", typeof(string), typeof(ParamControl), new PropertyMetadata(null));
		IsPasswordProperty = DependencyProperty.Register("IsPassword", typeof(bool), typeof(ParamControl), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(ParamControl), new FrameworkPropertyMetadata(typeof(ParamControl)));
	}

	private static void TypeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		((ParamControl)d)?.ChangedStyle();
	}

	private static void SelectValuesChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ParamControl paramControl = (ParamControl)d;
		if (paramControl != null && paramControl.SelectValue == null)
		{
			paramControl.SelectValue = paramControl.SelectValues?.FirstOrDefault();
		}
	}

	private void ChangedStyle()
	{
		switch (Type)
		{
		default:
			Style = FindResource("StyleParamControlValue") as Style;
			break;
		case "bool":
			SelectValues = new List<string> { "True", "False" };
			Style = FindResource("StyleParamControlSelect") as Style;
			break;
		case "select":
			Style = FindResource("StyleParamControlSelect") as Style;
			break;
		}
	}
}
