using SYC.Common;

namespace ProtocalManagement;

public class ValueRule : BaseNotifyPropertyChanged
{
	private string defaultValue1;

	public string FormatDefaultValue
	{
		get
		{
			if (format != null)
			{
				return format.FormatStr(defaultValue);
			}
			return defaultValue;
		}
	}

	public string defaultValue
	{
		get
		{
			return defaultValue1;
		}
		set
		{
			defaultValue1 = value;
			OnPropertyChanged("defaultValue");
		}
	}

	public string rule { get; set; }

	public int? minValue { get; set; }

	public int? maxValue { get; set; }

	public Format format { get; set; }

	public string customFormat { get; set; }
}
