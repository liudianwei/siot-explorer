using System.Windows;
using System.Windows.Controls;

namespace SYCUserControl;

public class BusyCircularBar : ContentControl
{
	public static readonly DependencyProperty TipProperty;

	public static readonly DependencyProperty IsBusyProperty;

	public string Tip
	{
		get
		{
			return (string)GetValue(TipProperty);
		}
		set
		{
			SetValue(TipProperty, value);
		}
	}

	public bool IsBusy
	{
		get
		{
			return (bool)GetValue(IsBusyProperty);
		}
		set
		{
			SetValue(IsBusyProperty, value);
		}
	}

	static BusyCircularBar()
	{
		TipProperty = DependencyProperty.Register("Tip", typeof(string), typeof(BusyCircularBar), null);
		IsBusyProperty = DependencyProperty.Register("IsBusy", typeof(bool), typeof(BusyCircularBar), new PropertyMetadata(false));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(BusyCircularBar), new FrameworkPropertyMetadata(typeof(BusyCircularBar)));
	}
}
