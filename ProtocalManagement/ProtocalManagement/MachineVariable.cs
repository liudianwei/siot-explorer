using System;
using SYC.Common;

namespace ProtocalManagement;

public class MachineVariable : BaseNotifyPropertyChanged
{
	private string name;

	private string describe;

	public int Number { get; set; }

	public Guid vId { get; set; }

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
			OnPropertyChanged("Name");
		}
	}

	public string DataType { get; set; }

	public string Describe
	{
		get
		{
			return describe;
		}
		set
		{
			describe = value;
			OnPropertyChanged("Describe");
		}
	}

	public string GroupName { get; set; }

	public string Address { get; set; }
}
