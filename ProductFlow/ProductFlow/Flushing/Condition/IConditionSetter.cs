namespace ProductFlow.Flushing.Condition;

public interface IConditionSetter
{
	string ConditionTag { get; }

	bool IsAccept(IProductContentMakeContext context);

	void Execute(IProductContentMakeContext context);
}
