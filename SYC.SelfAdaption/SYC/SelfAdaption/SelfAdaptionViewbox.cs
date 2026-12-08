using System.Windows;
using System.Windows.Controls;

namespace SYC.SelfAdaption;

public class SelfAdaptionViewbox : ContentControl
{
	static SelfAdaptionViewbox()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SelfAdaptionViewbox), new FrameworkPropertyMetadata(typeof(SelfAdaptionViewbox)));
	}
}
