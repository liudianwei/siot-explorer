using System;
using System.Collections.ObjectModel;
using System.Linq;
using Chart.Model.Helpers;
using SYC.DataSetHelper;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class ExternalData : NotifyableObject
{
	private ValueMethods valueMethod;

	private DataSourceItem dataSourceId;

	private DataSetItem datasourceSet;

	[NonSerialized]
	private ExternalXAxisSetting currentExternalXAxisSetting;

	[NonSerialized]
	private ExternalFilterSetting currentExternalFilterSetting;

	[NonSerialized]
	private ObservableCollection<DataSetItem> allDataSets;

	[NonSerialized]
	private ObservableCollection<DataSourceItem> dataSources;

	[NonSerialized]
	private ObservableCollection<DataSetItem> dataSets;

	public ExternalXAxisSetting CurrentExternalXAxisSetting
	{
		get
		{
			return currentExternalXAxisSetting;
		}
		set
		{
			RaisePropertyChanged(ref currentExternalXAxisSetting, value, "CurrentExternalXAxisSetting");
		}
	}

	public ObservableCollection<DataSetItem> AllDataSets
	{
		get
		{
			return allDataSets ?? (allDataSets = new ObservableCollection<DataSetItem>());
		}
		set
		{
			RaisePropertyChanged(ref allDataSets, value, "AllDataSets");
		}
	}

	public ObservableCollection<DataSourceItem> DataSources
	{
		get
		{
			return dataSources ?? (dataSources = new ObservableCollection<DataSourceItem>());
		}
		set
		{
			RaisePropertyChanged(ref dataSources, value, "DataSources");
		}
	}

	public ObservableCollection<DataSetItem> DataSets
	{
		get
		{
			return dataSets ?? (dataSets = new ObservableCollection<DataSetItem>());
		}
		set
		{
			RaisePropertyChanged(ref dataSets, value, "DataSets");
		}
	}

	public ExternalFilterSetting CurrentExternalFilterSetting
	{
		get
		{
			return currentExternalFilterSetting;
		}
		set
		{
			RaisePropertyChanged(ref currentExternalFilterSetting, value, "CurrentExternalFilterSetting");
		}
	}

	public ExternalXAxisSettingCollection ExternalXAxisSettings { get; }

	public ValueMethods ValueMethod
	{
		get
		{
			return valueMethod;
		}
		set
		{
			RaisePropertyChanged(ref valueMethod, value, "ValueMethod");
		}
	}

	public ExternalFilterSettingCollection FilterSettingItems { get; }

	public DataSourceItem DataSource
	{
		get
		{
			return dataSourceId;
		}
		set
		{
			RaisePropertyChanged(ref dataSourceId, value, "DataSource");
			UpdateSet();
		}
	}

	public DataSetItem DataSourceSet
	{
		get
		{
			return datasourceSet;
		}
		set
		{
			RaisePropertyChanged(ref datasourceSet, value, "DataSourceSet");
		}
	}

	public ExternalData()
	{
		FilterSettingItems = new ExternalFilterSettingCollection();
		for (int i = 0; i < 1; i++)
		{
			FilterSettingItems.Add(new ExternalFilterSetting
			{
				FilterType = (FilterTypes)(1 + i)
			});
		}
		ExternalXAxisSettings = new ExternalXAxisSettingCollection
		{
			new ExternalXAxisSetting
			{
				Field = "配置字段",
				TypeName = "设备类型"
			}
		};
	}

	public void UpdateDataSources(string projectPath)
	{
		DataSourceItem oldSource = DataSource;
		DataSetItem oldSet = DataSourceSet;
		DataSources.Clear();
		AllDataSets.Clear();
		ZipHelper zip = ExternalDataHelper.LoadZip(projectPath);
		if (zip == null)
		{
			return;
		}
		Tuple<DataSourceItem[], DataSetItem[]> res = ExternalDataHelper.GetDataSources(zip);
		if (res.Item2 != null)
		{
			DataSetItem[] item = res.Item2;
			foreach (DataSetItem item2 in item)
			{
				AllDataSets.Add(item2);
			}
		}
		if (res.Item1 == null)
		{
			return;
		}
		DataSourceItem[] item3 = res.Item1;
		foreach (DataSourceItem item4 in item3)
		{
			DataSources.Add(item4);
		}
		DataSourceItem sysSource = DataSources.FirstOrDefault((DataSourceItem x) => x.ID == DataSourceItem.sysId);
		if (sysSource != null)
		{
			DataSources.Remove(sysSource);
		}
		if (oldSource != null)
		{
			DataSource = DataSources.FirstOrDefault((DataSourceItem d) => d.ID == oldSource.ID);
		}
		else
		{
			DataSource = DataSources.FirstOrDefault();
		}
		if (oldSet != null)
		{
			DataSourceSet = DataSets.FirstOrDefault((DataSetItem d) => d.ID == oldSet.ID);
		}
		else
		{
			DataSourceSet = DataSets.FirstOrDefault();
		}
	}

	private void UpdateSet()
	{
		if (DataSource != null)
		{
			DataSetItem[] array = AllDataSets.Where((DataSetItem s) => s.SourceID == DataSource.ID).ToArray();
			DataSets.Clear();
			DataSetItem[] array2 = array;
			foreach (DataSetItem item in array2)
			{
				DataSets.Add(item);
			}
			DataSourceSet = DataSets.FirstOrDefault();
		}
		else
		{
			DataSets.Clear();
		}
	}
}
