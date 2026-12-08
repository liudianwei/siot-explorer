using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SCMSExplorer.Pages.Puppages;

public class SSRTreeItem : INotifyPropertyChanged
{
	private string name;

	private string bi;

	private bool itemExpand = true;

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

	public ItemType ItemType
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

	public string UniqueSign
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("UniqueSign");
			}
		}
	}

	public string BI
	{
		get
		{
			return bi;
		}
		set
		{
			if (!string.Equals(bi, value, StringComparison.Ordinal))
			{
				bi = value;
				OnPropertyChanged("BI");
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

	public ObservableCollection<SSRTreeItem> Childern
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
