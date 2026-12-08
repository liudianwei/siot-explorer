using System.Collections.Generic;
using ICSharpCode.AvalonEdit.Document;
using ICSharpCode.AvalonEdit.Folding;

namespace SCMSExplorer.Common;

public class FoldingStrategyCharBase
{
	public char StartBrace { get; set; }

	public char EndBrace { get; set; }

	public void UpdateFoldings(FoldingManager manager, TextDocument document)
	{
		IEnumerable<NewFolding> newFoldings = CreateNewFoldings(document, out var firstErrorOffset);
		manager.UpdateFoldings(newFoldings, firstErrorOffset);
	}

	public IEnumerable<NewFolding> CreateNewFoldings(TextDocument document, out int firstErrorOffset)
	{
		firstErrorOffset = -1;
		return CreateNewFoldings(document);
	}

	public virtual IEnumerable<NewFolding> CreateNewFoldings(ITextSource document)
	{
		List<NewFolding> list = new List<NewFolding>();
		Stack<int> stack = new Stack<int>();
		int num = 0;
		char startBrace = StartBrace;
		char endBrace = EndBrace;
		for (int i = 0; i < document.TextLength; i++)
		{
			char charAt = document.GetCharAt(i);
			if (charAt == startBrace)
			{
				stack.Push(i);
			}
			else if (charAt == endBrace && stack.Count > 0)
			{
				int num2 = stack.Pop();
				if (num2 < num)
				{
					list.Add(new NewFolding(num2, i + 1));
				}
			}
			else if (charAt == '\n' || charAt == '\r')
			{
				num = i + 1;
			}
		}
		list.Sort((NewFolding a, NewFolding b) => a.StartOffset.CompareTo(b.StartOffset));
		return list;
	}
}
