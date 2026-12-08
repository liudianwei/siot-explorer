using Newtonsoft.Json;

namespace SIOTGatewayAPI.Model;

public class DebugMessage
{
	private int _mode;

	private int _direction;

	private int _errorCode;

	public string deviceName { get; set; }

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
				modeDesc = "读取";
				break;
			case 1:
				modeDesc = "下发";
				break;
			default:
				modeDesc = "未知";
				break;
			}
		}
	}

	[JsonIgnore]
	public string modeDesc { get; set; }

	public int direction
	{
		get
		{
			return _direction;
		}
		set
		{
			_direction = value;
			switch (value)
			{
			case 0:
				directionDesc = "发送";
				break;
			case 1:
				directionDesc = "接收";
				break;
			default:
				modeDesc = "未知";
				break;
			}
		}
	}

	[JsonIgnore]
	public string directionDesc { get; set; }

	public string desc { get; set; }

	public string msg { get; set; }

	public int errorCode
	{
		get
		{
			return _errorCode;
		}
		set
		{
			_errorCode = value;
			if (value == 0)
			{
				Foreground = "#F5F5F5";
			}
			else
			{
				Foreground = "#DE5C5C";
			}
		}
	}

	[JsonIgnore]
	public string Foreground { get; set; } = "#F5F5F5";

	public string proModel { get; set; }

	public long time { get; set; }

	public string stringTime { get; set; }
}
