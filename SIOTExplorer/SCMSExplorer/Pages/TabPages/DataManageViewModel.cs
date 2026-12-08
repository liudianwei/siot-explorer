using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using SCMSDataBase;
using SCMSExplorer.Pages.Puppages;
using SYC.Common;
using SYC.CustomMessageBox;
using SYC.DBConnectionHelper;
using SYC.DataSetHelper;
using SYC.LogToFile;
using SYC.ProgressBar;
using Stylet;

namespace SCMSExplorer.Pages.TabPages;

public class DataManageViewModel : AutoUCScreen
{
	public class TreeItem : INotifyPropertyChanged
	{
		public static readonly string FieldImage = "pack://application:,,,/SCMSExplorer;component/Image/DataManage/Field.png";

		public static readonly string DataSetImage = "pack://application:,,,/SCMSExplorer;component/Image/DataManage/DataSet.png";

		private bool isSelected;

		private bool isExpended;

		private string img;

		private string name;

		public Guid ID
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!(field == value))
				{
					field = value;
					RaisePropertyChanged("ID");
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
					RaisePropertyChanged("Name");
				}
			}
		}

		public List<TreeItem> Childern
		{
			get;
			[CompilerGenerated]
			set
			{
				if (!object.Equals(field, value))
				{
					field = value;
					RaisePropertyChanged("Childern");
				}
			}
		}

		public string Img
		{
			get
			{
				return img;
			}
			set
			{
				if (!string.Equals(img, value, StringComparison.Ordinal))
				{
					img = value;
					RaisePropertyChanged("Img");
				}
			}
		}

		public int Type
		{
			get;
			[CompilerGenerated]
			set
			{
				if (field != value)
				{
					field = value;
					RaisePropertyChanged("Type");
				}
			}
		}

		public bool IsExpended
		{
			get
			{
				return isExpended;
			}
			set
			{
				if (isExpended != value)
				{
					isExpended = value;
					RaisePropertyChanged("IsExpended");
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
					RaisePropertyChanged("IsSelected");
				}
			}
		}

		public event PropertyChangedEventHandler PropertyChanged;

		protected void RaisePropertyChanged([CallerMemberName] string propName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
		}
	}

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	public ZipHelper zip = new ZipHelper();

	private static string DataPath = string.Empty;

	public DataSourceItem datasourceselected;

	private readonly string[] timeUnits;

	public List<DataSourceItem> DataSourceList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataSourceList");
			}
		}
	}

	public DataSourceItem DataSourceSelected
	{
		get
		{
			return datasourceselected;
		}
		set
		{
			if (!object.Equals(datasourceselected, value))
			{
				datasourceselected = value;
				OnPropertyChanged("DataSourceSelected");
				if (value != null)
				{
					IsPreview = false;
				}
			}
		}
	}

	public List<DataSetItem> DataSetList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataSetList");
			}
		}
	}

	public List<TreeItem> DataSetTree
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataSetTree");
			}
		}
	}

	public DataSetItem DataSetSelected
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataSetSelected");
			}
		}
	}

	public bool IsActionable
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsActionable");
			}
		}
	}

	public bool IsPreview
	{
		get;
		[CompilerGenerated]
		set
		{
			if (field != value)
			{
				field = value;
				OnPropertyChanged("IsPreview");
			}
		}
	}

	private static Guid sysId => DataSourceItem.sysId;

	public DataManageViewModel(IWindowManager argWindowManager, IViewManager argViewManager)
	{
		DataSourceList = new List<DataSourceItem>();
		DataSetList = new List<DataSetItem>();
		DataSetTree = new List<TreeItem>();
		timeUnits = new string[6] { "小时", "日", "周", "月", "季", "年" };
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		LoadDataPath();
		LoadLocalSet();
		LoadDataSource();
		LoadDataSet();
	}

	private void LoadLocalSet()
	{
		using (ScmsDbContext scmsDbContext = new ScmsDbContext())
		{
			if (scmsDbContext.SCMSSystemTimes.Count() == 0)
			{
				scmsDbContext.SCMSSystemTimes.AddRange(timeUnits.Select((string x) => new SCMSSystemTime
				{
					Name = x
				}));
				scmsDbContext.SaveChanges();
			}
		}
		try
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (Stream stream = zip.GetData("datasource"))
			{
				List<DataSourceItem> list = null;
				list = ((stream != null) ? ((List<DataSourceItem>)binaryFormatter.Deserialize(stream)) : new List<DataSourceItem>());
				if (!list.Any((DataSourceItem x) => x.ID == sysId))
				{
					DataSourceItem item = new DataSourceItem
					{
						ID = sysId,
						Name = "系统数据集",
						Password = ConfigurationManagerHelper.Read("MySQLPassword"),
						UserName = ConfigurationManagerHelper.Read("MySQLUserID"),
						Server = ConfigurationManagerHelper.Read("MySQLServer"),
						Type = DatabaseType.MySQL
					};
					if (list.Count == 0)
					{
						list.Add(item);
					}
					else
					{
						list.Insert(0, item);
					}
					using MemoryStream memoryStream = new MemoryStream();
					binaryFormatter.Serialize(memoryStream, list);
					memoryStream.Seek(0L, SeekOrigin.Begin);
					zip.SetData("datasource", memoryStream);
				}
				using Stream stream2 = zip.GetData("dataset");
				List<DataSetItem> list2 = null;
				list2 = ((stream2 != null) ? ((List<DataSetItem>)binaryFormatter.Deserialize(stream2)) : new List<DataSetItem>());
				if (list2.Count == 0)
				{
					DataSetItem[] array = list2.Where((DataSetItem x) => x.SourceID == sysId).ToArray();
					foreach (DataSetItem item2 in array)
					{
						list2.Remove(item2);
					}
					list2.Add(new DataSetItem
					{
						SourceID = sysId,
						ID = Guid.NewGuid(),
						Name = "时间单位",
						SqlQuery = "select `Name` from scmssystemtime order by Id",
						Columns = new List<Column>
						{
							new Column
							{
								Name = "Name",
								DataType = typeof(string).FullName
							}
						}
					});
					list2.Add(new DataSetItem
					{
						SourceID = sysId,
						ID = Guid.NewGuid(),
						Name = "班次",
						Columns = new List<Column>
						{
							new Column
							{
								Name = "sName",
								DataType = typeof(string).FullName
							}
						}
					});
					list2.Add(new DataSetItem
					{
						SourceID = sysId,
						ID = Guid.NewGuid(),
						Name = "配方",
						SqlQuery = "select `Name` from scmsformula",
						Columns = new List<Column>
						{
							new Column
							{
								Name = "Name",
								DataType = typeof(string).FullName
							}
						}
					});
					using MemoryStream memoryStream2 = new MemoryStream();
					binaryFormatter.Serialize(memoryStream2, list2);
					memoryStream2.Seek(0L, SeekOrigin.Begin);
					zip.SetData("dataset", memoryStream2);
				}
			}
			zip.Save(DataPath);
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
		}
	}

	private void LoadDataPath()
	{
		DataPath = ShellViewModel.ProjectPath + "\\datasource\\data.ds";
		if (File.Exists(DataPath))
		{
			zip.Load(DataPath);
			return;
		}
		Directory.CreateDirectory(ShellViewModel.ProjectPath + "\\datasource");
		new FileStream(DataPath, FileMode.Create).Close();
		zip.Save(DataPath);
		zip.Load(DataPath);
	}

	private void LoadDataSource(bool selectOld = false)
	{
		if (!File.Exists(DataPath))
		{
			return;
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using Stream stream = zip.GetData("datasource");
		if (stream == null)
		{
			return;
		}
		Guid? oldID = DataSourceSelected?.ID;
		DataSourceList = (List<DataSourceItem>)binaryFormatter.Deserialize(stream);
		DataSourceItem dataSourceItem = DataSourceList.Single((DataSourceItem x) => x.ID == sysId);
		string text = ConfigurationManagerHelper.Read("MySQLPassword");
		string text2 = ConfigurationManagerHelper.Read("MySQLUserID");
		string text3 = ConfigurationManagerHelper.Read("MySQLServer");
		if (dataSourceItem.UserName != text2 || dataSourceItem.Password != text || dataSourceItem.Server != text3)
		{
			dataSourceItem.UserName = text2;
			dataSourceItem.Password = text;
			dataSourceItem.Server = text3;
			int index = DataSourceList.IndexOf(dataSourceItem);
			DataSourceList.RemoveAt(index);
			if (DataSourceList.Count == 0)
			{
				DataSourceList.Add(dataSourceItem);
			}
			else
			{
				DataSourceList.Insert(index, dataSourceItem);
			}
			using (MemoryStream memoryStream = new MemoryStream())
			{
				binaryFormatter.Serialize(memoryStream, DataSourceList);
				memoryStream.Seek(0L, SeekOrigin.Begin);
				zip.SetData("datasource", memoryStream);
			}
			zip.Save(DataPath);
		}
		if (DataSourceList.Count <= 0)
		{
			return;
		}
		if (selectOld)
		{
			DataSourceSelected = DataSourceList.FirstOrDefault((DataSourceItem d) =>
			{
				Guid iD = d.ID;
				Guid? guid = oldID;
				return iD == guid;
			});
		}
		if (DataSourceSelected == null)
		{
			DataSourceSelected = DataSourceList.Where((DataSourceItem x) => x.ID != DataSourceItem.sysId).FirstOrDefault();
		}
	}

	private void LoadDataSet(Guid? selectSetId = null)
	{
		if (!File.Exists(DataPath))
		{
			return;
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using Stream stream = zip.GetData("dataset");
		if (stream == null)
		{
			return;
		}
		DataSetList = (List<DataSetItem>)binaryFormatter.Deserialize(stream);
		List<TreeItem> list = new List<TreeItem>();
		if (DataSetList.Count > 0 && DataSourceSelected != null)
		{
			foreach (DataSetItem item3 in DataSetList.Where((DataSetItem d) => d.SourceID == DataSourceSelected.ID))
			{
				if (item3.SourceID == DataSourceItem.sysId)
				{
					continue;
				}
				List<TreeItem> list2 = new List<TreeItem>();
				if (item3.Columns != null)
				{
					foreach (Column column in item3.Columns)
					{
						TreeItem item = new TreeItem
						{
							ID = Guid.Empty,
							Name = column.Name,
							Childern = new List<TreeItem>(),
							Img = TreeItem.FieldImage,
							Type = 2
						};
						list2.Add(item);
					}
				}
				bool flag = item3.ID == selectSetId;
				TreeItem item2 = new TreeItem
				{
					ID = item3.ID,
					Name = item3.Name,
					Childern = list2,
					IsSelected = flag,
					IsExpended = flag,
					Img = TreeItem.DataSetImage,
					Type = 1
				};
				list.Add(item2);
			}
		}
		DataSetTree = list;
	}

	public void DataSource_SelectionChanged()
	{
		if (DataSourceSelected == null)
		{
			return;
		}
		DataSetTree.Clear();
		DataSetSelected = null;
		IEnumerable<DataSetItem> enumerable = DataSetList.Where((DataSetItem d) => d.SourceID == DataSourceSelected.ID);
		List<TreeItem> list = new List<TreeItem>();
		foreach (DataSetItem item3 in enumerable)
		{
			List<TreeItem> list2 = new List<TreeItem>();
			if (item3.Columns != null)
			{
				foreach (Column column in item3.Columns)
				{
					TreeItem item = new TreeItem
					{
						ID = Guid.Empty,
						Name = column.Name,
						Childern = new List<TreeItem>(),
						Img = TreeItem.FieldImage,
						Type = 2
					};
					list2.Add(item);
				}
			}
			TreeItem item2 = new TreeItem
			{
				ID = item3.ID,
				Name = item3.Name,
				Childern = list2,
				Img = TreeItem.DataSetImage,
				Type = 1
			};
			list.Add(item2);
		}
		DataSetTree = list;
	}

	public void AddDataSource()
	{
		DataLinkViewModel viewModel = new DataLinkViewModel(zip, DataSourceList, null, argIsAdd: true);
		if (WindowManager.ShowDialog(viewModel) == true)
		{
			LoadDataSource(selectOld: true);
		}
	}

	public void EditDataSource()
	{
		if (DataSourceSelected == null)
		{
			SYCMessageBox.Show("请选择一条数据源！");
			return;
		}
		if (DataSourceSelected.ID == sysId)
		{
			SYCMessageBox.Show("无法编辑系统数据源");
			return;
		}
		DataLinkViewModel viewModel = new DataLinkViewModel(zip, DataSourceList, DataSourceSelected, argIsAdd: false);
		if (WindowManager.ShowDialog(viewModel) == true)
		{
			LoadDataSource(selectOld: true);
		}
	}

	public void DeleteDataSource()
	{
		if (!File.Exists(DataPath))
		{
			return;
		}
		if (DataSourceSelected == null)
		{
			SYCMessageBox.Show("请选择需要删除的数据源！");
		}
		else if (DataSourceSelected.ID == sysId)
		{
			SYCMessageBox.Show("无法删除系统数据源");
		}
		else
		{
			if (SYCMessageBox.Show($"是否要删除<{DataSourceSelected.Name}>！", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			DataSourceItem dataSourceItem = DataSourceList.FirstOrDefault((DataSourceItem d) => d.ID == DataSourceSelected.ID);
			if (dataSourceItem == null)
			{
				return;
			}
			DataSourceList.Remove(dataSourceItem);
			for (int num = DataSetList.Count - 1; num >= 0; num--)
			{
				if (DataSetList[num].SourceID == dataSourceItem.ID)
				{
					DataSetList.Remove(DataSetList[num]);
				}
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (Stream stream = new MemoryStream())
			{
				binaryFormatter.Serialize(stream, DataSourceList);
				zip.SetData("datasource", stream);
			}
			using (Stream stream2 = new MemoryStream())
			{
				binaryFormatter.Serialize(stream2, DataSetList);
				zip.SetData("dataset", stream2);
			}
			zip.Save(DataPath);
			SYCMessageBox.Show("删除成功！");
			LoadDataSource();
			LoadDataSet();
		}
	}

	public void CopyDataSource()
	{
		if (DataSourceSelected == null)
		{
			return;
		}
		string text = DataSourceSelected.Name;
		List<string> list = DataSourceList.Select((DataSourceItem d) => d.Name).ToList();
		int num = 1;
		while (list.Contains(text))
		{
			text = DataSourceSelected.Name + "(" + num + ")";
			num++;
		}
		DataSourceItem dataSourceItem = new DataSourceItem();
		dataSourceItem.ID = Guid.NewGuid();
		dataSourceItem.Name = text;
		dataSourceItem.Server = DataSourceSelected.Server;
		dataSourceItem.DataBase = DataSourceSelected.DataBase;
		dataSourceItem.UserName = DataSourceSelected.UserName;
		dataSourceItem.Password = DataSourceSelected.Password;
		dataSourceItem.FilePath = DataSourceSelected.FilePath;
		dataSourceItem.Type = DataSourceSelected.Type;
		DataSourceList.Add(dataSourceItem);
		List<DataSetItem> list2 = DataSetList.Where((DataSetItem d) => d.SourceID == DataSourceSelected.ID).ToList();
		if (list2.Count() > 0)
		{
			foreach (DataSetItem item in list2)
			{
				string newDataSetName = item.Name;
				int num2 = 1;
				while (DataSetList.FirstOrDefault((DataSetItem d) => d.Name == newDataSetName) != null)
				{
					newDataSetName = item.Name + "(" + num2 + ")";
					num2++;
				}
				DataSetItem dataSetItem = new DataSetItem();
				dataSetItem.ID = Guid.NewGuid();
				dataSetItem.Name = newDataSetName;
				dataSetItem.SourceID = dataSourceItem.ID;
				dataSetItem.SqlQuery = item.SqlQuery;
				dataSetItem.Columns = item.Columns;
				DataSetList.Add(dataSetItem);
			}
		}
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		using (Stream stream = new MemoryStream())
		{
			binaryFormatter.Serialize(stream, DataSourceList);
			zip.SetData("datasource", stream);
		}
		using (Stream stream2 = new MemoryStream())
		{
			binaryFormatter.Serialize(stream2, DataSetList);
			zip.SetData("dataset", stream2);
		}
		zip.Save(DataPath);
		LoadDataSource();
		LoadDataSet();
	}

	public void ReNameDataSource()
	{
	}

	public void DataSourceDataGrid_ItemRightClick(object sender, DataGridRowEventArgs e)
	{
	}

	public void AddDataSet()
	{
		if (!CheckIsConnect())
		{
			return;
		}
		if (DataSourceSelected.ID == sysId)
		{
			SYCMessageBox.Show("无法在系统数据源新增数据集");
			return;
		}
		DataSetConfigViewModel dataSetConfigViewModel = new DataSetConfigViewModel(zip, DataSetList, null, DataSourceSelected.ID, WindowManager, ViewManager, argIsAdd: true);
		if (WindowManager.ShowDialog(dataSetConfigViewModel) == true)
		{
			LoadDataSource(selectOld: true);
			LoadDataSet(dataSetConfigViewModel.TargetGuid);
		}
	}

	public void EditDataSet()
	{
		if (DataSetSelected == null)
		{
			SYCMessageBox.Show("请选择需要编辑的数据集！");
		}
		else if (DataSetSelected.SourceID == sysId)
		{
			SYCMessageBox.Show("无法编辑系统数据集");
		}
		else if (CheckIsConnect() && DataSetSelected != null)
		{
			DataSetConfigViewModel dataSetConfigViewModel = new DataSetConfigViewModel(zip, DataSetList, DataSetSelected, DataSourceSelected.ID, WindowManager, ViewManager, argIsAdd: false);
			if (WindowManager.ShowDialog(dataSetConfigViewModel) == true)
			{
				LoadDataSource(selectOld: true);
				LoadDataSet(dataSetConfigViewModel.TargetGuid);
			}
		}
	}

	public void DeleteDataSet()
	{
		if (!File.Exists(DataPath))
		{
			return;
		}
		if (DataSetSelected == null)
		{
			SYCMessageBox.Show("请选择需要删除的数据集！");
		}
		else if (DataSetSelected.SourceID == sysId)
		{
			SYCMessageBox.Show("无法删除系统数据集");
		}
		else
		{
			if (SYCMessageBox.Show($"是否要删除<{DataSetSelected.Name}>！", MessageBoxButton.YesNo) != MessageBoxResult.Yes)
			{
				return;
			}
			DataSetItem dataSetItem = DataSetList.FirstOrDefault((DataSetItem d) => d.ID == DataSetSelected.ID);
			if (dataSetItem != null)
			{
				DataSetList.Remove(dataSetItem);
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				using (Stream stream = new MemoryStream())
				{
					binaryFormatter.Serialize(stream, DataSetList);
					zip.SetData("dataset", stream);
					zip.Save(DataPath);
				}
				SYCMessageBox.Show("删除成功！");
				LoadDataSet();
			}
			IsPreview = false;
		}
	}

	public void CopyDataSet()
	{
		if (DataSetSelected != null)
		{
			string text = DataSetSelected.Name;
			List<string> list = DataSetList.Select((DataSetItem d) => d.Name).ToList();
			int num = 1;
			while (list.Contains(text))
			{
				text = DataSetSelected.Name + "(" + num + ")";
				num++;
			}
			DataSetItem dataSetItem = new DataSetItem();
			dataSetItem.ID = Guid.NewGuid();
			dataSetItem.Name = text;
			dataSetItem.SourceID = DataSourceSelected.ID;
			dataSetItem.SqlQuery = DataSetSelected.SqlQuery;
			dataSetItem.Columns = DataSetSelected.Columns;
			DataSetList.Add(dataSetItem);
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (Stream stream = new MemoryStream())
			{
				binaryFormatter.Serialize(stream, DataSetList);
				zip.SetData("dataset", stream);
			}
			zip.Save(DataPath);
			LoadDataSet();
		}
	}

	public void ReNameDataSet()
	{
	}

	public void TreeView_Selected(object sender, RoutedEventArgs e)
	{
		TreeViewItem treeViewItem = e.OriginalSource as TreeViewItem;
		TreeItem selected = treeViewItem.DataContext as TreeItem;
		if (selected.Type == 1)
		{
			IsPreview = true;
		}
		else
		{
			IsPreview = false;
		}
		DataSetSelected = DataSetList.FirstOrDefault((DataSetItem d) => d.ID == selected.ID);
	}

	public void OpenDataSetPreview()
	{
		if (DataSetSelected != null)
		{
			DataSourceItem dataSourceItem = DataSourceList.FirstOrDefault((DataSourceItem d) => d.ID == DataSetSelected.SourceID);
			if (dataSourceItem != null)
			{
				DataSetPreviewViewModel viewModel = new DataSetPreviewViewModel(dataSourceItem, DataSetSelected.SqlQuery);
				WindowManager.ShowDialog(viewModel);
			}
		}
	}

	public void DataSetTreeView_PreviewMouseUp(object sender, MouseButtonEventArgs e)
	{
		if (VisualUpwardSearch<TreeViewItem>(e.OriginalSource as DependencyObject) is TreeViewItem treeViewItem)
		{
			treeViewItem.Focus();
			treeViewItem.IsSelected = true;
			treeViewItem.IsExpanded = !treeViewItem.IsExpanded;
			e.Handled = true;
		}
	}

	public void DataSetTreeView_ItemRightClick(object sender, MouseButtonEventArgs e)
	{
		if (VisualUpwardSearch<TreeViewItem>(e.OriginalSource as DependencyObject) is TreeViewItem treeViewItem)
		{
			treeViewItem.Focus();
			e.Handled = true;
		}
	}

	private static DependencyObject VisualUpwardSearch<T>(DependencyObject source)
	{
		while (source != null && source.GetType() != typeof(T))
		{
			source = VisualTreeHelper.GetParent(source);
		}
		return source;
	}

	public bool CheckCanSaveDataSourceName(string argDataSourceName)
	{
		if (string.IsNullOrEmpty(argDataSourceName))
		{
			return false;
		}
		if (DataSourceList.FirstOrDefault((DataSourceItem d) => d.Name == argDataSourceName) != null)
		{
			SYCMessageBox.Show($"数据源<{argDataSourceName}>已存在，请重新命名！");
			return false;
		}
		return true;
	}

	public bool CheckCanSaveDataSetName(string argDataSetName)
	{
		if (string.IsNullOrEmpty(argDataSetName))
		{
			return false;
		}
		if (DataSetList.FirstOrDefault((DataSetItem d) => d.SourceID == DataSourceSelected.ID && d.Name == argDataSetName) != null)
		{
			SYCMessageBox.Show($"数据集<{argDataSetName}>已存在，请重新命名！");
			return false;
		}
		return true;
	}

	public bool CheckIsConnect()
	{
		if (DataSourceSelected.Type == DatabaseType.MySQL)
		{
			if (SYCProgressBar.Show(() => new MySqlHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password).IsConnect(), "测试连接数据库中...") == false)
			{
				SYCMessageBox.Show("数据库连接不成功，操作失败！");
				return false;
			}
		}
		else if (DataSourceSelected.Type == DatabaseType.MSSQL)
		{
			if (SYCProgressBar.Show(() => new MsSqlHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password).IsConnect(), "测试连接数据库中...") == false)
			{
				SYCMessageBox.Show("数据库连接不成功，操作失败！");
				return false;
			}
		}
		else if (DataSourceSelected.Type == DatabaseType.SQLite && SYCProgressBar.Show(() => new SqliteHelper(DataSourceSelected.FilePath).IsConnect(), "测试连接数据库中...") == false)
		{
			SYCMessageBox.Show("数据库连接不成功，操作失败！");
			return false;
		}
		return true;
	}
}
