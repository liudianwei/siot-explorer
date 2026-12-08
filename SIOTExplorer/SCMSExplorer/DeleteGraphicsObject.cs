using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace SCMSExplorer;

public class DeleteGraphicsObject : IUndoCommand
{
	private List<UIElement> deletedObjects;

	protected bool documentModifiedState;

	private Canvas canvas;

	public DeleteGraphicsObject(UIElement el)
	{
		deletedObjects = new List<UIElement>();
		deletedObjects.Add(el);
	}

	public DeleteGraphicsObject(List<UIElement> els)
	{
		deletedObjects = els;
	}

	public void Do(Canvas argCanvas)
	{
		canvas = argCanvas;
		foreach (UIElement deletedObject in deletedObjects)
		{
			canvas.Children.Remove(deletedObject);
		}
	}

	public void Redo()
	{
		foreach (UIElement deletedObject in deletedObjects)
		{
			canvas.Children.Remove(deletedObject);
		}
	}

	public void Undo()
	{
		foreach (UIElement deletedObject in deletedObjects)
		{
			canvas.Children.Add(deletedObject);
		}
	}
}
