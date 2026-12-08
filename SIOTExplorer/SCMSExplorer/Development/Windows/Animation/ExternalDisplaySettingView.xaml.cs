using System.Windows.Controls;
using System.Windows.Markup;
using Chart.Model.Identity.Filter;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public partial class ExternalDisplaySettingView : Border, IComponentConnector
{
	public ExternalDisplaySettingViewModel ViewModel { get; }

	public ExternalDisplaySettingView(IWindowManager windowManager, IViewManager viewManager, IEventAggregator eventAggregator, ExternalData source)
	{
		DataContext = (ViewModel = new ExternalDisplaySettingViewModel(windowManager, viewManager, eventAggregator, source));
		InitializeComponent();
	}
}
