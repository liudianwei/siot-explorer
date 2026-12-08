using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class EventScriptMultiProgramViewModel : AutoScreen
{
	private Grid PeriodGrid;

	private EventScriptItem LastScript;

	private EventScriptItem m_currentScript;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	public bool IsEnabledEditScript
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsEnabledEditScript");
			}
		}
	}

	public Visibility TipButtonVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("TipButtonVisibility");
			}
		}
	}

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

	public int Period
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Period");
			}
		}
	}

	public ObservableCollection<EventScriptItem> ScriptList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("ScriptList");
			}
		}
	}

	public EventScriptItem CurrentScript
	{
		get
		{
			return m_currentScript;
		}
		set
		{
			if (m_currentScript != value)
			{
				LastScript = m_currentScript;
				m_currentScript = value;
				OnPropertyChanged("CurrentScript");
			}
		}
	}

	public EventScriptMultiProgramViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, string argElementName, string argEventType, string argEventName)
	{
		Period = 1;
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		ElementName = argElementName;
		EventType = argEventType;
		RefreshPeriodGridVisibility();
		Title = argEventName + "脚本";
		RefreshScriptList();
		InitEditScriptUC();
	}

	public void PeriodGrid_Loaded(object sender, RoutedEventArgs e)
	{
		PeriodGrid = sender as Grid;
		RefreshPeriodGridVisibility();
	}

	private void RefreshPeriodGridVisibility()
	{
		if (PeriodGrid != null)
		{
			if (EventType == "ShowView")
			{
				PeriodGrid.Visibility = Visibility.Visible;
			}
			else
			{
				PeriodGrid.Visibility = Visibility.Collapsed;
			}
		}
	}

	private void InitEditScriptUC()
	{
		string argScript = null;
		if (ScriptList != null)
		{
			CurrentScript = ScriptList.FirstOrDefault();
			if (CurrentScript != null)
			{
				argScript = CurrentScript.Script;
			}
		}
		CurrentEditScriptUCViewModel = new EditScriptUCViewModel(WindowManager, ViewManager, EventAggregator, argScript);
	}

	public void RefreshScriptList()
	{
		List<EventScriptItem> list = new List<EventScriptItem>();
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			list = currentDesignerViewModel.EventScriptList.Where((EventScriptItem l) => l.ElementName == ElementName && l.EventType == EventType).ToList();
		}
		ScriptList = new ObservableCollection<EventScriptItem>(list);
	}

	public void RefreshScript(string argText = null)
	{
		if (CurrentEditScriptUCViewModel != null)
		{
			CurrentEditScriptUCViewModel.SetEditorText(argText);
		}
	}

	public void ScriptListSelectionChanged()
	{
		string text = null;
		if (LastScript != null && CurrentScript != null && LastScript != CurrentScript && CurrentEditScriptUCViewModel != null)
		{
			text = CurrentEditScriptUCViewModel.TextEditorText;
			if (LastScript.Script != text && SYCMessageBox.Show($"是否保存脚本<{LastScript.ScriptName}>的修改，直接跳转到脚本<{CurrentScript.ScriptName}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) == MessageBoxResult.Yes)
			{
				DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
				if (currentDesignerViewModel != null)
				{
					EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ElementName == ElementName && l.EventType == EventType && l.ScriptName == LastScript.ScriptName);
					if (eventScriptItem != null)
					{
						eventScriptItem.Script = CurrentEditScriptUCViewModel.TextEditorText;
					}
					RefreshScriptList();
				}
			}
		}
		if (CurrentScript != null)
		{
			Period = CurrentScript.Period;
			text = CurrentScript.Script;
			IsEnabledEditScript = true;
			TipButtonVisibility = Visibility.Collapsed;
		}
		else
		{
			Period = 1;
			IsEnabledEditScript = false;
			TipButtonVisibility = Visibility.Visible;
		}
		RefreshScript(text);
	}

	public void Add()
	{
		List<string> argNameList = new List<string>();
		if (ScriptList != null)
		{
			argNameList = ScriptList.Select((EventScriptItem l) => l.ScriptName).ToList();
		}
		CommonResetNameViewModel vm = new CommonResetNameViewModel(WindowManager, ViewManager, "新建脚本", argNameList);
		if (!(WindowManager.ShowDialog(vm) ?? true))
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			int num = 0;
			List<EventScriptItem> list = currentDesignerViewModel.EventScriptList.ToList();
			if (list != null && list.Count > 0)
			{
				num = list.Max((EventScriptItem l) => l.NO);
			}
			num++;
			EventScriptItem item = new EventScriptItem
			{
				ID = Guid.NewGuid().ToString(),
				ElementName = ElementName,
				EventType = EventType,
				NO = num,
				ScriptName = vm.NewName,
				Script = "'程序入口\r\nfunction program()\r\n\r\n\r\nend function"
			};
			currentDesignerViewModel.EventScriptList.Add(item);
		}
		RefreshScriptList();
		if (ScriptList != null)
		{
			CurrentScript = ScriptList.SingleOrDefault((EventScriptItem l) => l.ScriptName == vm.NewName);
			string argText = null;
			if (CurrentScript != null)
			{
				Period = 1;
				argText = CurrentScript.Script;
			}
			RefreshScript(argText);
		}
	}

	public void ResetName()
	{
		if (CurrentScript == null)
		{
			return;
		}
		string name = CurrentScript.ScriptName;
		List<string> argNameList = new List<string>();
		if (ScriptList != null)
		{
			argNameList = ScriptList.Select((EventScriptItem l) => l.ScriptName).ToList();
		}
		CommonResetNameViewModel vm = new CommonResetNameViewModel(WindowManager, ViewManager, "重命名脚本", argNameList, name);
		if (!(WindowManager.ShowDialog(vm) ?? true))
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ScriptName == name);
			if (eventScriptItem != null)
			{
				eventScriptItem.ScriptName = vm.NewName;
			}
		}
		RefreshScriptList();
		if (ScriptList != null)
		{
			CurrentScript = null;
			CurrentScript = ScriptList.SingleOrDefault((EventScriptItem l) => l.ScriptName == vm.NewName);
			string argText = null;
			if (CurrentScript != null)
			{
				argText = CurrentScript.Script;
			}
			RefreshScript(argText);
		}
	}

	public void Delete()
	{
		if (CurrentScript == null || SYCMessageBox.Show($"是否删除脚本<{CurrentScript.ScriptName}>？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Asterisk) != MessageBoxResult.Yes)
		{
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ScriptName == CurrentScript.ScriptName);
			if (eventScriptItem != null)
			{
				currentDesignerViewModel.EventScriptList.Remove(eventScriptItem);
			}
		}
		RefreshScriptList();
		if (ScriptList != null)
		{
			CurrentScript = ScriptList.FirstOrDefault();
			string argText = null;
			if (CurrentScript != null)
			{
				Period = CurrentScript.Period;
				argText = CurrentScript.Script;
			}
			RefreshScript(argText);
		}
	}

	public void ShowTip()
	{
		if (CurrentScript == null)
		{
			SYCMessageBox.Show("操作无效，未新建或选择要编辑的脚本！");
		}
	}

	public void Save()
	{
		if (CurrentScript == null)
		{
			return;
		}
		string name = CurrentScript.ScriptName;
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null)
		{
			EventScriptItem eventScriptItem = currentDesignerViewModel.EventScriptList.SingleOrDefault((EventScriptItem l) => l.ElementName == ElementName && l.EventType == EventType && l.ScriptName == name);
			if (eventScriptItem != null)
			{
				eventScriptItem.Period = Period;
				eventScriptItem.Script = CurrentEditScriptUCViewModel.TextEditorText;
			}
			RefreshScriptList();
			SYCMessageBox.Show($"保存脚本<{name}>修改成功！");
		}
	}
}
