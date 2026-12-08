using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Chart.Model;
using ProductFlow.Floating;
using ProductFlow.Settings;

namespace ProductFlow;

public abstract class RelayAutoProductCreator : AutoProductCreator, ICollection<MovableProductFlowElement>, IEnumerable<MovableProductFlowElement>, IEnumerable, IProductMonitor
{
	private readonly List<MovableProductFlowElement> elements = new List<MovableProductFlowElement>();

	private readonly Dictionary<string, IList<MovableProductFlowElement>> entryVariables = new Dictionary<string, IList<MovableProductFlowElement>>();

	public IReadOnlyCollection<MovableProductFlowElement> Elements => elements;

	public int Count => elements.Count;

	bool ICollection<MovableProductFlowElement>.IsReadOnly => false;

	public IReadOnlyDictionary<string, ReadOnlyCollection<MovableProductFlowElement>> EntryVariables => entryVariables.ToDictionary((KeyValuePair<string, IList<MovableProductFlowElement>> x) => x.Key, (KeyValuePair<string, IList<MovableProductFlowElement>> y) => new ReadOnlyCollection<MovableProductFlowElement>(y.Value));

	public event ProductAddHandler ProductAdd;

	public RelayAutoProductCreator()
	{
		PollingTicker.Add(OnPollingTrigger);
	}

	protected void OnPollingTrigger()
	{
		try
		{
			HashSet<string> status = new HashSet<string>(from x in GetTriggerStatus()
				where x.Value
				select x.Key);
			IEnumerable<MovableProductFlowElement> triggers = entryVariables.Where((KeyValuePair<string, IList<MovableProductFlowElement>> x) => status.Contains(x.Key)).SelectMany((KeyValuePair<string, IList<MovableProductFlowElement>> y) => y.Value);
			ClearTriggerStatus(status);
			ProductAdd?.Invoke(this, new ProductAddContext(new HashSet<MovableProductFlowElement>(triggers), status.ToArray()));
		}
		catch (Exception)
		{
		}
	}

	public abstract IFloatingControl[] MakeControls(IProductFlowController controller, MovableProductFlowElement[] element);

	public abstract void ClearTriggerStatus(IEnumerable<string> variables);

	public abstract IReadOnlyDictionary<string, bool> GetTriggerStatus();

	public abstract IReadOnlyDictionary<string, double> GetSpeeds(List<string> variables);

	public virtual IReadOnlyDictionary<string, double> GetSpeeds(params string[] variables)
	{
		return GetSpeeds(variables.ToList());
	}

	protected void ThrowIfPollingTickerBegin()
	{
		if (PollingTicker.IsBegin)
		{
			throw new InvalidOperationException("在定时器PollingTicker启动时，无法进行此操作");
		}
	}

	public void Add(MovableProductFlowElement item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		ThrowIfPollingTickerBegin();
		elements.Add(item);
		if (!entryVariables.ContainsKey(item.EntryVariable))
		{
			entryVariables.Add(item.EntryVariable, new List<MovableProductFlowElement>());
		}
		entryVariables[item.EntryVariable].Add(item);
	}

	public void Clear()
	{
		ThrowIfPollingTickerBegin();
		elements.Clear();
		entryVariables.Clear();
	}

	public bool Contains(MovableProductFlowElement item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		return elements.Contains(item);
	}

	public void CopyTo(MovableProductFlowElement[] array, int arrayIndex)
	{
		elements.CopyTo(array, arrayIndex);
	}

	public bool Remove(MovableProductFlowElement item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		ThrowIfPollingTickerBegin();
		if (entryVariables.ContainsKey(item.EntryVariable))
		{
			IList<MovableProductFlowElement> list = entryVariables[item.EntryVariable];
			list.Remove(item);
			if (list.Count == 0)
			{
				entryVariables.Remove(item.EntryVariable);
			}
		}
		return elements.Remove(item);
	}

	public IEnumerator<MovableProductFlowElement> GetEnumerator()
	{
		return elements.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
