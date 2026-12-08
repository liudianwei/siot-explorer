using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace SYCCustomControl;

public class MultiColorTextBlock : ContentControl
{
	public class DataItem : BasePropertyChanged
	{
		private string m_text;

		private Brush m_foreground;

		public string Text
		{
			get
			{
				return m_text;
			}
			set
			{
				if (m_text != value)
				{
					Set(ref m_text, value, "Text");
				}
			}
		}

		public Brush Foreground
		{
			get
			{
				return m_foreground;
			}
			set
			{
				if (m_foreground != value)
				{
					Set(ref m_foreground, value, "Foreground");
				}
			}
		}
	}

	public static readonly DependencyProperty ItemsSourceProperty;

	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly DependencyProperty OuterShadowProperty;

	public static readonly DependencyProperty InnerShadowProperty;

	public static readonly DependencyProperty InnerShadowThicknessProperty;

	public ObservableCollection<DataItem> ItemsSource
	{
		get
		{
			return (ObservableCollection<DataItem>)GetValue(ItemsSourceProperty);
		}
		set
		{
			SetValue(ItemsSourceProperty, value);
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

	static MultiColorTextBlock()
	{
		ItemsSourceProperty = DependencyProperty.Register("ItemsSource", typeof(ObservableCollection<DataItem>), typeof(MultiColorTextBlock), new PropertyMetadata(null));
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(MultiColorTextBlock), new PropertyMetadata(new CornerRadius(0.0)));
		OuterShadowProperty = DependencyProperty.Register("OuterShadow", typeof(DropShadowEffect), typeof(MultiColorTextBlock), new PropertyMetadata(null));
		InnerShadowProperty = DependencyProperty.Register("InnerShadow", typeof(DropShadowEffect), typeof(MultiColorTextBlock), new PropertyMetadata(null));
		InnerShadowThicknessProperty = DependencyProperty.Register("InnerShadowThickness", typeof(Thickness), typeof(MultiColorTextBlock), new PropertyMetadata(new Thickness(0.0)));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(MultiColorTextBlock), new FrameworkPropertyMetadata(typeof(MultiColorTextBlock)));
	}

	public void RefreshText()
	{
	}
}
