using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Prism.Commands;
using ProtocalManagement;
using SCMSExplorer.Common;
using SIOTExplorer.NodeDb;
using SYC.Common;
using SYC.CustomMessageBox;

namespace SCMSExplorer.Pages.Puppages;

public class NewDeviceParamModbusSerialViewModel : NewDeviceParamViewModel
{
	private bool _isNew;

	private DataGrid _dataGrid;

	private string ProtocalType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ProtocalType);
			}
		}
	}

	public Site SelectedSite
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.SelectedSite);
			}
		}
	}

	public List<Site> DeletedSites
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.DeletedSites);
			}
		}
	}

	public scmsInnerVariableArray AddedIVArray
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.AddedIVArray);
			}
		}
	}

	public Tuple<string, scmsInnerVariableArray> ModifiedIVArray
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ModifiedIVArray);
			}
		}
	}

	public bool UpdatedInnerVar
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.UpdatedInnerVar);
			}
		}
	}

	public DelegateCommand Delete
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.Delete);
			}
		}
	}

	public ModbusSerialContext ModbusSerialContext
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ModbusSerialContext);
			}
		}
	}

	public string rule
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.rule);
			}
		}
	}

	public string ruleErrorMessage
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.ruleErrorMessage);
			}
		}
	}

	protected virtual int maxSite
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.maxSite);
			}
		}
	}

	private Func<Tuple<string, string>> FuncGetDeviceName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged(_003C_003EPropertyChangedEventArgs.FuncGetDeviceName);
			}
		}
	}

	public NewDeviceParamModbusSerialViewModel(string argProtocalName, Guid siotId, Guid? PLCID = null, Func<Tuple<string, string>> getDeviceName = null)
		: base(argProtocalName, siotId, PLCID)
	{
		DeletedSites = new List<Site>();
		maxSite = 32;
		if (!PLCID.HasValue)
		{
			_isNew = true;
		}
		FuncGetDeviceName = getDeviceName;
		ProtocalType = argProtocalName;
		InitSiteParam();
	}

	protected override void Init()
	{
		base.Init();
		ModbusSerialContext = new ModbusSerialContext(_siotId, PLCID);
		Delete = new DelegateCommand(() =>
		{
			if (SYCMessageBox.Show($"是否确认删除选中的{_dataGrid?.SelectedItems?.Count}个站点？", "提示", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
			{
				Site[] array = _dataGrid.SelectedItems.OfType<Site>().ToArray();
				foreach (Site site in array)
				{
					ModbusSerialContext.Sites.Remove(site);
					if (!site.IsNew)
					{
						DeletedSites.Add(site);
					}
				}
			}
		}, () =>
		{
			DataGrid dataGrid = _dataGrid;
			return dataGrid != null && dataGrid.SelectedItems?.Count > 0 && _dataGrid?.Items?.Count > _dataGrid?.SelectedItems?.Count;
		});
		CommandManager.RequerySuggested += (object sender, EventArgs e) =>
		{
			Delete.RaiseCanExecuteChanged();
		};
	}

	protected override void IntSource()
	{
		base.IntSource();
	}

	public override string CheckConfig()
	{
		string text = base.CheckConfig();
		if (string.IsNullOrEmpty(text))
		{
			PLCParas pLCParas = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "Port");
			if (pLCParas != null)
			{
				ModbusSerialContext.Port = pLCParas.ParamValue;
			}
			text = CheckedSites();
		}
		return text;
	}

	private void InitSiteParam()
	{
		ProtocalModel protocalModelByKey = ProtocalManagementHelper.Instance.GetProtocalModelByKey(ProtocalType);
		if (protocalModelByKey?.siteParam != null)
		{
			rule = protocalModelByKey.siteParam.rule;
			ruleErrorMessage = protocalModelByKey.siteParam.ruleErrorMessage;
			maxSite = protocalModelByKey.siteParam.maxCount;
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		_dataGrid = sender as DataGrid;
	}

	public void Add()
	{
		if (ModbusSerialContext.Sites.Count >= maxSite)
		{
			SYCMessageBox.Show("最多只能添加32个站点！");
			return;
		}
		Site site = new Site
		{
			IsNew = true
		};
		int num = 0;
		foreach (Site site2 in ModbusSerialContext.Sites)
		{
			int.TryParse(site2.Number, out var result);
			if (result > num)
			{
				num = result;
			}
		}
		site.Number = (num + 1).ToString();
		ModbusSerialContext.Sites.Add(site);
		SelectedSite = site;
		_dataGrid.ScrollIntoView(site);
		_dataGrid.TryFocus(site);
	}

	public override void SaveToDB()
	{
		using NodeDbContext nodeDbContext = new NodeDbContext(_siotId);
		NewDefaultGroup(nodeDbContext);
		NewDefaultComInnerVar(nodeDbContext);
		nodeDbContext.SaveChanges();
	}

	protected void NewDefaultGroup(NodeDbContext dbContext)
	{
		short num = (short)PLCParas.Count;
		foreach (Site site in ModbusSerialContext.Sites)
		{
			PLCParas_MS pLCParas_MS = new PLCParas_MS
			{
				IsNew = site.IsNew,
				Id = Guid.NewGuid()
			};
			num = (pLCParas_MS.No = (short)(num + 1));
			pLCParas_MS.Param = "Addr_" + site.Number;
			pLCParas_MS.ParamChinese = "站点名称";
			pLCParas_MS.ParamValue = site.Name;
			pLCParas_MS.Bak_ParamValue = site.Name_Bak;
			PLCParas_MS item = pLCParas_MS;
			PLCParas.Add(item);
			if (!site.IsNew)
			{
				scmsVariableArray scmsVariableArray2 = dbContext.scmsVariableArray.FirstOrDefault((scmsVariableArray e) => e.pId == PLCID && e.pSite == site.Name_Bak);
				if (scmsVariableArray2 != null)
				{
					scmsVariableArray2.pSite = site.Name;
				}
			}
		}
		foreach (Site site2 in DeletedSites)
		{
			PLCParas.Add(new PLCParas_MS
			{
				IsDeleted = true,
				Param = "Addr_" + site2.Number,
				ParamValue = site2.Name_Bak,
				Bak_ParamValue = site2.Name_Bak
			});
			IQueryable<scmsVariableArray> queryable = dbContext.scmsVariableArray.Where((scmsVariableArray e) => e.pId == PLCID && e.pSite == site2.Name_Bak);
			if (queryable != null)
			{
				IQueryable<Guid> existVAIds = queryable.Select((scmsVariableArray p) => p.vArrayId);
				dbContext.scmsVariableArray.RemoveRange(queryable);
				dbContext.scmsVariable.RemoveRange(dbContext.scmsVariable.Where((scmsVariable e) => existVAIds.Contains(e.vArrayId)));
				DeviceModbusSerialHelper.DeleteInnerVar(dbContext, ProtocalType, ModbusSerialContext.Port_Bak, site2.Number_Bak);
			}
			UpdatedInnerVar = true;
		}
	}

	private void NewDefaultComInnerVar(NodeDbContext dbContext)
	{
		Tuple<string, string> tuple = FuncGetDeviceName?.Invoke() ?? new Tuple<string, string>(ModbusSerialContext.Port, ModbusSerialContext.Port_Bak);
		string newDevName = tuple.Item1;
		string oldDevName = tuple.Item2;
		scmsInnerVariableArray scmsInnerVariableArray2 = dbContext.scmsInnerVariableArray.FirstOrDefault((scmsInnerVariableArray e) => e.vArrayName == newDevName);
		if (_isNew)
		{
			scmsInnerVariableArray2 = new scmsInnerVariableArray
			{
				vArrayId = Guid.NewGuid(),
				vArrayName = newDevName,
				BelongDeviceId = PLCID
			};
			dbContext.scmsInnerVariableArray.Add(scmsInnerVariableArray2);
			AddedIVArray = scmsInnerVariableArray2;
		}
		else if (newDevName != oldDevName)
		{
			scmsInnerVariableArray2 = dbContext.scmsInnerVariableArray.FirstOrDefault((scmsInnerVariableArray e) => e.vArrayName == oldDevName);
			if (scmsInnerVariableArray2 != null)
			{
				scmsInnerVariableArray2.vArrayName = newDevName;
				ModifiedIVArray = new Tuple<string, scmsInnerVariableArray>(oldDevName, scmsInnerVariableArray2);
			}
		}
		long addTime = WholeImportHelper.GetTimeStamp();
		foreach (Site site in ModbusSerialContext.Sites)
		{
			if (site.IsNew)
			{
				DeviceModbusSerialHelper.NewInnerVar(dbContext, ProtocalType, scmsInnerVariableArray2.vArrayId, ModbusSerialContext.Port, site.Number, ref addTime);
				UpdatedInnerVar = true;
			}
			else if (ModbusSerialContext.Port_Bak != ModbusSerialContext.Port || site.Number != site.Number_Bak)
			{
				DeviceModbusSerialHelper.UpdateInner(dbContext, ProtocalType, ModbusSerialContext.Port_Bak, site.Number_Bak, ModbusSerialContext.Port, site.Number);
				UpdatedInnerVar = true;
			}
		}
	}

	private string CheckedSites()
	{
		string text = null;
		ModbusSerialContext.Port = PLCParas.FirstOrDefault((PLCParas p) => p.Param == "Port")?.ParamValue;
		using (NodeDbContext nodeDbContext = new NodeDbContext(_siotId))
		{
			if (nodeDbContext.scmsPLCInfo.Any((scmsPLCInfo e) => e.pId != PLCID && e.pParam == "Port" && e.pParamValue == ModbusSerialContext.Port))
			{
				text = "【端口】已占用，请重新选择！";
				return text;
			}
		}
		foreach (Site site in ModbusSerialContext.Sites)
		{
			int start = 0;
			try
			{
				if (string.IsNullOrWhiteSpace(site.Name))
				{
					text = "【站点名称】不能为空，请重新输入！";
					return text;
				}
				if (!StringCheckHelper.ChineseNoLengthSpecialCharacter(site.Name, out var Info))
				{
					text = "抱歉，【站点名称】格式不正确，" + Info;
					return text;
				}
				if (ModbusSerialContext.Sites.Any((Site e) => e != site && e.Name?.Trim() == site.Name))
				{
					text = "【站点名称】不能重复，请重新输入！";
					return text;
				}
				start = 1;
				if (string.IsNullOrWhiteSpace(site.Number))
				{
					text = "【Addr站号】不能为空，请重新输入！";
					return text;
				}
				if (!string.IsNullOrEmpty(rule))
				{
					try
					{
						if (!Regex.IsMatch(site.Number, rule))
						{
							text = "【Addr站号】格式错误，请重新输入！" + ruleErrorMessage;
							return text;
						}
					}
					catch (Exception ex)
					{
						text = "【Addr站号】发生错误-" + ex.Message + "!" + ruleErrorMessage;
						return text;
					}
				}
				if (ModbusSerialContext.Sites.Any((Site e) => e != site && e.Number?.Trim() == site.Number))
				{
					text = "【Addr站号】不能重复，请重新输入！";
					return text;
				}
				foreach (scmsInnerVariable innerVar in site.GetInnerVars(ProtocalType, ModbusSerialContext.Port))
				{
					if (!DeviceModbusSerialHelper.ValidateVar(_siotId, PLCID, innerVar.vName, out var error))
					{
						text = error;
						return text;
					}
				}
			}
			finally
			{
				if (text != null)
				{
					SelectedSite = site;
					_dataGrid.ScrollIntoView(site);
					_dataGrid.TryFocus(site, start);
				}
			}
		}
		return text;
	}
}
