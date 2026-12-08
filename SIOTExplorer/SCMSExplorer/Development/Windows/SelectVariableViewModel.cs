using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class SelectVariableViewModel : AutoScreen
{
	private Device m_CurrentDevice;

	private DataType m_currentDataType;

	public List<Device> DeviceList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DeviceList");
			}
		}
	}

	public Device CurrentDevice
	{
		get
		{
			return m_CurrentDevice;
		}
		set
		{
			if (m_CurrentDevice != value)
			{
				m_CurrentDevice = value;
				OnPropertyChanged("CurrentDevice");
				RefreshDataType();
			}
		}
	}

	public string DeviceText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DeviceText");
			}
		}
	}

	public bool IsDeviceDropDownOpen
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsDeviceDropDownOpen");
			}
		}
	}

	public List<DataType> DataTypeList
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

	public DataType CurrentDataType
	{
		get
		{
			return m_currentDataType;
		}
		set
		{
			if (m_currentDataType != value)
			{
				m_currentDataType = value;
				OnPropertyChanged("CurrentDataType");
				RefreshTag();
			}
		}
	}

	public string DataTypeText
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataTypeText");
			}
		}
	}

	public bool IsDataTypeDropDownOpen
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsDataTypeDropDownOpen");
			}
		}
	}

	public string TagKeyword
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("TagKeyword");
			}
		}
	}

	public List<Tag> TagList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TagList");
			}
		}
	}

	public Tag CurrentTag
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentTag");
			}
		}
	}

	public SelectVariableViewModel(string argTagID)
	{
		RefreshDevice();
		RefreshDataType();
		RefreshTag();
	}

	public void RefreshDevice(string argName = null)
	{
	}

	public void SearchDevice()
	{
		RefreshDevice(DeviceText);
		IsDeviceDropDownOpen = true;
	}

	public void RefreshDataType(string argName = null)
	{
	}

	public void SearchDataType()
	{
		RefreshDataType(DataTypeText);
		IsDataTypeDropDownOpen = true;
	}

	public void RefreshTag()
	{
	}

	public void Confirm()
	{
		if (CurrentTag == null)
		{
			SYCMessageBox.Show("请选择变量！");
		}
		else
		{
			RequestClose(true);
		}
	}

	public void DataGridDeviceName_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in TagList.ToList()
			orderby u.DeviceName
			select u;
		TagList = new List<Tag>(collection);
	}

	public void DataGridDeviceName_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in TagList.ToList()
			orderby u.DeviceName descending
			select u;
		TagList = new List<Tag>(collection);
	}

	public void DataGridTagDataType_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in TagList.ToList()
			orderby u.TagDataType
			select u;
		TagList = new List<Tag>(collection);
	}

	public void DataGridTagDataType_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in TagList.ToList()
			orderby u.TagDataType descending
			select u;
		TagList = new List<Tag>(collection);
	}

	public void DataGridTagName_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in TagList.ToList()
			orderby u.TagName
			select u;
		TagList = new List<Tag>(collection);
	}

	public void DataGridTagName_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in TagList.ToList()
			orderby u.TagName descending
			select u;
		TagList = new List<Tag>(collection);
	}

	public void DataGridTagAddress_Ascending()
	{
		IOrderedEnumerable<Tag> collection = from u in TagList.ToList()
			orderby u.TagAddress
			select u;
		TagList = new List<Tag>(collection);
	}

	public void DataGridTagAddress_Descending()
	{
		IOrderedEnumerable<Tag> collection = from u in TagList.ToList()
			orderby u.TagAddress descending
			select u;
		TagList = new List<Tag>(collection);
	}
}
