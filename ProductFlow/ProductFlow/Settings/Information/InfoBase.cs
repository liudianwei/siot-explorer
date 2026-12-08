using System;
using System.Diagnostics;
using Chart.Model;
using Chart.Model.Identity;
using Newtonsoft.Json;

namespace ProductFlow.Settings.Information;

[Serializable]
[DebuggerDisplay("Id:{Id}, No:{No}, VariableName:{VariableName}, Remarks:{Remarks}")]
public abstract class InfoBase : NotifyableObject, ICountable<int>
{
	private string remarks;

	private int no;

	private string variableName;

	private bool variableCanEmpty;

	[JsonIgnore]
	public Guid Id { get; internal set; }

	[JsonIgnore]
	public bool VariableCanEmpty
	{
		get
		{
			return variableCanEmpty;
		}
		set
		{
			RaisePropertyChanged(ref variableCanEmpty, value, "VariableCanEmpty");
		}
	}

	public string VariableName
	{
		get
		{
			return variableName;
		}
		set
		{
			RaisePropertyChanged(ref variableName, value, "VariableName");
		}
	}

	[JsonIgnore]
	public int No
	{
		get
		{
			return no;
		}
		set
		{
			RaisePropertyChanged(ref no, value, "No");
			NoChanged?.Invoke(this, value);
		}
	}

	public string Remarks
	{
		get
		{
			return remarks;
		}
		set
		{
			RaisePropertyChanged(ref remarks, value, "Remarks");
			RemarkChanged?.Invoke(this, value);
		}
	}

	[field: NonSerialized]
	public event Action<InfoBase, string> RemarkChanged;

	[field: NonSerialized]
	public event Action<InfoBase, int> NoChanged;

	public virtual bool IsVariableEmpty()
	{
		return string.IsNullOrEmpty(VariableName);
	}
}
