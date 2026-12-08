using System.Collections.Generic;

namespace SCMSExplorer.Development.Windows;

public class DataUndoBuffer
{
	private Stack<DataCache> undoStack = new Stack<DataCache>();

	private Stack<DataCache> redoStack = new Stack<DataCache>();

	public void AddCommand(DataCache argDataCache)
	{
		redoStack.Clear();
		undoStack.Push(argDataCache);
	}

	public DataCache UndoCommand()
	{
		if (undoStack.Count == 0)
		{
			return null;
		}
		DataCache dataCache = undoStack.Pop();
		redoStack.Push(dataCache);
		return dataCache;
	}

	public DataCache RedoCommand()
	{
		if (redoStack.Count == 0)
		{
			return null;
		}
		DataCache dataCache = redoStack.Pop();
		undoStack.Push(dataCache);
		return dataCache;
	}
}
