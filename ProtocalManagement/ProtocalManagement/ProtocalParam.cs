using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using SYC.Common;

namespace ProtocalManagement;

public class ProtocalParam : BaseNotifyPropertyChanged
{
	private string selectValue1;

	public string key { get; set; }

	public string name { get; set; }

	public bool isShow { get; set; } = true;

	public bool isPassword { get; set; }

	public string type { get; set; }

	public string unit { get; set; }

	public string toolTip { get; set; }

	public List<string> selectValues { get; set; }

	public string selectValue
	{
		get
		{
			return selectValue1;
		}
		set
		{
			selectValue1 = value;
			OnPropertyChanged("selectValue");
		}
	}

	public ValueRule valueRule { get; set; }

	public bool FormatFunc(string value, out string sample)
	{
		sample = null;
		if (string.IsNullOrEmpty(value))
		{
			return false;
		}
		switch (type)
		{
		default:
			sample = valueRule?.defaultValue;
			if (!string.IsNullOrEmpty(valueRule?.rule) && !Regex.IsMatch(value, valueRule.rule))
			{
				return false;
			}
			break;
		case "bool":
		case "select":
			sample = selectValue ?? selectValues?.FirstOrDefault();
			if (!selectValues.Contains(value))
			{
				return false;
			}
			break;
		}
		return true;
	}
}
