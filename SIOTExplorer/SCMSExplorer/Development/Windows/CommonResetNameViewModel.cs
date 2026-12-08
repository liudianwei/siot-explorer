using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class CommonResetNameViewModel : AutoScreen
{
	private string OldName;

	private List<string> NameList;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	public string NewName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("NewName");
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

	public CommonResetNameViewModel(IWindowManager WindowManager, IViewManager ViewManager, string argTitle, List<string> argNameList = null, string argName = null)
	{
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		Title = argTitle;
		NewName = (OldName = argName);
		NameList = argNameList;
	}

	public new void TextBox_Loaded(object sender, RoutedEventArgs e)
	{
		new TextBox();
		TextBox obj = sender as TextBox;
		obj.Focus();
		obj.SelectionStart = obj.Text.Length;
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(NewName))
		{
			SYCMessageBox.Show("抱歉,名称不可为空！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (!Regex.IsMatch(NewName, "^(?!_)(?!.*?_$)[a-zA-Z0-9_\\u4e00-\\u9fa5]{1,50}$"))
		{
			SYCMessageBox.Show("抱歉,名称格式不正确,只能为1-50个汉字、数字、字母、下划线，并且不能以下划线开头和结尾！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (OldName == NewName)
		{
			RequestClose(false);
		}
		else if (NameList != null && NameList.Count((string l) => l == NewName) > 0)
		{
			SYCMessageBox.Show("抱歉,名称已存在，请重新命名！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else
		{
			RequestClose(true);
		}
	}
}
