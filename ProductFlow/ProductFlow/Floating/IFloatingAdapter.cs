namespace ProductFlow.Floating;

public interface IFloatingAdapter
{
	void Ready(IFloatingControl control);

	void Move(IFloatingMoveContext control);

	void Reset(IFloatingControl control);

	void Strip(IFloatingControl control);
}
