using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Chart.Model.Identity.Filter;

namespace SCMSExplorer.Development.Windows.Animation;

public partial class HistoryDisplaySettingView : UserControl, IComponentConnector
{
	public HistoryDisplaySettingViewModel ViewModel { get; }

	public HistoryDisplaySettingView(HistoryData data)
	{
		DataContext = (ViewModel = new HistoryDisplaySettingViewModel(data));
		InitializeComponent();
		Unloaded += HistoryDisplaySettingView_Unloaded;
	}

	private void HistoryDisplaySettingView_Unloaded(object sender, RoutedEventArgs e)
	{
		ViewModel.Close();
	}
}
