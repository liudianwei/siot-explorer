using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SCMSExplorer.Development.Windows;

public class AssociateComboboxSelectDataSetClass : INotifyPropertyChanged
{
	private string name;

	private string bi = "/Image/Associate/Field.png";

	private bool itemSelected;

	private bool itemExpand = true;

	private AssociateComboboxSelectDataSetClass parent;

	public Guid Id
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("Id");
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

	public int No
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("No");
			}
		}
	}

	public int Level
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("Level");
			}
		}
	}

	public string FiledType
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("FiledType");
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

	public bool ItemSelected
	{
		get
		{
			return itemSelected;
		}
		set
		{
			if (itemSelected != value)
			{
				itemSelected = value;
				OnPropertyChanged("ItemSelected");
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

	public ObservableCollection<AssociateComboboxSelectDataSetClass> Childern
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

	public AssociateComboboxSelectDataSetClass Parent
	{
		get
		{
			return parent;
		}
		set
		{
			if (!object.Equals(parent, value))
			{
				parent = value;
				OnPropertyChanged("Parent");
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	protected void OnPropertyChanged(string propertyName = "")
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
