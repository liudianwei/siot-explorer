using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Chart.Model.Identity.Filter;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class AddAssociateControlViewModel : AutoScreen
{
	private string newName;

	private string title;

	private int ElementCount;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private ControlTypes ControlType { get; }

	public string ShowType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ShowType");
			}
		}
	}

	public string NewName
	{
		get
		{
			return newName;
		}
		set
		{
			if (!string.Equals(newName, value, StringComparison.Ordinal))
			{
				SetAndNotify(ref newName, value, "NewName");
				OnPropertyChanged("NewName");
			}
		}
	}

	public string Title
	{
		get
		{
			return title;
		}
		set
		{
			if (!string.Equals(title, value, StringComparison.Ordinal))
			{
				SetAndNotify(ref title, value, "Title");
				OnPropertyChanged("Title");
			}
		}
	}

	public AddAssociateControlViewModel(IWindowManager WindowManager, IViewManager ViewManager, ControlTypes controlType)
	{
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		Title = "新建筛选控件";
		ControlType = controlType;
		ElementCount = DevelopmentViewModel.CurrentDesignerViewModel.ElementCount;
		UpdateType();
	}

	private void UpdateType()
	{
		ShowType = ControlType.ToString();
		NewName = ShowType + (ElementCount + 1);
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(NewName))
		{
			SYCMessageBox.Show("抱歉,名称不可为空！");
			return;
		}
		if (!IsBeginWithLetter(NewName))
		{
			SYCMessageBox.Show("操作无效，只能输入中英文、数字或下划线，并且只能以中文、字母或下划线开头");
			return;
		}
		DesignerViewModel currentDesignerViewModel = DevelopmentViewModel.CurrentDesignerViewModel;
		if (currentDesignerViewModel != null && currentDesignerViewModel.ElementList.SingleOrDefault((ElementItem l) => l.EleName == NewName) != null)
		{
			SYCMessageBox.Show($"操作无效，当前界面已经存在<{NewName}>的控件！");
		}
		else
		{
			RequestClose(true);
		}
	}

	private bool IsBeginWithLetter(string argStr)
	{
		return Regex.IsMatch(argStr[0].ToString(), "[\\u4e00-\\u9fa5]|_|[a-zA-Z]");
	}
}
