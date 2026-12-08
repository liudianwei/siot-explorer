using System;

namespace Chart.Model.Identity.Filter;

[Serializable]
public class ExternalXAxisSetting : NotifyableObject, ICountable<int>
{
	public static readonly string DefaultFieldName = "配置字段";

	private int no;

	private string typeName;

	private string field;

	public int No
	{
		get
		{
			return no;
		}
		set
		{
			RaisePropertyChanged(ref no, value, "No");
		}
	}

	public string TypeName
	{
		get
		{
			return typeName;
		}
		set
		{
			RaisePropertyChanged(ref typeName, value, "TypeName");
		}
	}

	public string Field
	{
		get
		{
			return this.field;
		}
		set
		{
			RaisePropertyChanged(ref this.field, value, "Field");
		}
	}

	public ExternalXAxisSetting()
	{
		TypeName = DefaultFieldName;
		Field = DefaultFieldName;
	}
}
