using System;
using Chart.Model;

namespace ProductFlow.Flushing.Condition;

[Serializable]
public abstract class EqualConditionSetter : ComparerConditionSetter
{
	public static readonly string EqualConditionTag = "==";

	public override string ConditionTag => EqualConditionTag;

	protected override void RunExecute(IProductContentMakeContext context, StringValue value)
	{
		if (ComparerValue.Equals(value))
		{
			OnEqual(context, value);
		}
		else
		{
			OnNotEqual(context, value);
		}
	}

	protected virtual void OnEqual(IProductContentMakeContext context, StringValue value)
	{
	}

	protected virtual void OnNotEqual(IProductContentMakeContext context, StringValue value)
	{
	}
}
