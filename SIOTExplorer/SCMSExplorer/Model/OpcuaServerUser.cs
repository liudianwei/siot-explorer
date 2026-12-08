using System;
using System.Runtime.CompilerServices;
using SYC.Common;

namespace SCMSExplorer.Model;

public class OpcuaServerUser : BaseNotifyPropertyChanged
{
	private string name;

	private string remark;

	private string password;

	public int No
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("No");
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
		get
		{
			return name;
		}
		set
		{
			if (!string.Equals(name, value, StringComparison.Ordinal))
			{
				name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public string Remark
	{
		get
		{
			return remark;
		}
		set
		{
			if (!string.Equals(remark, value, StringComparison.Ordinal))
			{
				remark = value;
				OnPropertyChanged("Remark");
			}
		}
	}

	public string Password
	{
		get
		{
			return password;
		}
		set
		{
			if (!string.Equals(password, value, StringComparison.Ordinal))
			{
				password = value;
				OnPropertyChanged("Password");
			}
		}
	}
}
