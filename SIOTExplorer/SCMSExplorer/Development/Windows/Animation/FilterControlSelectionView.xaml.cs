using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SCMSExplorer.Development.Windows.Animation;

public partial class FilterControlSelectionView : UserControl, IComponentConnector
{
	public FilterControlSelectionViewModel ViewModel { get; }

	public FilterControlSelectionView()
	{
		DataContext = (ViewModel = new FilterControlSelectionViewModel());
		InitializeComponent();
		Unloaded += FilterControlSelectionView_Unloaded;
	}

	private void FilterControlSelectionView_Unloaded(object sender, RoutedEventArgs e)
	{
		ViewModel.Close();
	}
}
