using Newtonsoft.Json;

namespace SIOTGatewayAPI;

public class variable
{
	private int _mode;

	public int index { get; set; }

	public string group { get; set; }

	public string name { get; set; }

	public string desc { get; set; }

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
}
