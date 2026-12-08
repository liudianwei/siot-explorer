using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class DataTextBlock : Button
{
	public static readonly DependencyProperty TipIconVisiblilityProperty;

	public static readonly DependencyProperty TextProperty;

	public static readonly DependencyProperty TextDecorationsProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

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

	static DataTextBlock()
	{
		TipIconVisiblilityProperty = DependencyProperty.Register("TipIconVisiblility", typeof(Visibility), typeof(DataTextBlock), new PropertyMetadata(Visibility.Collapsed));
		TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(DataTextBlock), new PropertyMetadata(null));
		TextDecorationsProperty = DependencyProperty.Register("TextDecorations", typeof(TextDecorationCollection), typeof(DataTextBlock), new PropertyMetadata(null));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(DataTextBlock), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(DataTextBlock), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(DataTextBlock), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(DataTextBlock), new FrameworkPropertyMetadata(typeof(DataTextBlock)));
	}

	public void BulidBindData(DataTextBlockBindData argData)
	{
		DataContext = argData;
		SetBinding(TextProperty, new Binding("Text")
		{
			Source = argData,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
		SetBinding(Control.ForegroundProperty, new Binding("Foreground")
		{
			Source = argData,
			Mode = BindingMode.TwoWay,
			UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
		});
	}
}
