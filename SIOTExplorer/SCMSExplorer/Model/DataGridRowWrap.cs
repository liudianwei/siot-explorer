using Stylet;

namespace SCMSExplorer.Model;

public class DataGridRowWrap<T> : PropertyChangedBase, IDataGridRowWrap
{
	private int m_No;

	private bool m_IsBegingItem;

	private bool m_IsEndItem;

	private bool m_IsSelected;

	private T m_Data;

	public int No
	{
		get
		{
			return m_No;
		}
		set
		{
			if (No != value)
			{
				SetAndNotify(ref m_No, value, "No");
				NotifyOfPropertyChange("No");
			}
		}
	}

	public bool IsBegingItem
	{
		get
		{
			return m_IsBegingItem;
		}
		set
		{
			if (IsBegingItem != value)
			{
				SetAndNotify(ref m_IsBegingItem, value, "IsBegingItem");
				NotifyOfPropertyChange("IsBegingItem");
			}
		}
	}

	public bool IsEndItem
	{
		get
		{
			return m_IsEndItem;
		}
		set
		{
			if (IsEndItem != value)
			{
				SetAndNotify(ref m_IsEndItem, value, "IsEndItem");
				NotifyOfPropertyChange("IsEndItem");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return m_IsSelected;
		}
		set
		{
			if (IsSelected != value)
			{
				SetAndNotify(ref m_IsSelected, value, "IsSelected");
				NotifyOfPropertyChange("IsSelected");
			}
		}
	}

	public T Data
	{
		get
		{
			return m_Data;
		}
		set
		{
			if (!object.Equals(Data, value))
			{
				SetAndNotify(ref m_Data, value, "Data");
				NotifyOfPropertyChange("Data");
			}
		}
	}

	public DataGridRowWrap(T data)
	{
		Data = data;
	}

	protected DataGridRowWrap()
	{
	}
}
