using System;
using System.Runtime.CompilerServices;
using SYC.Common;

namespace SCMSExplorer.Model;

public class VariableMode : BaseNotifyPropertyChanged
{
	private bool readEnable = true;

	private bool writeEnable = true;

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

	public Guid RoleId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("RoleId");
			}
		}
	}

	public Guid ArrayId
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("ArrayId");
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

	public bool ReadEnable
	{
		get
		{
			return readEnable;
		}
		set
		{
			if (readEnable != value)
			{
				readEnable = value;
				OnPropertyChanged("ReadEnable");
			}
		}
	}

	public bool WriteEnable
	{
		get
		{
			return writeEnable;
		}
		set
		{
			if (writeEnable != value)
			{
				writeEnable = value;
				OnPropertyChanged("WriteEnable");
			}
		}
	}

	public long AddTime
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("AddTime");
			}
		}
	}
}
