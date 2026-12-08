using System;
using System.Runtime.CompilerServices;
using System.Windows;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class ImportProgressViewModel : AutoScreen
{
	private bool _IsFinish;

	private IViewManager ViewManager;

	private IWindowManager WindowManager;

	private int m_DeviceProgress = -1;

	private int m_VariableProgress = -1;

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

	public string DeviceTag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DeviceTag");
			}
		}
	}

	public string TipMsg
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TipMsg");
			}
		}
	}

	public string DeviceInfo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DeviceInfo");
			}
		}
	}

	public int DeviceTotal
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("DeviceTotal");
			}
		}
	}

	public bool IsFinish => _IsFinish;

	public int DeviceProgress
	{
		get
		{
			return m_DeviceProgress;
		}
		set
		{
			if (m_DeviceProgress != value && value != DeviceProgress && value <= DeviceTotal)
			{
				DeviceInfo = $"{DeviceTag}({value}/{DeviceTotal})";
				m_DeviceProgress = value;
				OnPropertyChanged("DeviceProgress");
			}
		}
	}

	public string VariableInfo
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("VariableInfo");
			}
		}
	}

	public int VariableTotal
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("VariableTotal");
			}
		}
	}

	public int VariableProgress
	{
		get
		{
			return m_VariableProgress;
		}
		set
		{
			if (m_VariableProgress != value && value != VariableProgress && value <= VariableTotal)
			{
				VariableInfo = $"变量({value}/{VariableTotal})";
				m_VariableProgress = value;
				OnPropertyChanged("VariableProgress");
			}
		}
	}

	public Visibility ProgressPanelVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ProgressPanelVisibility");
			}
		}
	}

	public Visibility FinishedPanelVisibility
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("FinishedPanelVisibility");
			}
		}
	}

	public ImportProgressViewModel(IWindowManager argWindowManager, IViewManager argViewManager, string title, string deviceTag = "设备")
	{
		FinishedPanelVisibility = Visibility.Collapsed;
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		Title = title;
		DeviceTag = deviceTag;
	}

	public bool TryUpdate(ProgressName name, int value, int maxium)
	{
		if (_IsFinish)
		{
			return false;
		}
		switch (name)
		{
		case ProgressName.Device:
			DeviceTotal = maxium;
			DeviceProgress = value;
			break;
		case ProgressName.Variable:
			VariableTotal = maxium;
			VariableProgress = value;
			break;
		}
		return true;
	}

	public void Finish(string msg)
	{
		Title = "提示";
		TipMsg = msg;
		ProgressPanelVisibility = Visibility.Collapsed;
		FinishedPanelVisibility = Visibility.Visible;
		_IsFinish = true;
	}

	public void Confirm()
	{
		_IsFinish = true;
		RequestClose();
	}

	public void Cancel()
	{
		_IsFinish = true;
		RequestClose();
	}
}
