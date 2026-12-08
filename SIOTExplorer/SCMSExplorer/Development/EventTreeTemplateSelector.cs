using System.Windows;
using System.Windows.Controls;

namespace SCMSExplorer.Development;

public class EventTreeTemplateSelector : DataTemplateSelector
{
	public DataTemplate RootTemplate { get; set; }

	public DataTemplate ChildTemplate { get; set; }

	public override DataTemplate SelectTemplate(object item, DependencyObject container)
	{
		if (item is ESTreeItem && ((ESTreeItem)item).Level == 1)
		{
			return RootTemplate;
		}
		return ChildTemplate;
	}
}
