using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SCMSExplorerData;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class EventScriptProgramViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	public EditScriptUCViewModel CurrentEditScriptUCViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentEditScriptUCViewModel");
			}
		}
	}

	public string Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public string ElementName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ElementName");
			}
		}
	}

	public string EventType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("EventType");
			}
		}
	}

	public EventScriptProgramViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, string argEventType, string argEventName)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		ElementName = argElementName;
		EventType = argEventType;
		Title = argEventName + "脚本";
		InitEditScriptUC();
	}

	private void InitEditScriptUC()
	{
		string argScript = null;
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ElementName == ElementName && l.EventType == EventType);
			if (eventScriptItem != null)
			{
				argScript = eventScriptItem.Script;
			}
		}
		CurrentEditScriptUCViewModel = new EditScriptUCViewModel(WindowManager, ViewManager, EventAggregator, argScript);
	}

	public void SaveAndCloseWindow()
	{
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ElementName == ElementName && l.EventType == EventType);
			if (eventScriptItem != null)
			{
				eventScriptItem.Script = CurrentEditScriptUCViewModel.TextEditorText;
			}
			else
			{
				eventScriptItem = new EventScriptItem
				{
					ID = Guid.NewGuid().ToString(),
					ElementName = ElementName,
					EventType = EventType,
					ScriptName = "",
					Script = CurrentEditScriptUCViewModel.TextEditorText
				};
				currentDesignerViewModel.EventScriptList.Add(eventScriptItem);
			}
		}
		RequestClose(true);
	}
}
