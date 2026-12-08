using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class newprojecttViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	public string projectpath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("projectpath");
			}
		}
	}

	public string projectname
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("projectname");
			}
		}
	}

	public string projectfullpath
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("projectfullpath");
			}
		}
	}

	public newprojecttViewModel(IWindowManager WindowManager, IViewManager ViewManager)
	{
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
	}

	public void SelectPath()
	{
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.ShowDialog();
		if (folderBrowserDialog.SelectedPath != string.Empty)
		{
			projectpath = folderBrowserDialog.SelectedPath;
		}
	}

	public void GreateProject()
	{
		if (projectname != null && projectpath != null)
		{
			if (Regex.IsMatch(projectname, "^(?!_)(?!.*?_$)[a-zA-Z0-9_\\u4e00-\\u9fa5]{1,50}$"))
			{
				if (projectpath.EndsWith("\\"))
				{
					projectfullpath = projectpath + projectname;
				}
				else
				{
					projectfullpath = projectpath + "\\" + projectname;
				}
				if (!Directory.Exists(projectfullpath))
				{
					RequestClose(true);
				}
				else
				{
					SYCMessageBox.Show("当前路径下已存在此工程名");
				}
			}
			else
			{
				SYCMessageBox.Show("工程名称只能输入1-50个汉字、数字、字母、下划线，并且不能以下划线作开头与结尾！");
			}
		}
		else
		{
			SYCMessageBox.Show("请输入工程名并选择存储路径");
		}
	}
}
