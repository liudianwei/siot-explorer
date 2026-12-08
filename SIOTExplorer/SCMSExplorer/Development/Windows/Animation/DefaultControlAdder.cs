using System;
using Chart.Model.Identity.Filter;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class DefaultControlAdder : IControlAdder
{
	private readonly IWindowManager windowManager;

	private readonly IViewManager viewManager;

	private readonly IEventAggregator eventAggregator;

	private readonly Func<ControlTypes, int> countFactory;

	public DefaultControlAdder(IWindowManager windowManager, IViewManager viewManager, IEventAggregator eventAggregator, Func<ControlTypes, int> countFactory)
	{
		this.windowManager = windowManager;
		this.viewManager = viewManager;
		this.eventAggregator = eventAggregator;
		this.countFactory = countFactory;
	}

	public string Raise(ControlTypes controlType)
	{
		AddAssociateControlViewModel addAssociateControlViewModel = new AddAssociateControlViewModel(windowManager, viewManager, controlType);
		if (windowManager.ShowDialog(addAssociateControlViewModel) == true)
		{
			eventAggregator?.Publish(new ChartAddControlEvent
			{
				Type = controlType,
				EleName = addAssociateControlViewModel.NewName
			});
			return addAssociateControlViewModel.NewName;
		}
		return null;
	}

	public static int GetCountFromCurrentDesigner(ControlTypes type)
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		return type switch
		{
			ControlTypes.ComboBox => currentDesignerViewModel.ComboBoxList.Count, 
			ControlTypes.AssociateDateTimePicker => currentDesignerViewModel.AssociateDateTimePickerList.Count, 
			ControlTypes.QueryButton => currentDesignerViewModel.QueryButtonList.Count, 
			_ => 0, 
		};
	}

	public string Raise(string type)
	{
		return null;
	}
}
