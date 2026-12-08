using System;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace SYCUserControl;

public partial class WrapTextBlock : Grid, IComponentConnector
{
	public static readonly DependencyProperty FontFamilyProperty = DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(WrapTextBlock), new PropertyMetadata(null));

	public static readonly DependencyProperty ForegroundProperty = DependencyProperty.Register("Foreground", typeof(Brush), typeof(WrapTextBlock), new PropertyMetadata(Brushes.Black));

	public static readonly DependencyProperty FontSizeProperty = DependencyProperty.Register("FontSize", typeof(double), typeof(WrapTextBlock), new PropertyMetadata(14.0));

	public static readonly DependencyProperty InnerTextProperty = DependencyProperty.Register("InnerText", typeof(string), typeof(WrapTextBlock), new PropertyMetadata(null));

	public static readonly DependencyProperty OutterContentProperty = DependencyProperty.Register("OutterContent", typeof(object), typeof(WrapTextBlock), new PropertyMetadata(null));

	public static readonly DependencyProperty IsOutOfTextProperty = DependencyProperty.Register("IsOutOfText", typeof(bool), typeof(WrapTextBlock), new PropertyMetadata(false));

	public bool IsOutOfText
	{
		get
		{
			return (bool)GetValue(IsOutOfTextProperty);
		}
		private set
		{
			SetValue(IsOutOfTextProperty, value);
		}
	}

	public object OutterContent
	{
		get
		{
			return GetValue(OutterContentProperty);
		}
		set
		{
			SetValue(OutterContentProperty, value);
		}
	}

	public string InnerText
	{
		get
		{
			return (string)GetValue(InnerTextProperty);
		}
		set
		{
			SetValue(InnerTextProperty, value);
		}
	}

	public double FontSize
	{
		get
		{
			return (double)GetValue(FontSizeProperty);
		}
		set
		{
			SetValue(FontSizeProperty, value);
		}
	}

	public Brush Foreground
	{
		get
		{
			return (Brush)GetValue(ForegroundProperty);
		}
		set
		{
			SetValue(ForegroundProperty, value);
		}
	}

	public FontFamily FontFamily
	{
		get
		{
			return (FontFamily)GetValue(FontFamilyProperty);
		}
		set
		{
			SetValue(FontFamilyProperty, value);
		}
	}

	public WrapTextBlock()
	{
		InitializeComponent();
		Tbx.LayoutUpdated += AutoTrimmedTextBlock_LayoutUpdated;
		Loaded += AutoTrimmedTextBlock_Loaded;
		Tbx.DataContext = (Cc.DataContext = this);
		TextBlock tbx = new TextBlock
		{
			Text = "...",
			Background = Brushes.Transparent
		};
		tbx.DataContext = this;
		tbx.SetBinding(TextBlock.ForegroundProperty, "Foreground");
		OutterContent = tbx;
		Margin = new Thickness(10.0);
	}

	private void AutoTrimmedTextBlock_LayoutUpdated(object sender, EventArgs e)
	{
		UpdateIsOutOfText();
	}

	private void AutoTrimmedTextBlock_Loaded(object sender, RoutedEventArgs e)
	{
		UpdateIsOutOfText();
	}

	public bool UpdateIsOutOfText()
	{
		Typeface typeface = new Typeface(Tbx.FontFamily, Tbx.FontStyle, Tbx.FontWeight, Tbx.FontStretch);
		FormattedText formattedText = new FormattedText(Tbx.Text, Thread.CurrentThread.CurrentCulture, FlowDirection, typeface, Tbx.FontSize, Tbx.Foreground);
		IsOutOfText = (int)formattedText.Width > (int)ActualWidth;
		return IsOutOfText;
	}
}
