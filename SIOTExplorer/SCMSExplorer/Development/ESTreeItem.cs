using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SCMSExplorer.Development;

public class ESTreeItem : INotifyPropertyChanged
{
	private Guid id;

	private string name;

	private int level;

	private int sortNo;

	private bool itemExpand = true;

	private bool isSelected;

	public Guid ID
	{
		get
		{
			return id;
		}
		set
		{
			if (!(id == value))
			{
				id = value;
				OnPropertyChanged("ID");
			}
		}
	}

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (!string.Equals(name, value, StringComparison.Ordinal))
			{
				name = value;
				OnPropertyChanged("Name");
			}
		}
	}

	public int Level
	{
		get
		{
			return level;
		}
		set
		{
			if (level != value)
			{
				level = value;
				OnPropertyChanged("Level");
			}
		}
	}

	public int SortNo
	{
		get
		{
			return sortNo;
		}
		set
		{
			if (sortNo != value)
			{
				sortNo = value;
				OnPropertyChanged("SortNo");
			}
		}
	}

	public int ItemType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("ItemType");
			}
		}
	}

	public bool ItemExpand
	{
		get
		{
			return itemExpand;
		}
		set
		{
			if (itemExpand != value)
			{
				itemExpand = value;
				OnPropertyChanged("ItemExpand");
			}
		}
	}

	public bool IsSelected
	{
		get
		{
			return isSelected;
		}
		set
		{
			if (isSelected != value)
			{
				isSelected = value;
				OnPropertyChanged("IsSelected");
			}
		}
	}

	public ObservableCollection<ESTreeItem> Childern
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Childern");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
