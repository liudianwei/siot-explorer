using System;
using System.Collections.Generic;
using System.Windows.Controls;

namespace SCMSExplorer;

public class BasicUndoBuffer
{
	private Canvas canvas;

	private Stack<IUndoCommand> undoStack = new Stack<IUndoCommand>();

	private Stack<IUndoCommand> redoStack = new Stack<IUndoCommand>();

	public event EventHandler CanExecuteChanged;

	public void RaiseCanExecuteChanged()
	{
		if (CanExecuteChanged != null)
		{
			CanExecuteChanged(this, new EventArgs());
		}
	}

	public BasicUndoBuffer(Canvas argCanvas)
	{
		canvas = argCanvas;
	}

	public void AddCommand(IUndoCommand command)
	{
		redoStack.Clear();
		command.Do(canvas);
		undoStack.Push(command);
		RaiseCanExecuteChanged();
	}

	public void UndoCommand()
	{
		if (undoStack.Count == 0)
		{
			return;
		}
		IUndoCommand undoCommand = undoStack.Pop();
		try
		{
			undoCommand.Undo();
		}
		finally
		{
			redoStack.Push(undoCommand);
			RaiseCanExecuteChanged();
		}
	}

	public void RedoCommand()
	{
		if (redoStack.Count == 0)
		{
			return;
		}
		IUndoCommand undoCommand = redoStack.Pop();
		try
		{
			undoCommand.Redo();
		}
		finally
		{
			undoStack.Push(undoCommand);
			RaiseCanExecuteChanged();
		}
	}

	public bool CanUndo()
	{
		return undoStack.Count > 0;
	}

	public bool CanRedo()
	{
		return redoStack.Count > 0;
	}
}
