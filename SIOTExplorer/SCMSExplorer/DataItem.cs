using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Stylet;

namespace SCMSExplorer;

public class DataItem : Screen
{
	public static List<string> numRuleList = new List<string> { "舍位取数", "四舍五入", "进位取数" };

	public static List<string> strRuleList = new List<string> { "无", "读取时去除全部空白字符", "读取时去除前后空白字符" };

	private string dataType;

	private string rule;

	public int Number
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Number");
			}
		}
	}

	public Guid ID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("ID");
			}
		}
	}

	public string Name
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public string LastName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("LastName");
			}
		}
	}

	public string Desc
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Desc");
			}
		}
	}

	public string DataType
	{
		get
		{
			return dataType;
		}
		set
		{
			if (string.Equals(dataType, value, StringComparison.Ordinal))
			{
				return;
			}
			dataType = value;
			OnPropertyChanged("DataType");
			List<string> ruleList = GetRuleList(dataType);
			if (ruleList.FirstOrDefault() != RuleList.FirstOrDefault())
			{
				string item = Rule;
				RuleList.Clear();
				RuleList.AddRange(ruleList);
				if (!RuleList.Contains(item))
				{
					Rule = RuleList.FirstOrDefault();
				}
				else
				{
					Rule = item;
				}
			}
		}
	}

	public string Address
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Address");
			}
		}
	}

	public string StringLength
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("StringLength");
			}
		}
	}

	public string Zoom
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Zoom");
			}
		}
	}

	public string Digit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Digit");
			}
		}
	}

	public string LastFormatDigit
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("LastFormatDigit");
			}
		}
	}

	public string Rule
	{
		get
		{
			return rule;
		}
		set
		{
			if (!string.Equals(rule, value, StringComparison.Ordinal) && RuleList.Contains(value))
			{
				rule = value;
				OnPropertyChanged("Rule");
			}
		}
	}

	public ObservableCollection<string> RuleList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("RuleList");
			}
		}
	}

	public string Mode
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Mode");
			}
		}
	}

	public string Interval
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Interval");
			}
		}
	}

	public static List<string> GetRuleList(string vDataType)
	{
		if (vDataType == "字符串" || vDataType == "宽字符串")
		{
			return strRuleList;
		}
		return numRuleList;
	}

	public DataItem()
	{
		RuleList = new ObservableCollection<string>(numRuleList);
		Interval = "100";
	}
}
