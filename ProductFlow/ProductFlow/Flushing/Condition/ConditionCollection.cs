using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Chart.Model;

namespace ProductFlow.Flushing.Condition;

[Serializable]
public class ConditionCollection : MonitorCollection<IConditionSetter>, IConditionSetter
{
	public static readonly string DefaultConditionTag = "++";

	private string conditionTag = DefaultConditionTag;

	public string ConditionTag
	{
		get
		{
			return conditionTag;
		}
		set
		{
			conditionTag = value;
			OnPropertyChanged(new PropertyChangedEventArgs("ConditionTag"));
		}
	}

	public void Execute(IProductContentMakeContext context)
	{
		using IEnumerator<IConditionSetter> enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			enumerator.Current.Execute(context);
		}
	}

	public bool IsAccept(IProductContentMakeContext context)
	{
		return this.All((IConditionSetter x) => x.IsAccept(context));
	}
}
