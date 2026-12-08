using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows.Controls;

namespace ProductFlow.Floating;

public class ProductFlowController : IProductFlowController, IReadOnlyDictionary<string, IFloatingControl>, IReadOnlyCollection<KeyValuePair<string, IFloatingControl>>, IEnumerable<KeyValuePair<string, IFloatingControl>>, IEnumerable
{
	private readonly ConcurrentDictionary<string, IFloatingControl> floatingControls;

	public IFloatingControl this[string key] => floatingControls[key];

	public Canvas Container { get; }

	public ReadOnlyDictionary<string, IFloatingControl> FloatingControls => new ReadOnlyDictionary<string, IFloatingControl>(floatingControls);

	public IEnumerable<string> Keys => floatingControls.Keys;

	public IEnumerable<IFloatingControl> Values => floatingControls.Values;

	public int Count => floatingControls.Count;

	public ProductFlowController(Canvas container)
	{
		if (container == null)
		{
			throw new ArgumentNullException("container");
		}
		Container = container;
		floatingControls = new ConcurrentDictionary<string, IFloatingControl>();
	}

	public ProductFlowController(Canvas canvas, IEnumerable<KeyValuePair<string, IFloatingControl>> seek)
		: this(canvas)
	{
		floatingControls = new ConcurrentDictionary<string, IFloatingControl>(seek);
	}

	public bool Add(IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (string.IsNullOrEmpty(control.Element.ElementName))
		{
			throw new ArgumentException("控件名字不能为空");
		}
		return floatingControls.TryAdd(control.Element.ElementName, control);
	}

	public bool Remove(string controlName)
	{
		if (string.IsNullOrWhiteSpace(controlName))
		{
			throw new ArgumentException("message", "controlName");
		}
		IFloatingControl c;
		return floatingControls.TryRemove(controlName, out c);
	}

	public void Clear()
	{
		foreach (KeyValuePair<string, IFloatingControl> item in floatingControls)
		{
			item.Value.Strip(item.Value);
		}
		floatingControls.Clear();
	}

	public bool ContainsKey(string key)
	{
		return floatingControls.ContainsKey(key);
	}

	public IEnumerator<KeyValuePair<string, IFloatingControl>> GetEnumerator()
	{
		return floatingControls.GetEnumerator();
	}

	public bool TryGetValue(string key, out IFloatingControl value)
	{
		return floatingControls.TryGetValue(key, out value);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
