namespace SCMSExplorer.Common;

public class BracketFoldingStrategy : FoldingStrategyCharBase
{
	public BracketFoldingStrategy()
	{
		StartBrace = '[';
		EndBrace = ']';
	}
}
