using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using SCMSExplorerData;
using SIOTGatewayAPI;
using SIOTGatewayAPI.Model;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.DataService;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.DebugManagement;

public class VariablesDebugViewModel : Screen, IComponent
{
	private readonly string AllTagTypeConst = "不限";

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private string seletedDataType;

	private List<DebugVariables> _allDebugVariables = new List<DebugVariables>();

	private Thread _tdRefreshValue;

	private bool _tdRefreshValueFlag = true;

	private string _seletedDataTypeKey;

	private string _keyWordKey;

	private bool isReload;

	public bool IsBusy
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsBusy");
			}
		}
	}

	public List<DebugVariables> DataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataItems");
			}
		}
	}

	public List<string> DataTypes
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataTypes");
			}
		}
	}

	public string SeletedDataType
	{
		get
		{
			return seletedDataType;
		}
		set
		{
			if (!string.Equals(seletedDataType, value, StringComparison.Ordinal))
			{
				seletedDataType = value;
				OnPropertyChanged("SeletedDataType");
			}
		}
	}

	public string KeyWord
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord");
			}
		}
	}

	public int CurrentPageIndex
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("CurrentPageIndex");
			}
		}
	}

	public VariablesDebugViewModel(IWindowManager windowManager, IViewManager viewManager)
	{
		DataItems = new List<DebugVariables>();
		DataTypes = new List<string>();
		KeyWord = "";
		WindowManager = windowManager;
		ViewManager = viewManager;
		GetDataTypes();
		StartRefreshProcess();
	}

	private void StartRefreshProcess()
	{
		if (_tdRefreshValue == null)
		{
			_tdRefreshValueFlag = true;
			_tdRefreshValue = new Thread(AsyncRefreshValue);
			_tdRefreshValue.IsBackground = true;
			_tdRefreshValue.Start();
		}
	}

	private void AsyncRefreshValue()
	{
		while (_tdRefreshValueFlag)
		{
			try
			{
				if (DebugViewModel.SelectedPageStatic == CurrentPageIndex && !IsBusy)
				{
					RefreshValues();
				}
			}
			catch (Exception ex)
			{
				SYCLog.Error("AsyncRefreshValue error: " + ex);
			}
			finally
			{
				Thread.Sleep(1000);
			}
		}
	}

	private void RefreshValues()
	{
		List<DebugVariables> listFilters = new List<DebugVariables>();
		new List<string>();
		try
		{
			List<DebugVariables> checkedDevicesDatas = DebugViewModel.GetCheckedDevicesDatas(ExcuteGetDebugVariables);
			listFilters = (from l in checkedDevicesDatas
				where Predicate(l)
				orderby l.addTime
				select l).ToList();
			int index = 1;
			listFilters.ForEach((DebugVariables l) =>
			{
				l.stringTime = TimeStampHelper.TimeStampToDateTime(l.time).ToString(DebugViewModel.DateTimeStringFormat);
				l.value = l.value.ToCMSTagValue(l.type);
				l.number = index++;
			});
			Execute.OnUIThread(() =>
			{
				if (isReload)
				{
					isReload = false;
					_allDebugVariables.Clear();
					DataItems.Clear();
					_allDebugVariables.AddRange(listFilters);
					DataItems = listFilters;
					IsBusy = false;
					return;
				}
				foreach (DebugVariables item in DataItems.ToList())
				{
					DebugVariables debugVariables = listFilters.FirstOrDefault((DebugVariables p) => p.name == item.name && p.deviceName == item.deviceName);
					if (debugVariables != null)
					{
						item.value = debugVariables.value;
						item.time = debugVariables.time;
						item.quality = debugVariables.quality;
						item.stringTime = debugVariables.stringTime;
						item.pduId = debugVariables.pduId;
					}
				}
			});
		}
		catch (Exception arg)
		{
			SYCLog.Error($"RefreshValues error: {arg}");
		}
	}

	public void SearchClicked()
	{
		_seletedDataTypeKey = SeletedDataType;
		_keyWordKey = KeyWord;
		isReload = true;
	}

	public void UpdateValue(DebugVariables obj)
	{
		if (obj.mode == 0)
		{
			SYCMessageBox.Show("该变量只读，不允许下发数据！");
			return;
		}
		WriteVariableViewModel viewModel = new WriteVariableViewModel
		{
			TagName = obj.name,
			TagDataType = obj.type,
			NewValue = obj.value,
			GatewayAPI = obj.gatewayAPI
		};
		if (WindowManager.ShowDialog(viewModel) == true)
		{
			SYCMessageBox.Show("下发成功");
		}
	}

	public void RefreshValue(DebugVariables obj)
	{
		ReadTagResults readTagResults = obj.gatewayAPI?.ReadTag(new List<string> { obj.name });
		if (readTagResults != null && (readTagResults.code != EnumCodeType.AllFailed || readTagResults.code != EnumCodeType.Other))
		{
			if (readTagResults.tagDatas.TryGetValue(obj.name, out var value))
			{
				if (value != null && value.quality == EnumTagResultType.Successed)
				{
					obj.value = value.data.ToCMSTagValue(obj.type);
					SYCMessageBox.Show("刷新成功");
				}
				else
				{
					SYCMessageBox.Show("刷新失败");
				}
			}
			else
			{
				SYCMessageBox.Show("刷新失败");
			}
		}
		else
		{
			SYCMessageBox.Show("刷新失败");
		}
	}

	private void GetDataTypes()
	{
		DataTypes.Add(AllTagTypeConst);
		DataTypes.AddRange(ProtocolDataType.AllProtocolDataTypes);
		SeletedDataType = DataTypes.FirstOrDefault();
	}

	private void FilterDatatypeData()
	{
		DataItems.Clear();
		DataItems.AddRange(_allDebugVariables.Where((DebugVariables p) => Predicate(p)));
	}

	private bool Predicate(DebugVariables p)
	{
		if (p.type == _seletedDataTypeKey || AllTagTypeConst == _seletedDataTypeKey)
		{
			return p.searchKeyFields.Contains(_keyWordKey);
		}
		return false;
	}

	private static List<DebugVariables> ExcuteGetDebugVariables(string siotName, global::SIOTGatewayAPI.SIOTGatewayAPI gatewayAPI, List<string> devices)
	{
		List<DebugVariables> list = new List<DebugVariables>();
		try
		{
			ResponseDebugVariables debugVariables = gatewayAPI.GetDebugVariables(devices);
			if (debugVariables.variables != null)
			{
				foreach (KeyValuePair<string, List<DebugVariables>> variable in debugVariables.variables)
				{
					variable.Value.ForEach((DebugVariables l) =>
					{
						l.gatewayAPI = gatewayAPI;
						l.deviceName = (string.IsNullOrEmpty(l.deviceName) ? siotName : (siotName + "-" + l.deviceName));
						l.searchKeyFields = l.name + "|" + l.desc + "|" + l.address;
					});
					list.AddRange(variable.Value);
				}
			}
		}
		catch (Exception arg)
		{
			SYCLog.Error($"ExcuteGetDebugVariables error: {arg}");
		}
		return list;
	}

	public void Dispose()
	{
		_tdRefreshValueFlag = false;
		try
		{
			_tdRefreshValue?.Abort();
		}
		catch
		{
		}
		finally
		{
			_tdRefreshValue = null;
		}
	}

	public void TreeNodeCheckedAll()
	{
		SearchClicked();
	}

	public void Clear()
	{
		DataItems.Clear();
	}
}
