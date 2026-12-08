using System.Collections.Generic;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Folding;

namespace SCMSExplorer.Common;

public class MixedFoldingStrategy : FoldingStrategyCharBase
{
	private FoldingStrategyCharBase[] FoldingStrategyCharBases;

	public MixedFoldingStrategy()
	{
		FoldingStrategyCharBases = new FoldingStrategyCharBase[2]
		{
			new BraceFoldingStrategy(),
			new BracketFoldingStrategy()
		};
	}

	public override IEnumerable<NewFolding> CreateNewFoldings(ITextSource document)
	{
		List<NewFolding> list = new List<NewFolding>();
		FoldingStrategyCharBase[] foldingStrategyCharBases = FoldingStrategyCharBases;
		foreach (FoldingStrategyCharBase foldingStrategyCharBase in foldingStrategyCharBases)
		{
			list.AddRange(foldingStrategyCharBase.CreateNewFoldings(document));
		}
		list.Sort((NewFolding a, NewFolding b) => a.StartOffset.CompareTo(b.StartOffset));
		return list;
	}
}
