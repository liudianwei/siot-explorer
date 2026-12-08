using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using BaseDataBase;
using Stylet;

namespace SCMSExplorer.Development.Windows.Animation.Alarm;

public class SelectAlarmTagsViewModel : AutoScreen
{
	private new Window MainWindow;

	private string m_CurrentAlarmArray;

	private string m_CurrentAlarmType;

	private string m_CurrentDataType;

	private bool m_IsSelectAllUnSelectAlarmTag;

	private bool m_IsSelectAllSelectAlarmTag;

	public List<string> AlarmArrayList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AlarmArrayList");
			}
		}
	}

	public string CurrentAlarmArray
	{
		get
		{
			return m_CurrentAlarmArray;
		}
		set
		{
			if (m_CurrentAlarmArray != value)
			{
				m_CurrentAlarmArray = value;
				OnPropertyChanged("CurrentAlarmArray");
				RefreshAlarmTag();
			}
		}
	}

	public List<string> AlarmTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("AlarmTypeList");
			}
		}
	}

	public string CurrentAlarmType
	{
		get
		{
			return m_CurrentAlarmType;
		}
		set
		{
			if (m_CurrentAlarmType != value)
			{
				m_CurrentAlarmType = value;
				OnPropertyChanged("CurrentAlarmType");
				RefreshAlarmTag();
			}
		}
	}

	public List<string> DataTypeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataTypeList");
			}
		}
	}

	public string CurrentDataType
	{
		get
		{
			return m_CurrentDataType;
		}
		set
		{
			if (m_CurrentDataType != value)
			{
				m_CurrentDataType = value;
				OnPropertyChanged("CurrentDataType");
				RefreshAlarmTag();
			}
		}
	}

	public string Keyword
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Keyword");
			}
		}
	}

	public List<AlarmTagInfo> UnSelectAlarmTagList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("UnSelectAlarmTagList");
			}
		}
	}

	public AlarmTagInfo CurrentUnSelectAlarmTag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentUnSelectAlarmTag");
			}
		}
	}

	public bool IsSelectAllUnSelectAlarmTag
	{
		get
		{
			return m_IsSelectAllUnSelectAlarmTag;
		}
		set
		{
			if (m_IsSelectAllUnSelectAlarmTag != value)
			{
				m_IsSelectAllUnSelectAlarmTag = value;
				OnPropertyChanged("IsSelectAllUnSelectAlarmTag");
				IsSelectAllUnSelectAlarmTagChange();
			}
		}
	}

	public ObservableCollection<AlarmTagInfo> SelectAlarmTagList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectAlarmTagList");
			}
		}
	}

	public AlarmTagInfo CurrentSelectAlarmTag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentSelectAlarmTag");
			}
		}
	}

	public bool IsSelectAllSelectAlarmTag
	{
		get
		{
			return m_IsSelectAllSelectAlarmTag;
		}
		set
		{
			if (m_IsSelectAllSelectAlarmTag != value)
			{
				m_IsSelectAllSelectAlarmTag = value;
				OnPropertyChanged("IsSelectAllSelectAlarmTag");
				IsSelectAllSelectAlarmTagChange();
			}
		}
	}

	public SelectAlarmTagsViewModel(List<AlarmTagInfo> argSelectAlarmTagList)
	{
		if (argSelectAlarmTagList != null)
		{
			SelectAlarmTagList = new ObservableCollection<AlarmTagInfo>(argSelectAlarmTagList.OrderBy((AlarmTagInfo l) => l.TagName));
		}
		RefreshAlarmArray();
		RefreshAlarmType();
		RefreshDataType();
		RefreshAlarmTag();
	}

	public void AddAlarmTag()
	{
		if (UnSelectAlarmTagList == null)
		{
			return;
		}
		foreach (AlarmTagInfo item in UnSelectAlarmTagList.Where((AlarmTagInfo l) => l.IsChecked).ToList())
		{
			item.IsChecked = false;
			if (SelectAlarmTagList.SingleOrDefault((AlarmTagInfo l) => l.TagName == item.TagName && l.AlarmLevel == item.AlarmLevel) == null)
			{
				AlarmTagInfo item2 = new AlarmTagInfo
				{
					TagID = item.TagID,
					TagName = item.TagName,
					AlarmType = item.AlarmType,
					AlarmDevice = item.AlarmDevice,
					AlarmText = item.AlarmText,
					AlarmLevel = item.AlarmLevel
				};
				SelectAlarmTagList.Add(item2);
			}
		}
		IsSelectAllUnSelectAlarmTag = false;
	}

	public void RefreshAlarmArray(string argName = null)
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		List<string> list = new List<string>();
		list.Add("全部");
		List<string> list2 = baseDbContext.scmsAlarmArray.Select((scmsAlarmArray l) => l.aArrayName).ToList();
		if (list2 != null)
		{
			list.AddRange(list2);
		}
		AlarmArrayList = list;
		CurrentAlarmArray = AlarmArrayList.FirstOrDefault();
	}

	public void RefreshAlarmType(string argName = null)
	{
		using BaseDbContext baseDbContext = new BaseDbContext();
		List<string> list = new List<string>();
		list.Add("全部");
		List<string> list2 = (from l in baseDbContext.scmsAlarmType
			orderby l.tName
			select l.tName).ToList();
		if (list2 != null)
		{
			list.AddRange(list2);
		}
		AlarmTypeList = list;
		CurrentAlarmType = AlarmTypeList.FirstOrDefault();
	}

	public void RefreshDataType(string argName = null)
	{
	}

	public void RefreshAlarmTag()
	{
	}

	private void IsSelectAllUnSelectAlarmTagChange()
	{
		if (UnSelectAlarmTagList == null)
		{
			return;
		}
		foreach (AlarmTagInfo unSelectAlarmTag in UnSelectAlarmTagList)
		{
			unSelectAlarmTag.IsChecked = IsSelectAllUnSelectAlarmTag;
		}
	}

	public void DeleteAlarmTag()
	{
		if (SelectAlarmTagList != null)
		{
			List<AlarmTagInfo> list = (from l in SelectAlarmTagList
				where !l.IsChecked
				orderby l.TagName
				select l).ToList();
			SelectAlarmTagList = new ObservableCollection<AlarmTagInfo>(list);
		}
		IsSelectAllSelectAlarmTag = false;
	}

	private void IsSelectAllSelectAlarmTagChange()
	{
		if (SelectAlarmTagList == null)
		{
			return;
		}
		foreach (AlarmTagInfo selectAlarmTag in SelectAlarmTagList)
		{
			selectAlarmTag.IsChecked = IsSelectAllSelectAlarmTag;
		}
	}

	public void Confirm()
	{
		RequestClose(true);
	}
}
