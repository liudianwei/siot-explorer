using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace SYCCustomControl;

public class WindowTitleBar : HeaderedItemsControl
{
	public ObservableCollection<object> Options { get; } = new ObservableCollection<object>();

	static WindowTitleBar()
	{
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(WindowTitleBar), new FrameworkPropertyMetadata(typeof(WindowTitleBar)));
	}
}
