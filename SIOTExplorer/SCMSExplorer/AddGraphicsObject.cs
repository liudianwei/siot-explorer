using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace SCMSExplorer;

public class AddGraphicsObject : IUndoCommand
{
	private List<UIElement> addedObjects;

	protected bool documentModifiedState;

	private Canvas canvas;

	public Action<UIElement> DeletedAction { get; set; }

	public AddGraphicsObject(UIElement el)
	{
		addedObjects = new List<UIElement>();
		addedObjects.Add(el);
	}

	public AddGraphicsObject(List<UIElement> els)
	{
		addedObjects = els;
	}

	public void Do(Canvas argCanvas)
	{
		canvas = argCanvas;
		foreach (UIElement addedObject in addedObjects)
		{
			canvas.Children.Add(addedObject);
		}
	}

	public void Redo()
	{
		foreach (UIElement addedObject in addedObjects)
		{
			canvas.Children.Add(addedObject);
		}
	}

	public void Undo()
	{
		foreach (UIElement addedObject in addedObjects)
		{
			canvas.Children.Remove(addedObject);
			DeletedAction?.Invoke(addedObject);
		}
	}
}
