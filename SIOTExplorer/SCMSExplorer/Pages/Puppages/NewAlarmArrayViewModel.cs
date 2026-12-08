using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using BaseDataBase;
using SYC.Common;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

internal class NewAlarmArrayViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private TextBox TextBox = new TextBox();

	public string arrayname
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("arrayname");
			}
		}
	}

	public NewAlarmArrayViewModel(IWindowManager WindowManager, IViewManager ViewManager)
	{
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
	}

	public void Save()
	{
		string Info;
		if (string.IsNullOrEmpty(arrayname))
		{
			SYCMessageBox.Show("抱歉,名称不可为空！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (!StringCheckHelper.ChineseNoLengthSpecialCharacter(arrayname, out Info))
		{
			SYCMessageBox.Show("抱歉,名称格式不正确," + Info, "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (new BaseDbContext().scmsAlarmArray.Where((scmsAlarmArray q) => q.aArrayName == arrayname).SingleOrDefault() != null)
		{
			SYCMessageBox.Show("报警组重名");
		}
		else
		{
			RequestClose(true);
		}
	}
}
