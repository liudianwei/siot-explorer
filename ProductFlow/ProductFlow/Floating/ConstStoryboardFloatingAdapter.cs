namespace ProductFlow.Floating;

public class ConstStoryboardFloatingAdapter : StoryboardDirectionFloatingAdapter
{
	public double MoveSpeed { get; set; }

	public ConstStoryboardFloatingAdapter(ProductFlowDirections direction)
		: base(direction)
	{
	}

	protected override double GetTranslation(IFloatingMoveContext context)
	{
		return MoveSpeed;
	}
}
