using Chart.Model.Identity.Filter;
using SCMSExplorer.Pages.Puppages;

namespace SCMSExplorer.Development.Windows.Animation.Charts;

public static class CommonVariableChoseViewModelExtensions
{
	public static void ThrowData(this CommonVariableChoseViewModel model, DataSourceTypes type)
	{
		switch (type)
		{
		case DataSourceTypes.History:
			model.EnableFilterPanel(1);
			break;
		case DataSourceTypes.Statistic:
			model.EnableFilterPanel(2);
			break;
		}
	}
}
