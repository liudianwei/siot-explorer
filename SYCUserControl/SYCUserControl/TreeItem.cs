using System;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace SYCUserControl;

public class TreeItem : INotifyPropertyChanged
{
	private string name;

	private bool itemExpand = true;

	private bool itemselected;

	public Guid ID { get; set; }

	public Guid FatherID { get; set; }

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
			OnPropertyChanged("Name");
		}
	}

	public string NodeDesc { get; set; }

	public int NodeDepth { get; set; }

	public bool ItemExpand
	{
		get
		{
			return itemExpand;
		}
		set
		{
			itemExpand = value;
			OnPropertyChanged("ItemExpand");
		}
	}

	public bool ItemSelected
	{
		get
		{
			return itemselected;
		}
		set
		{
			itemselected = value;
			OnPropertyChanged("ItemSelected");
		}
	}

	public ObservableCollection<TreeItem> Children { get; set; }

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
