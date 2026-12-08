using System.Windows.Controls;
using ProductFlow.Flushing.Condition;

namespace ProductFlow.Flushing;

public class ConditionProductContentAdapter : DirectProductContentAdapter
{
	public IConditionSetter ConditionSetter { get; set; }

	public ConditionProductContentAdapter(string appendFormater)
		: base(appendFormater)
	{
	}

	protected override void OnUpdatedElement(TextBlock target, IProductContentMakeContext context)
	{
		if (ConditionSetter != null && ConditionSetter.IsAccept(context))
		{
			ConditionSetter.Execute(context);
		}
		base.OnUpdatedElement(target, context);
	}
}
