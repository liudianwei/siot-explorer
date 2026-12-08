using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SYCCustomControl;

public class DynamicText : Button
{
	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty TextDecorationsProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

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

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	static DynamicText()
	{
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(DynamicText), new PropertyMetadata(null));
		TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(DynamicText), new PropertyMetadata(null));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(DynamicText), new PropertyMetadata(new CornerRadius(10.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DynamicText), new FrameworkPropertyMetadata(typeof(DynamicText)));
	}

	public void BulidBindData(DynamicTextBindData argData)
	{
		SetBinding(Control.ForegroundProperty, new Binding("Foreground")
		{
			Source = argData,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
		SetBinding(Control.BackgroundProperty, new Binding("Background")
		{
			Source = argData,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
		SetBinding(Control.BorderBrushProperty, new Binding("BorderBrush")
		{
			Source = argData,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
		SetBinding(TextProperty, new Binding("Text")
		{
			Source = argData,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
	}
}
