using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using BaseDataBase;
using Chart.Model;
using ProductFlow.Settings.Information;
using SCMSExplorerData;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation;

public class FlowBatchSelectVariablesViewModel : AutoScreen
{
	private readonly string[] correlationVariableNames;

	private string keyWord;

	private List<string> dataTypes = new List<string>();

	private ModifyableCorrelationInfo currentCorrelationInfo;

	private VariableDataItem currentVariableDataItem;

	private ComboboxGroup groupSelectedItem;

	private ComboboxDevice deviceSelectedItem;

	private string dataTypeSelectedItem;

	public ObservableCollection<ModifyableCorrelationInfo> Infos { get; }

	public CorrelationInfoCollection Correlations { get; }

	public VariableDataItem CurrentVariableDataItem
	{
		get
		{
			return currentVariableDataItem;
		}
		set
		{
			if (!object.Equals(currentVariableDataItem, value))
			{
				SetAndNotify(ref currentVariableDataItem, value, "CurrentVariableDataItem");
				OnPropertyChanged("CurrentVariableDataItem");
			}
		}
	}

	public ModifyableCorrelationInfo CurrentCorrelationInfo
	{
		get
		{
			return currentCorrelationInfo;
		}
		set
		{
			if (!object.Equals(currentCorrelationInfo, value))
			{
				if (currentCorrelationInfo != null)
				{
					currentCorrelationInfo.ForegroundBrush = ModifyableCorrelationInfo.DefaultBrush;
				}
				SetAndNotify(ref currentCorrelationInfo, value, "CurrentCorrelationInfo");
				OnPropertyChanged("CurrentCorrelationInfo");
			}
		}
	}

	public string KeyWord
	{
		get
		{
			return keyWord;
		}
		set
		{
			if (!string.Equals(keyWord, value, StringComparison.Ordinal))
			{
				SetAndNotify(ref keyWord, value, "KeyWord");
				OnPropertyChanged("KeyWord");
			}
		}
	}

	public ComboboxGroup GroupSelectedItem
	{
		get
		{
			return groupSelectedItem;
		}
		set
		{
			if (!object.Equals(groupSelectedItem, value))
			{
				SetAndNotify(ref groupSelectedItem, value, "GroupSelectedItem");
				FlushGroup();
				OnPropertyChanged("GroupSelectedItem");
			}
		}
	}

	public ComboboxDevice DeviceSelectedItem
	{
		get
		{
			return deviceSelectedItem;
		}
		set
		{
			if (!object.Equals(deviceSelectedItem, value))
			{
				SetAndNotify(ref deviceSelectedItem, value, "DeviceSelectedItem");
				FlushDevice();
				OnPropertyChanged("DeviceSelectedItem");
			}
		}
	}

	public string DataTypeSelectedItem
	{
		get
		{
			return dataTypeSelectedItem;
		}
		set
		{
			if (!string.Equals(dataTypeSelectedItem, value, StringComparison.Ordinal))
			{
				dataTypeSelectedItem = value;
				OnPropertyChanged("DataTypeSelectedItem");
				OnDataTypeChange();
			}
		}
	}

	public ObservableCollection<VariableDataItem> DataItems { get; } = new ObservableCollection<VariableDataItem>();

	public ObservableCollection<ComboboxDevice> DeviceList { get; } = new ObservableCollection<ComboboxDevice>();

	public ObservableCollection<ComboboxGroup> GroupList { get; } = new ObservableCollection<ComboboxGroup>();

	public ObservableCollection<string> DataTypeList { get; } = new ObservableCollection<string>();

	public FlowBatchSelectVariablesViewModel(CorrelationInfoCollection correlations)
	{
		Correlations = correlations;
		Infos = new ObservableCollection<ModifyableCorrelationInfo>(correlations.Select((CorrelationInfo x) => new ModifyableCorrelationInfo(x)));
		correlationVariableNames = correlations.Select((CorrelationInfo x) => x.Info.VariableName).ToArray();
		dataTypes.Add("不限");
		dataTypes.AddRange(ProtocolDataType.Inner);
		InitDeviceList();
		SelectCommand();
	}

	private void OnDataTypeChange()
	{
		DataItems.Clear();
		if (DataTypeSelectedItem != null)
		{
			SelectCommand();
		}
	}

	public void SelectVariable()
	{
		if (CurrentCorrelationInfo != null && CurrentVariableDataItem != null)
		{
			CurrentCorrelationInfo.Correlation.Info.VariableName = CurrentVariableDataItem.VariableName;
			CurrentCorrelationInfo.ForegroundBrush = ModifyableCorrelationInfo.AutoChangedBrush;
		}
	}

	public void VariableTextChanged(object sender, EventArgs e)
	{
	}

	public void VariableLostForce(object sender, EventArgs e)
	{
	}

