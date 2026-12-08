using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SCMSExplorer.Development.Windows;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class ScriptVariableRefrenceViewModel : AutoScreen, IHandle<SelectVariableUCResultEvent>, IHandle
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private IEventAggregator EventAggregator;

	private string Mark = "ScriptVarialbeRefrence";

	public SelectVariableUCViewModel CurrentSelectVariableUCViewModel
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentSelectVariableUCViewModel");
			}
		}
	}

	public bool RadioButtonIsEnabled
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("RadioButtonIsEnabled");
			}
		}
	}

	public bool IsWrite
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsWrite");
			}
		}
	}

	public string TagName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagName");
			}
		}
	}

	public ScriptVariableRefrenceViewModel(IWindowManager argWindowManager, IViewManager argViewManager, IEventAggregator argEventAggregator, bool CanWrite = true)
	{
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		EventAggregator = argEventAggregator;
		RadioButtonIsEnabled = CanWrite;
		EventAggregator.Subscribe(this);
		Mark = "ScriptVarialbeRefrence" + Guid.NewGuid().ToString();
		CurrentSelectVariableUCViewModel = new SelectVariableUCViewModel(argEventAggregator, Mark, new List<string>());
	}

	~ScriptVariableRefrenceViewModel()
	{
		EventAggregator.Unsubscribe(this);
	}

	public void Handle(SelectVariableUCResultEvent argMessage)
	{
		if (argMessage != null && argMessage.Mark == Mark)
		{
			TagName = argMessage.TagName;
		}
	}

	public void Confirm()
	{
		if (string.IsNullOrEmpty(TagName))
		{
			SYCMessageBox.Show("请选择变量！");
		}
		else
		{
			RequestClose(true);
		}
	}
}
