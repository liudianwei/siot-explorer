using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Chart.Model.Identity.Filter;

namespace SCMSExplorer.Development.Windows.Animation;

public partial class RealyDisplaySettingView : UserControl, IComponentConnector
{
	public RealyDisplaySettingViewModel ViewModel { get; }

	public RealyDisplaySettingView(RealtimeData data)
	{
		DataContext = (ViewModel = new RealyDisplaySettingViewModel(data));
		InitializeComponent();
		Unloaded += RealyDisplaySettingView_Unloaded;
	}

	private void RealyDisplaySettingView_Unloaded(object sender, RoutedEventArgs e)
	{
		ViewModel.Close();
	}
}
