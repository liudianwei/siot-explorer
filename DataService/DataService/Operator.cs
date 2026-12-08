namespace DataService;

public struct Operator(char OperatorStack, byte Level)
{
	public char OperatorStack = OperatorStack;

	public byte Level = Level;
}
