using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

internal class NewVariableArrayViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private readonly Guid _siotId;

	public string variablearrayname
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("variablearrayname");
			}
		}
	}

	public Guid plcid
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("plcid");
			}
		}
	}

	public string itemType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("itemType");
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

	public NewVariableArrayViewModel(IWindowManager WindowManager, IViewManager ViewManager, Guid PLCID, string ItemType, Guid siotId, bool isDeviceArray = false)
	{
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		IsDeviceArray = isDeviceArray;
		plcid = PLCID;
		itemType = ItemType;
		_siotId = siotId;
	}

	public void Save()
	{
		if (string.IsNullOrEmpty(variablearrayname))
		{
			SYCMessageBox.Show("抱歉,名称不可为空！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
			return;
		}
		if (itemType == "InnerVariable")
		{
			if (!Regex.IsMatch(variablearrayname, "^(?!_)(?!.*?_$)[a-zA-Z0-9_\\u4e00-\\u9fa5]{1,50}$"))
			{
				SYCMessageBox.Show("抱歉,变量组名称格式不正确,只能为1-50个汉字、数字、字母、下划线，并且不能以下划线开头和结尾！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			if (variablearrayname == "系统变量")
			{
				SYCMessageBox.Show("【系统变量】是SCMS的保留字，不能以该名称作为内部变量组名！", "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
			if (nodeDbContext.scmsInnerVariableArray.SingleOrDefault((scmsInnerVariableArray p) => p.vArrayName == variablearrayname) != null)
			{
				SYCMessageBox.Show("该内部变量组已存在");
				return;
			}
			scmsInnerVariableArray scmsInnerVariableArray2 = new scmsInnerVariableArray();
			scmsInnerVariableArray2.vArrayId = Guid.NewGuid();
			scmsInnerVariableArray2.vArrayName = variablearrayname;
			nodeDbContext.scmsInnerVariableArray.Add(scmsInnerVariableArray2);
			nodeDbContext.SaveChanges();
			variablearrayid = scmsInnerVariableArray2.vArrayId;
		}
		else if (itemType == "array")
		{
			if (!StringCheckHelper.ChineseNoLengthSpecialCharacter(variablearrayname, out var Info))
			{
				SYCMessageBox.Show("抱歉,变量组名称格式不正确," + Info, "警告", MessageBoxButton.OK, MessageBoxImage.Exclamation);
				return;
			}
			using NodeDbContext nodeDbContext2 = new NodeDbContext(_siotId);
			if (nodeDbContext2.scmsVariableArray.SingleOrDefault((scmsVariableArray p) => p.vArrayName == variablearrayname) != null)
			{
				SYCMessageBox.Show("该变量组已存在");
				return;
			}
			scmsVariableArray scmsVariableArray2 = new scmsVariableArray();
			scmsVariableArray2.vArrayId = Guid.NewGuid();
			scmsVariableArray2.vArrayName = variablearrayname;
			scmsVariableArray2.pId = plcid;
			scmsVariableArray2.isUseRoundInterval = IsUseRoundInterval;
			nodeDbContext2.scmsVariableArray.Add(scmsVariableArray2);
			nodeDbContext2.SaveChanges();
			variablearrayid = scmsVariableArray2.vArrayId;
		}
		RequestClose(true);
	}
}
