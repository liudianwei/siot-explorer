using Newtonsoft.Json;
using SYC.Common;

namespace SIOTGatewayAPI.Model;

public class DebugVariables : BaseNotifyPropertyChanged, IGroup
{
	private int _mode;

	private string _value;

	private int _quality;

	private long _time;

	private string _stringTime;

	private string _pduId;

	public int number { get; set; }

	public string name { get; set; }

	public string deviceName { get; set; }

	public string arrayId { get; set; }

	public string type { get; set; }

	public string address { get; set; }

	public int mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
			switch (value)
			{
			case 0:
				modeDesc = "只读";
				break;
			case 1:
				modeDesc = "读写";
				break;
			case 2:
				modeDesc = "只写";
				break;
			default:
				modeDesc = "未知";
				break;
			}
		}
	}

	[JsonIgnore]
	public string modeDesc { get; set; }

	public string desc { get; set; }

	public string value
	{
		get
		{
			return _value;
		}
		set
		{
			_value = value;
			OnPropertyChanged("value");
		}
	}

	public int quality
	{
		get
		{
			return _quality;
		}
		set
		{
			_quality = value;
			OnPropertyChanged("quality");
		}
	}

	public long time
	{
		get
		{
			return _time;
		}
		set
		{
			_time = value;
			OnPropertyChanged("time");
		}
	}

	public long addTime { get; set; }

	public string stringTime
	{
		get
		{
			return _stringTime;
		}
		set
		{
			_stringTime = value;
			OnPropertyChanged("stringTime");
		}
	}

	public string pduId
	{
		get
		{
			return _pduId;
		}
		set
		{
			_pduId = value;
			OnPropertyChanged("pduId");
		}
	}

	[JsonIgnore]
	public string searchKeyFields { get; set; } = "";

	[JsonIgnore]
	public SIOTGatewayAPI gatewayAPI { get; set; }
}
