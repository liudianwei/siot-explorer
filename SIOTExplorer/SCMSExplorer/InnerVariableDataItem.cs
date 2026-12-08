using System;
using System.Runtime.CompilerServices;
using Stylet;

namespace SCMSExplorer;

public class InnerVariableDataItem : Screen
{
	private string initType;

	private string settingValue;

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

	public string Describe
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Describe");
			}
		}
	}

	public string DataType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataType");
			}
		}
	}

	public string Expression
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Expression");
			}
		}
	}

	public string ExpressionDesc
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("ExpressionDesc");
			}
		}
	}

	public string Min
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Min");
			}
		}
	}

	public string Max
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Max");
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

	public string DataArchive
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataArchive");
			}
		}
	}

	public string InitType
	{
		get
		{
			return initType;
		}
		set
		{
			if (!string.Equals(initType, value, StringComparison.Ordinal))
			{
				initType = value;
				OnPropertyChanged("InitType");
				if (initType == "系统默认值" || initType == "最后记录值")
				{
					IsReadOnly = true;
					SettingValue = "";
				}
				else
				{
					IsReadOnly = false;
				}
			}
		}
	}

	public string SettingValue
	{
		get
		{
			return settingValue;
		}
		set
		{
			if (!string.Equals(settingValue, value, StringComparison.Ordinal))
			{
				if (InitType == "系统默认值" || InitType == "最后记录值")
				{
					settingValue = "";
					OnPropertyChanged("SettingValue");
				}
				else
				{
					settingValue = value;
					OnPropertyChanged("SettingValue");
				}
			}
		}
	}

	public bool IsReadOnly
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsReadOnly");
			}
		}
	}
}
