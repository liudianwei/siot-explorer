using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Prism.Commands;
using Stylet;

namespace SCMSExplorer.Model;

public class DataGridRowCollection<T> : BindableCollection<T> where T : IDataGridRowWrap
{
	private bool m_IsCanUpdate;

	private bool? m_IsSelectedAll = false;

	private ICommand m_SelectAllCommand;

	private ICommand m_RowSelectCommand;

	public bool? IsSelectedAll
	{
		get
		{
			return m_IsSelectedAll;
		}
		set
		{
			if (!Nullable.Equals(IsSelectedAll, value))
			{
				SetProperty(ref m_IsSelectedAll, value, "IsSelectedAll");
			}
		}
	}

	public ICommand SelectAllCommand
	{
		get
		{
			ICommand obj = m_SelectAllCommand ?? new DelegateCommand(() =>
			{
				SwapSelectAll();
			});
			ICommand result = obj;
			m_SelectAllCommand = obj;
			return result;
		}
	}

	public ICommand RowSelectCommand
	{
		get
		{
			ICommand obj = m_RowSelectCommand ?? new DelegateCommand<T>((T args) =>
			{
				if (args != null)
				{
					SwapSelect(args);
				}
			});
			ICommand result = obj;
			m_RowSelectCommand = obj;
			return result;
		}
	}

	public DataGridRowCollection()
	{
		IsSelectedAll = false;
		m_IsCanUpdate = true;
	}

	public DataGridRowCollection(List<T> list, bool? isSelectedAll = false)
		: base((IEnumerable<T>)list)
	{
		IsSelectedAll = isSelectedAll;
		m_IsCanUpdate = true;
		Update();
	}

	public DataGridRowCollection(IEnumerable<T> collection, bool? isSelectedAll = false)
		: base(collection)
	{
		IsSelectedAll = isSelectedAll;
		m_IsCanUpdate = true;
		Update();
	}

	protected bool SetProperty<TT>(ref TT oldValue, TT newValue, [CallerMemberName] string propertyName = "")
	{
		if (!object.Equals(oldValue, newValue))
		{
			oldValue = newValue;
			OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
			return true;
		}
		return false;
	}

	private void UpdateIsSelectedAll()
	{
		bool? isSelectedAll = IsSelectedAll;
		if (Count < 1)
		{
			IsSelectedAll = false;
			return;
		}
		isSelectedAll = ((!this.Any((T a) => a.IsSelected) || !this.Any((T a) => !a.IsSelected)) ? new bool?(!this.Any((T a) => !a.IsSelected)) : ((bool?)null));
		IsSelectedAll = isSelectedAll;
	}

	private void Update()
	{
		int count = Count;
		T val = default;
		for (int i = 0; i < count; i++)
		{
			val = base[i];
			val.No = i + 1;
			if (IsSelectedAll == true)
			{
				val.IsSelected = true;
			}
			else if (IsSelectedAll == false)
			{
				val.IsSelected = false;
			}
			val.IsBegingItem = i == 0;
			val.IsEndItem = i == count - 1;
		}
		UpdateIsSelectedAll();
	}

	public bool SwapSelect(T item)
	{
		if (item == null || !Contains(item))
		{
			return false;
		}
		item.IsSelected = !item.IsSelected;
		UpdateIsSelectedAll();
		return true;
	}

	public void SelectMany(IEnumerable<T> arr)
	{
		if (arr == null)
		{
			return;
		}
		foreach (T item in arr)
		{
			T current = item;
			current.IsSelected = true;
		}
		UpdateIsSelectedAll();
	}

	public void UnSelectMany(IEnumerable<T> arr)
	{
		if (arr == null)
		{
			return;
		}
		foreach (T item in arr)
		{
			T current = item;
			current.IsSelected = false;
		}
		UpdateIsSelectedAll();
	}

	private void UnSelectAll()
	{
		using (IEnumerator<T> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				current.IsSelected = false;
			}
		}
		IsSelectedAll = false;
	}

	private void SelectAll()
	{
		using (IEnumerator<T> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				T current = enumerator.Current;
				current.IsSelected = true;
			}
		}
		IsSelectedAll = true;
	}

	public void SwapSelectAll()
	{
		if (IsSelectedAll == true)
		{
			UnSelectAll();
		}
		else
		{
			SelectAll();
		}
	}

	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
	{
		base.OnCollectionChanged(e);
		if (m_IsCanUpdate && (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Move || e.Action == NotifyCollectionChangedAction.Reset))
		{
			Update();
		}
	}
}
