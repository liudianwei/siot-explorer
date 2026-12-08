using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;

namespace SCMSExplorer.Pages.Puppages;

public partial class WebPublicServerView : Window, IComponentConnector, IStyleConnector
{
	public WebPublicServerView()
	{
		InitializeComponent();
	}

	private void border_MouseDown(object sender, MouseButtonEventArgs e)
	{
		((TextBlock)((Border)sender).Child).Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#1D89ED"));
	}

	private void border_Loaded(object sender, RoutedEventArgs e)
	{
		((TextBlock)((Border)sender).Child).Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F5F5F5"));
	}
}
