using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace SCMSExplorer;

public class ModifyGraphicsObject : IUndoCommand
{
	private List<UIElement> modifiedObjects;

	private Canvas canvas;

	private Dictionary<Type, DependencyProperty[]> dependencyPropertys = new Dictionary<Type, DependencyProperty[]>();

	private Dictionary<UIElement, Dictionary<DependencyProperty, object>> values = new Dictionary<UIElement, Dictionary<DependencyProperty, object>>();

	protected bool documentModifiedState;

	public ModifyGraphicsObject(UIElement el, DependencyProperty[] argDependencyProperty)
	{
		modifiedObjects = new List<UIElement>();
		modifiedObjects.Add(el);
		if (argDependencyProperty != null)
		{
			Type type = el.GetType();
			dependencyPropertys[type] = argDependencyProperty;
		}
	}

	public ModifyGraphicsObject(List<UIElement> els, DependencyProperty[] argDependencyProperty)
	{
		modifiedObjects = els;
		if (argDependencyProperty != null)
		{
			RefreshDependencyPropertys(els, argDependencyProperty);
		}
	}

	public ModifyGraphicsObject(List<UIElement> els, Type type, DependencyProperty[] argDependencyProperty)
	{
		modifiedObjects = els;
		if (argDependencyProperty != null)
		{
			dependencyPropertys[type] = argDependencyProperty;
		}
	}

	public ModifyGraphicsObject(List<UIElement> els, Dictionary<Type, DependencyProperty[]> argDependencyPropertyDic)
	{
		modifiedObjects = els;
		if (argDependencyPropertyDic != null)
		{
			dependencyPropertys = argDependencyPropertyDic;
		}
	}

	public void Do(Canvas argCanvas)
	{
		canvas = argCanvas;
		foreach (UIElement modifiedObject in modifiedObjects)
		{
			Dictionary<DependencyProperty, object> dictionary = new Dictionary<DependencyProperty, object>();
			Type type = modifiedObject.GetType();
			if (dependencyPropertys.ContainsKey(type))
			{
				DependencyProperty[] array = dependencyPropertys[type];
				foreach (DependencyProperty dependencyProperty in array)
				{
					object value = CopyValue(modifiedObject, dependencyProperty);
					dictionary[dependencyProperty] = value;
				}
				values[modifiedObject] = dictionary;
			}
		}
	}

	public void Redo()
	{
		foreach (KeyValuePair<UIElement, Dictionary<DependencyProperty, object>> value2 in values)
		{
			UIElement key = value2.Key;
			DependencyProperty[] array = new DependencyProperty[value2.Value.Keys.Count];
			value2.Value.Keys.CopyTo(array, 0);
			DependencyProperty[] array2 = array;
			foreach (DependencyProperty dependencyProperty in array2)
			{
				object value = CopyValue(key, dependencyProperty);
				key.SetValue(dependencyProperty, value2.Value[dependencyProperty]);
				value2.Value[dependencyProperty] = value;
			}
			key.InvalidateVisual();
		}
	}

	public void Undo()
	{
		foreach (KeyValuePair<UIElement, Dictionary<DependencyProperty, object>> value2 in values)
		{
			UIElement key = value2.Key;
			DependencyProperty[] array = new DependencyProperty[value2.Value.Keys.Count];
			value2.Value.Keys.CopyTo(array, 0);
			DependencyProperty[] array2 = array;
			foreach (DependencyProperty dependencyProperty in array2)
			{
				object value = CopyValue(key, dependencyProperty);
				key.SetValue(dependencyProperty, value2.Value[dependencyProperty]);
				value2.Value[dependencyProperty] = value;
			}
			key.InvalidateVisual();
		}
	}

	protected object CopyValue(UIElement ui, DependencyProperty dp)
	{
		object value = ui.GetValue(dp);
		if (value is Freezable)
		{
			return (value as Freezable).Clone();
		}
		return value;
	}

	private IEnumerable<DependencyProperty> GetDependencyProperties(object argInstance)
	{
		return from x in TypeDescriptor.GetProperties(argInstance, new Attribute[1]
			{
				new PropertyFilterAttribute(PropertyFilterOptions.All)
			}).OfType<PropertyDescriptor>()
			select DependencyPropertyDescriptor.FromProperty(x)?.DependencyProperty into x
			where x != null
			select x;
	}

	protected void RefreshDependencyPropertys(List<UIElement> els, DependencyProperty[] argDependencyProperty)
	{
		IEnumerable<string> enumerable = argDependencyProperty.Select((DependencyProperty l) => l.Name).Distinct();
		foreach (UIElement el in els)
		{
			Type type = el.GetType();
			if (dependencyPropertys.ContainsKey(type))
			{
				continue;
			}
			List<DependencyProperty> list = new List<DependencyProperty>();
			IEnumerable<DependencyProperty> dependencyProperties = GetDependencyProperties(el);
			foreach (string name in enumerable)
			{
				DependencyProperty dependencyProperty = dependencyProperties.FirstOrDefault((DependencyProperty l) => l.Name == name);
				if (dependencyProperty != null)
				{
					list.Add(dependencyProperty);
				}
			}
			dependencyPropertys[type] = list.ToArray();
		}
	}
}
