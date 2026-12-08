using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Controls;
using SCMSExplorer.Pages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.DataSetHelper;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class AssociateComboboxSelectDataSetViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private static string DataPath = string.Empty;

	public ZipHelper zip;

	public AssociateComboBoxSouceItem SelectedItem;

	private readonly Type[] NumericalTypes;

	private readonly Type[] DecimalTypes;

	private readonly Type[] DateTimeTypes;

	private readonly Type[] TextTypes;

	private TreeView treeview;

	private readonly HashSet<Guid> sysSets;

	private DataSetItem[] ds;

	public string Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public string KeyWord
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("KeyWord");
			}
		}
	}

	public ObservableCollection<AssociateComboboxSelectDataSetClass> TreeList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TreeList");
			}
		}
	}

	public ObservableCollection<AssociateComboboxSelectDataSetClass> TreeSouceList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("TreeSouceList");
			}
		}
	}

	public AssociateComboboxSelectDataSetClass CurrentTreeItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentTreeItem");
			}
		}
	}

	public string DefaultSelect
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DefaultSelect");
			}
		}
	}

	public AssociateComboboxSelectDataSetViewModel(IWindowManager WindowManager, IViewManager ViewManager, AssociateComboBoxSouceItem argSouceItem, string argTitle, AssociateDataType argDataTye = AssociateDataType.All, bool argIsOneFlag = false)
	{
		TreeList = new ObservableCollection<AssociateComboboxSelectDataSetClass>();
		TreeSouceList = new ObservableCollection<AssociateComboboxSelectDataSetClass>();
		zip = new ZipHelper();
		NumericalTypes = new Type[11]
		{
			typeof(byte),
			typeof(sbyte),
			typeof(short),
			typeof(ushort),
			typeof(int),
			typeof(uint),
			typeof(long),
			typeof(ulong),
			typeof(float),
			typeof(double),
			typeof(decimal)
		};
		DecimalTypes = new Type[3]
		{
			typeof(double),
			typeof(float),
			typeof(decimal)
		};
		DateTimeTypes = new Type[1] { typeof(DateTime) };
		TextTypes = new Type[1] { typeof(string) };
		sysSets = new HashSet<Guid>();
		DataPath = ShellViewModel.ProjectPath + "\\datasource\\data.ds";
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		Title = argTitle;
		if (!argIsOneFlag)
		{
			LoadDataSet(argDataTye);
		}
		else
		{
			LoadDataSet(argSouceItem, argDataTye);
		}
		if (argSouceItem != null)
		{
			SetSelected(argSouceItem);
		}
	}

	public void ResourceTreeView_Loaded(object sender, RoutedEventArgs e)
	{
		treeview = sender as TreeView;
		if (DefaultSelect == null)
		{
			return;
		}
		foreach (object item in (IEnumerable)treeview.Items)
		{
			TreeViewItem tvi = (TreeViewItem)treeview.ItemContainerGenerator.ContainerFromItem(item);
			SetSelect(tvi, DefaultSelect);
		}
	}

	private bool SetSelect(TreeViewItem tvi, string data)
	{
		if (tvi.Items.Count > 0)
		{
			foreach (AssociateComboboxSelectDataSetClass item in (IEnumerable)tvi.Items)
			{
				TreeViewItem treeViewItem = (TreeViewItem)tvi.ItemContainerGenerator.ContainerFromItem(item);
				if (data == item.Name)
				{
					treeViewItem.IsSelected = true;
					return true;
				}
				SetSelect(treeViewItem, data);
			}
		}
		return false;
	}

	private void LoadDataSet(AssociateComboBoxSouceItem argSouceItem, AssociateDataType argDataTye)
	{
		if (!File.Exists(DataPath))
		{
			return;
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		zip.Load(DataPath);
		using Stream stream = zip.GetData("dataset");
		if (stream == null)
		{
			return;
		}
		List<DataSetItem> source = (List<DataSetItem>)binaryFormatter.Deserialize(stream);
		int num = 1;
		DataSetItem dataSetItem = source.SingleOrDefault((DataSetItem l) => l.ID == argSouceItem.Id);
		if (dataSetItem != null)
		{
			AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass = new AssociateComboboxSelectDataSetClass
			{
				No = num++,
				Id = dataSetItem.ID,
				BI = "/Image/Associate/DataSet.png",
				Name = dataSetItem.Name,
				Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(),
				Parent = null,
				Level = 1
			};
			if (dataSetItem.Columns != null)
			{
				int num2 = 1;
				foreach (Column column in dataSetItem.Columns)
				{
					if (IsDataType(column.DataType, argDataTye))
					{
						associateComboboxSelectDataSetClass.Childern.Add(new AssociateComboboxSelectDataSetClass
						{
							No = num2++,
							Id = dataSetItem.ID,
							Name = column.Name,
							FiledType = column.DataType,
							Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(),
							Parent = associateComboboxSelectDataSetClass,
							Level = 2
						});
					}
				}
				if (associateComboboxSelectDataSetClass.Childern.Count > 0)
				{
					TreeList.Add(associateComboboxSelectDataSetClass);
				}
			}
		}
		TreeSouceList = new ObservableCollection<AssociateComboboxSelectDataSetClass>(TreeList);
	}

	public bool IsSysSet(Guid guid)
	{
		return sysSets.Contains(guid);
	}

	private void LoadDataSet(AssociateDataType argDataTye)
	{
		if (!File.Exists(DataPath))
		{
			return;
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		zip.Load(DataPath);
		using Stream stream = zip.GetData("dataset");
		if (stream == null)
		{
			return;
		}
		List<DataSetItem> list = (List<DataSetItem>)binaryFormatter.Deserialize(stream);
		ds = list.ToArray();
		int num = 1;
		DataSetItem[] array = list.Where((DataSetItem x) => x.SourceID == DataSourceItem.sysId).ToArray();
		AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass = new AssociateComboboxSelectDataSetClass
		{
			No = num++,
			Id = DataSourceItem.sysId,
			BI = "/Image/Associate/DataSet.png",
			Name = "系统数据集",
			Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(),
			Parent = null,
			Level = 1
		};
		DataSetItem[] array2 = array;
		foreach (DataSetItem dataSetItem in array2)
		{
			associateComboboxSelectDataSetClass.Childern.Add(new AssociateComboboxSelectDataSetClass
			{
				No = 1,
				Id = dataSetItem.ID,
				Name = dataSetItem.Name,
				FiledType = typeof(string).ToString(),
				Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(),
				Parent = associateComboboxSelectDataSetClass,
				Level = 2
			});
		}
		TreeList.Add(associateComboboxSelectDataSetClass);
		array2 = array;
		foreach (DataSetItem dataSetItem2 in array2)
		{
			sysSets.Add(dataSetItem2.ID);
			list.Remove(dataSetItem2);
		}
		foreach (DataSetItem item in list)
		{
			AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass2 = new AssociateComboboxSelectDataSetClass
			{
				No = num++,
				Id = item.ID,
				BI = "/Image/Associate/DataSet.png",
				Name = item.Name,
				Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(),
				Parent = null,
				Level = 1
			};
			if (item.Columns == null)
			{
				continue;
			}
			int num3 = 1;
			foreach (Column column in item.Columns)
			{
				if (IsDataType(column.DataType, argDataTye))
				{
					associateComboboxSelectDataSetClass2.Childern.Add(new AssociateComboboxSelectDataSetClass
					{
						No = num3++,
						Id = item.ID,
						Name = column.Name,
						FiledType = column.DataType,
						Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(),
						Parent = associateComboboxSelectDataSetClass2,
						Level = 2
					});
				}
			}
			if (associateComboboxSelectDataSetClass2.Childern.Count > 0)
			{
				TreeList.Add(associateComboboxSelectDataSetClass2);
			}
		}
		TreeSouceList = new ObservableCollection<AssociateComboboxSelectDataSetClass>(TreeList);
	}

	private bool IsDataType(string argItemDataType, AssociateDataType argDataTye)
	{
		switch (argDataTye)
		{
		case AssociateDataType.All:
			return true;
		case AssociateDataType.Decimal:
			if (!DecimalTypes.Contains(Type.GetType(argItemDataType)))
			{
				return false;
			}
			break;
		case AssociateDataType.Numerical:
			if (!NumericalTypes.Contains(Type.GetType(argItemDataType)))
			{
				return false;
			}
			break;
		case AssociateDataType.DateTime:
			if (!DateTimeTypes.Contains(Type.GetType(argItemDataType)))
			{
				return false;
			}
			break;
		case AssociateDataType.Text:
			if (!TextTypes.Contains(Type.GetType(argItemDataType)))
			{
				return false;
			}
			break;
		}
		return true;
	}

	public void SetSelected(AssociateComboBoxSouceItem argSouceItem)
	{
		foreach (AssociateComboboxSelectDataSetClass tree in TreeList)
		{
			if (!(tree.Id == argSouceItem.Id))
			{
				continue;
			}
			foreach (AssociateComboboxSelectDataSetClass item in tree.Childern)
			{
				if (argSouceItem.Name == item.Name)
				{
					item.ItemSelected = true;
					CurrentTreeItem = item;
					SelectedItem = new AssociateComboBoxSouceItem
					{
						Id = item.Id,
						Name = item.Name,
						No = item.No
					};
					break;
				}
			}
		}
	}

	public void TreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
	{
		if (treeview != null)
		{
			CurrentTreeItem = treeview.SelectedItem as AssociateComboboxSelectDataSetClass;
		}
	}

	public void SelectCommand()
	{
		TreeList.Clear();
		if (string.IsNullOrEmpty(KeyWord.Trim()))
		{
			TreeList = new ObservableCollection<AssociateComboboxSelectDataSetClass>(TreeSouceList);
			return;
		}
		int num = 1;
		foreach (AssociateComboboxSelectDataSetClass treeSouce in TreeSouceList)
		{
			AssociateComboboxSelectDataSetClass associateComboboxSelectDataSetClass = new AssociateComboboxSelectDataSetClass
			{
				No = num++,
				Id = treeSouce.Id,
				BI = "/Image/Associate/DataSet.png",
				Name = treeSouce.Name,
				Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(),
				Parent = null,
				Level = 1
			};
			int num2 = 1;
			foreach (AssociateComboboxSelectDataSetClass item in treeSouce.Childern)
			{
				if (item.Name.Contains(KeyWord))
				{
					associateComboboxSelectDataSetClass.Childern.Add(new AssociateComboboxSelectDataSetClass
					{
						No = num2++,
						Id = item.Id,
						Name = item.Name,
						FiledType = item.FiledType,
						Childern = new ObservableCollection<AssociateComboboxSelectDataSetClass>(),
						Parent = associateComboboxSelectDataSetClass,
						Level = 2
					});
				}
			}
			if (associateComboboxSelectDataSetClass.Childern.Count > 0)
			{
				TreeList.Add(associateComboboxSelectDataSetClass);
			}
		}
	}

	public void Save()
	{
		if (CurrentTreeItem == null)
		{
			SYCMessageBox.Show("请选择字段！");
			return;
		}
		if (CurrentTreeItem.Level < 2)
		{
			SYCMessageBox.Show("请选择数据集下的字段！");
			return;
		}
		SelectedItem = new AssociateComboBoxSouceItem
		{
			Id = CurrentTreeItem.Id,
			Name = CurrentTreeItem.Name
		};
		if (sysSets.Contains(CurrentTreeItem.Id))
		{
			SelectedItem.SpcialName = ds.FirstOrDefault((DataSetItem x) => x.ID == CurrentTreeItem.Id)?.Columns.FirstOrDefault()?.Name;
		}
		RequestClose(true);
	}
}
