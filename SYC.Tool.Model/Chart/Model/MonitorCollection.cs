using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;

namespace Chart.Model;

[Serializable]
public class MonitorCollection<T> : ObservableCollection<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	public MonitorCollection()
	{
		CollectionChanged += MonitorCollection_CollectionChanged;
	}

	private void MonitorCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			foreach (INotifyPropertyChanged item in e.NewItems.OfType<INotifyPropertyChanged>())
			{
				item.PropertyChanged -= Item_PropertyChanged;
			}
			return;
		}
		if (e.Action != NotifyCollectionChangedAction.Remove && (e.Action != NotifyCollectionChangedAction.Reset || e.OldItems == null))
		{
			return;
		}
		foreach (INotifyPropertyChanged item2 in e.OldItems.OfType<INotifyPropertyChanged>())
		{
			item2.PropertyChanged -= Item_PropertyChanged;
		}
	}

	private void Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		base.OnPropertyChanged(new PropertyChangedEventArgs("+" + e.PropertyName));
	}

	public new void Clear()
	{
		while (Count != 0)
		{
			RemoveAt(0);
		}
	}
}
