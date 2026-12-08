using System.Collections.Generic;
using System.ComponentModel;
using SYC.Common;

namespace SIOTGatewayAPI;

public class PduCollection : BaseNotifyPropertyChanged, IListVariable
{
	private long _collectTimestamp;

	private long _curCollectPeriod;

	private long _minCollectPeriod;

	private long _maxCollectPeriod;

	private long _avgCollectPeriod;

	public int index { get; set; }

	[Description("PDU_ID")]
	public string pduId { get; set; }

	[Description("关联变量组")]
	public string variableGroups { get; set; }

	public long collectTimestamp
	{
		get
		{
			return _collectTimestamp;
		}
		set
		{
			_collectTimestamp = value;
			OnPropertyChanged("collectTimestamp");
			OnPropertyChanged("collectTimestampStr");
		}
	}

	[Description("采集时间")]
	public string collectTimestampStr => TimeStampHelper.TimeStampToDateTime(collectTimestamp).ToString("yyyy/MM/dd HH:mm:ss.fff");

	[Description("当前读耗时(ms)")]
	public long curCollectPeriod
	{
		get
		{
			return _curCollectPeriod;
		}
		set
		{
			_curCollectPeriod = value;
			OnPropertyChanged("curCollectPeriod");
		}
	}

	[Description("最小读耗时(ms)")]
	public long minCollectPeriod
	{
		get
		{
			return _minCollectPeriod;
		}
		set
		{
			_minCollectPeriod = value;
			OnPropertyChanged("minCollectPeriod");
		}
	}

	[Description("平均读耗时(ms)")]
	public long avgCollectPeriod
	{
		get
		{
			return _avgCollectPeriod;
		}
		set
		{
			_avgCollectPeriod = value;
			OnPropertyChanged("avgCollectPeriod");
		}
	}

	[Description("最大读耗时(ms)")]
	public long maxCollectPeriod
	{
		get
		{
			return _maxCollectPeriod;
		}
		set
		{
			_maxCollectPeriod = value;
			OnPropertyChanged("maxCollectPeriod");
		}
	}

	public List<variable> variableList { get; set; }
}
