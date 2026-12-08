using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SCMSExplorer;

public class TreeItem : INotifyPropertyChanged
{
	private string name;

	private bool itemExpand = true;

	public bool _refresh;

	private bool isSelected;

	private object tag;

	public Guid ID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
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

	public string ItemType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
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

	public TreeItem Parent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("Parent");
			}
		}
	}

	public bool Refresh
	{
		get
		{
			return _refresh;
		}
		set
		{
			if (_refresh != value)
			{
				_refresh = value;
				OnPropertyChanged("Refresh");
			}
		}
	}

	public ObservableCollection<TreeItem> Childern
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

	public object Tag
	{
		get
		{
			return tag;
		}
		set
		{
			if (!object.Equals(tag, value))
			{
				tag = value;
				OnPropertyChanged("Tag");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public TreeItem()
	{
		Childern = new ObservableCollection<TreeItem>();
		tag = false;
	}
}
