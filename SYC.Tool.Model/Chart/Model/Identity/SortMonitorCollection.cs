using System;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.Serialization;

namespace Chart.Model.Identity;

[Serializable]
public abstract class SortMonitorCollection<T, TId> : MonitorCollection<T>, IDisposable where T : ICountable<TId> where TId : IComparable<TId>
{
	public int StartIndex { get; set; }

	public SortMonitorCollection()
	{
		StartIndex = 1;
	}

	protected SortMonitorCollection(SerializationInfo info, StreamingContext context)
		: this()
	{
		T[] array = (T[])info.GetValue("datas", typeof(T[]));
		foreach (T item in array)
		{
			Add(item);
		}
	}

	private void VariableCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		NotifyCollectionChangedAction action = e.Action;
		if ((uint)action <= 2u || action == NotifyCollectionChangedAction.Reset)
		{
			ReCalcNo();
		}
	}

	public void ReCalcNo()
	{
		for (int i = 0; i < Count; i++)
		{
			T val = base[i];
			val.No = MakeIndex(i);
		}
	}

	protected abstract TId MakeIndex(int index);

	public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		info.AddValue("datas", this.ToArray());
	}

	public virtual void Subject()
	{
		CollectionChanged += VariableCollection_CollectionChanged;
		ReCalcNo();
	}

	public virtual void Dispose()
	{
		CollectionChanged -= VariableCollection_CollectionChanged;
	}
}
