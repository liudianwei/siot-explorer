using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using BaseDataBase;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

internal class ResetNameViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private Predicate<string> Action;

	private string Type = "";

	private readonly Guid _siotId;

	public string newname
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("newname");
			}
		}
	}

	public string oldname
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("oldname");
			}
		}
	}

	public bool IsDeviceArray
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsDeviceArray");
			}
		}
	}

	public Guid variablearrayid
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("variablearrayid");
			}
		}
	}

	public bool CanUseRoundInterval
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CanUseRoundInterval");
			}
		}
	}

	public bool IsUseRoundInterval
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsUseRoundInterval");
			}
		}
	}

	public ResetNameViewModel(IWindowManager WindowManager, IViewManager ViewManager, Predicate<string> argAction, string argType, string oldName, Guid siotId, bool isDeviceArray = false)
	{
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		IsDeviceArray = isDeviceArray;
		Action = argAction;
		Type = argType;
		newname = oldName;
		oldname = oldName;
		_siotId = siotId;
		InitData();
	}

	private void InitData()
	{
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(newname))
		{
			SYCMessageBox.Show("抱歉,名称不可为空！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
		}
		else if (Type == "variablelist")
		{
			if (!StringCheckHelper.ChineseNoLengthSpecialCharacter(newname, out var Info))
			{
				SYCMessageBox.Show("抱歉,名称格式不正确," + Info, "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (newname != oldname)
			{
				using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
				if (nodeDbContext.scmsVariableArray.SingleOrDefault((scmsVariableArray p) => p.vArrayName == newname) != null)
				{
					SYCMessageBox.Show("该变量组已存在");
					return;
				}
			}
			RequestClose(true);
		}
		else if (Type == "arrayAlarm")
		{
			if (!StringCheckHelper.ChineseNoLengthSpecialCharacter(newname, out var Info2))
			{
				SYCMessageBox.Show("抱歉,名称格式不正确," + Info2, "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (newname != oldname)
			{
				using BaseDbContext baseDbContext = new BaseDbContext();
				if (baseDbContext.scmsAlarmArray.Where((scmsAlarmArray q) => q.aArrayName == newname).SingleOrDefault() != null)
				{
					SYCMessageBox.Show("报警组重名");
					return;
				}
			}
			RequestClose(true);
		}
		else if (Type == "View")
		{
			if (!Regex.IsMatch(newname, "^(?!_)(?!.*?_$)[a-zA-Z0-9_\\u4e00-\\u9fa5]{1,50}$"))
			{
				SYCMessageBox.Show("抱歉,名称格式不正确,只能为1-50个汉字、数字、字母、下划线，并且不能以下划线开头和结尾！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			}
			else if (!(oldname != newname) || Action == null || Action(newname))
			{
				RequestClose(true);
			}
		}
		else if (Type == "innerVariableList")
		{
			if (!Regex.IsMatch(newname, "^(?!_)(?!.*?_$)[a-zA-Z0-9_\\u4e00-\\u9fa5]{1,50}$"))
			{
				SYCMessageBox.Show("抱歉,名称格式不正确,只能为1-50个汉字、数字、字母、下划线，并且不能以下划线开头和结尾！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (newname == "系统变量")
			{
				SYCMessageBox.Show("【系统变量】是SCMS的保留字，不能以该名称作为内部变量组名！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (newname != oldname)
			{
				using NodeDbContext nodeDbContext2 = new NodeDbContext(_siotId);
				if (nodeDbContext2.scmsInnerVariableArray.SingleOrDefault((scmsInnerVariableArray p) => p.vArrayName == newname) != null)
				{
					SYCMessageBox.Show("该内部变量组已存在");
					return;
				}
			}
			RequestClose(true);
		}
		else if (Type == "script")
		{
			if (oldname != newname && Action != null && Action(newname))
			{
				SYCMessageBox.Show("该名称已存在！");
			}
			else
			{
				RequestClose(true);
			}
		}
		else if (Type == "DataSource")
		{
			if (!(oldname != newname.Trim()) || Action == null || Action(newname.Trim()))
			{
				RequestClose(true);
			}
		}
		else if (Type == "DataSet" && (!(oldname != newname.Trim()) || Action == null || Action(newname.Trim())))
		{
			RequestClose(true);
		}
	}
}
