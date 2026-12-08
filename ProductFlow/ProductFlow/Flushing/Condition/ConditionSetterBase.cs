using System;
using Chart.Model;

namespace ProductFlow.Flushing.Condition;

[Serializable]
public abstract class ConditionSetterBase : NotifyableObject, IConditionSetter
{
	private string variableName;

	private string conditionTag;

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

	public virtual string ConditionTag
	{
		get
		{
			return conditionTag;
		}
		protected set
		{
			RaisePropertyChanged(ref conditionTag, value, "ConditionTag");
		}
	}

	public void Execute(IProductContentMakeContext context)
	{
		string val = context.Datas[VariableName];
		OnExecute(context, val);
	}

	protected abstract void OnExecute(IProductContentMakeContext context, string value);

	public bool IsAccept(IProductContentMakeContext context)
	{
		if (VariableName != null)
		{
			return context.Datas.ContainsKey(VariableName);
		}
		return false;
	}
}