	public void InitDeviceList()
	{
	}

	public void SelectCommand()
	{
		DataItems.Clear();
		new BaseDbContext();
		new List<VariableDataItem>();
	}

	public void FlushGroup()
	{
		if (DeviceSelectedItem != null && GroupSelectedItem != null)
		{
			DataTypeList.Clear();
		}
	}

	public void FlushDevice()
	{
		if (DeviceSelectedItem == null)
		{
			return;
		}
		GroupList.Clear();
		GroupList.Add(new ComboboxGroup
		{
			ID = 0,
			GID = Guid.Empty,
			GName = "不限"
		});
		using (BaseDbContext baseDbContext = new BaseDbContext())
		{
			var source = (from x in baseDbContext.scmsTree
				where x.nodeType == "variablelist" || x.nodeType == "innerVariableList"
				orderby x.createTime
				select new
				{
					IsInner = (x.nodeType == "innerVariableList"),
					Id = x.nodeId,
					Name = x.nodeName,
					pid = x.nodeFatherId
				}).ToArray();
			if (DeviceSelectedItem.ID == 0 || DeviceSelectedItem.ID == -1)
			{
				ComboboxGroup[] items = (from x in source
					where x.IsInner
					select new ComboboxGroup
					{
						ID = -1,
						GID = x.Id,
						GName = x.Name
					}).ToArray();
				GroupList.AddRange(items);
			}
			if (DeviceSelectedItem.ID == 0 || DeviceSelectedItem.ID == 1)
			{
				ComboboxGroup[] items2 = (from x in source
					where !x.IsInner
					select new ComboboxGroup
					{
						ID = 1,
						GID = x.Id,
						GName = x.Name
					}).ToArray();
				GroupList.AddRange(items2);
			}
		}
		GroupSelectedItem = GroupList[0];
	}

	public void DataGridRemarks_Ascending()
	{
		Infos.Sort((ModifyableCorrelationInfo x) => x.Correlation.Info.Remarks);
	}

	public void DataGridRemarks_Descending()
	{
		Infos.SortByDescending((ModifyableCorrelationInfo x) => x.Correlation.Info.Remarks);
	}

	public void DataGridVariable_Ascending()
	{
		Infos.Sort((ModifyableCorrelationInfo x) => x.Correlation.Info.VariableName);
	}

	public void DataGridVariable_Descending()
	{
		Infos.SortByDescending((ModifyableCorrelationInfo x) => x.Correlation.Info.VariableName);
	}

	public void DataGridProductNo_Ascending()
	{
		Infos.Sort((ModifyableCorrelationInfo x) => x.Correlation.ProductId);
	}

	public void DataGridProductNo_Descending()
	{
		Infos.SortByDescending((ModifyableCorrelationInfo x) => x.Correlation.ProductId);
	}

	public void DataGridShowNo_Ascending()
	{
		Infos.Sort((ModifyableCorrelationInfo x) => x.Correlation.Info.No);
	}

	public void DataGridShowNo_Descending()
	{
		Infos.SortByDescending((ModifyableCorrelationInfo x) => x.Correlation.Info.No);
	}

	public void DataGridName_Ascending()
	{
		DataItems.Sort((VariableDataItem x) => x.VariableName);
	}

	public void DataGridName_Descending()
	{
		DataItems.SortByDescending((VariableDataItem x) => x.VariableName);
	}

	public void DataGridDataType_Ascending()
	{
		DataItems.Sort((VariableDataItem x) => x.VariableDataType);
	}

	public void DataGridDataType_Descending()
	{
		DataItems.SortByDescending((VariableDataItem x) => x.VariableDataType);
	}

	public void DataGridAddress_Ascending()
	{
		DataItems.Sort((VariableDataItem x) => x.VariableAddress);
	}

	public void DataGridAddress_Descending()
	{
		DataItems.SortByDescending((VariableDataItem x) => x.VariableAddress);
	}

	public void DataGridDesc_Ascending()
	{
		DataItems.Sort((VariableDataItem x) => x.VariableDesc);
	}

	public void DataGridDesc_Descending()
	{
		DataItems.SortByDescending((VariableDataItem x) => x.VariableDesc);
	}

	public void DataGridDevice_Ascending()
	{
		DataItems.Sort((VariableDataItem x) => x.DeviceName);
	}

	public void DataGridDevice_Descending()
	{
		DataItems.SortByDescending((VariableDataItem x) => x.DeviceName);
	}

	public void Reduction()
	{
		for (int i = 0; i < Correlations.Count; i++)
		{
			Correlations[i].Info.VariableName = correlationVariableNames[i];
		}
	}

	public void ReductionAndClose()
	{
		Reduction();
		Close();
	}

	public void Confim()
	{
		Close();
	}
}
