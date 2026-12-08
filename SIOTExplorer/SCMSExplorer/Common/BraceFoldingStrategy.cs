namespace SCMSExplorer.Common;

public class BraceFoldingStrategy : FoldingStrategyCharBase
{
	public BraceFoldingStrategy()
	{
		StartBrace = '{';
		EndBrace = '}';
	}
}
