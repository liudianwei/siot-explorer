using System;
using System.Linq;
using System.Runtime.CompilerServices;
using SCMSExplorerData;
using SIOTExplorer.NodeDb;
using SYC.Common;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

[Serializable]
public class AlarmLockContext : PropertyChangedBase
{
	private ComboBoxItem<int> writeType;

	public Guid ID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				NotifyOfPropertyChange("ID");
			}
		}
	}

	public int Number
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				NotifyOfPropertyChange("Number");
			}
		}
	}

	public string HeartbeatEvent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("HeartbeatEvent");
			}
		}
	}

	public ComboBoxItem<int> IsEnable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				NotifyOfPropertyChange("IsEnable");
			}
		}
	}

	public string HeartbeatVariable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("HeartbeatVariable");
			}
		}
	}

	public ComboBoxItem<int> WriteType
	{
		get
		{
			return writeType;
		}
		set
		{
			if (!object.Equals(writeType, value))
			{
				writeType = value;
				NotifyOfPropertyChange("WriteType");
				WriteValue = string.Empty;
				NotifyOfPropertyChange("IsWriteValue");
				NotifyOfPropertyChange("IsWriteVariable");
			}
		}
	}

	public bool IsWriteValue => WriteType.Value == 0;

	public bool IsWriteVariable => WriteType.Value == 1;

	public string WriteValue
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("WriteValue");
			}
		}
	}

	public string HeartbeatPeriod
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("HeartbeatPeriod");
			}
		}
	}

	public string StopCondition
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("StopCondition");
			}
		}
	}

	public string StopConditionDisplay
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				NotifyOfPropertyChange("StopConditionDisplay");
			}
		}
	}

	public ScmsAlarmLock ToEntity()
	{
		return new ScmsAlarmLock
		{
			Id = ID,
			HeartBeatVar = HeartbeatVariable,
			HeartEvent = HeartbeatEvent,
			HeartPeriod = int.Parse(HeartbeatPeriod),
			IsEnable = IsEnable.Value,
			WriteType = WriteType.Value,
			WriteValue = WriteValue,
			StopCondition = StopCondition
		};
	}

	public bool ValidityCheck(scmsVariable[] ioVars, scmsInnerVariable[] innerVars, out string msg)
	{
		msg = string.Empty;
		if (string.IsNullOrEmpty(HeartbeatEvent))
		{
			msg = "心跳事件名称不能为空";
			return false;
		}
		if (string.IsNullOrEmpty(HeartbeatVariable))
		{
			msg = "心跳变量不能为空";
			return false;
		}
		if (WriteType.Value == 0 && string.IsNullOrEmpty(WriteValue))
		{
			msg = "心跳写入不能为空";
			return false;
		}
		if (WriteType.Value == 1 && string.IsNullOrEmpty(WriteValue))
		{
			msg = "请选择心跳写入变量";
			return false;
		}
		scmsVariable scmsVariable2 = ioVars.FirstOrDefault((scmsVariable p) => p.vName == HeartbeatVariable);
		scmsInnerVariable scmsInnerVariable2 = innerVars.FirstOrDefault((scmsInnerVariable p) => p.vName == HeartbeatVariable);
		if (scmsVariable2 == null && scmsInnerVariable2 == null)
		{
			msg = "心跳变量不存在";
			return false;
		}
		if (WriteType.Value == 1)
		{
			scmsVariable scmsVariable3 = ioVars.FirstOrDefault((scmsVariable p) => p.vName == WriteValue);
			scmsInnerVariable scmsInnerVariable3 = innerVars.FirstOrDefault((scmsInnerVariable p) => p.vName == WriteValue);
			if (scmsVariable3 == null && scmsInnerVariable3 == null)
			{
				msg = "心跳写入变量不存在";
				return false;
			}
		}
		else
		{
			string dataType = ((scmsVariable2 != null) ? scmsVariable2.vDataType : scmsInnerVariable2.vDataType);
			double? zoom = null;
			if (scmsVariable2 != null && !string.IsNullOrWhiteSpace(scmsVariable2.vZoom) && double.TryParse(scmsVariable2.vZoom, out var result))
			{
				zoom = result;
			}
			if (!ProtocolDataType.CheckData(dataType, WriteValue, out var errorMessage, zoom))
			{
				msg = "心跳写入输入有误，" + errorMessage;
				return false;
			}
		}
		if (!int.TryParse(HeartbeatPeriod, out var result2) || result2 <= 0 || result2 > 86400)
		{
			msg = "心跳周期输入有误，请输入1-86400的整数！";
			return false;
		}
		return true;
	}
}
