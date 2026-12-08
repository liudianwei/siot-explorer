using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using System.Windows.Controls;
using SCMSExplorer.Pages;
using SCMSExplorerData;
using SYC.CustomMessageBox;
using SYC.DBConnectionHelper;
using SYC.DataSetHelper;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class AssociateComboboxDefaultSelectViewModel : AutoScreen
{
	public DataGrid dataGrid;

	private static string DataPath = ShellViewModel.ProjectPath + "\\datasource\\data.ds";

	public ZipHelper zip;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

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

	public ObservableCollection<AssociateComboboxDefaultSelectClass> DataItems
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataItems");
			}
		}
	}

	public AssociateComboboxDefaultSelectClass SelectedItem
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("SelectedItem");
			}
		}
	}

	public string SelectDefault
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("SelectDefault");
			}
		}
	}

	public AssociateComboboxDefaultSelectViewModel(IWindowManager WindowManager, IViewManager ViewManager, string argTitle, AssociateComboBoxSouceItem argSouceItem, string argDefaultShowText = null, bool argFalg = false)
	{
		DataItems = new ObservableCollection<AssociateComboboxDefaultSelectClass>();
		SelectedItem = new AssociateComboboxDefaultSelectClass();
		zip = new ZipHelper();
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		Title = argTitle;
		if (argSouceItem != null)
		{
			InitDataItems(argSouceItem, argDefaultShowText, argFalg);
		}
		else
		{
			SYCMessageBox.Show("请先选择可选范围！");
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
		if (SelectedItem != null)
		{
			dataGrid.ScrollIntoView(SelectedItem);
		}
	}

	private void InitDataItems(AssociateComboBoxSouceItem argSouceItem, string argDefaultShowText, bool argFalg)
	{
		try
		{
			DataItems.Clear();
			if (argFalg)
			{
				AssociateComboboxDefaultSelectClass associateComboboxDefaultSelectClass = new AssociateComboboxDefaultSelectClass
				{
					Name = "全部"
				};
				if (!string.IsNullOrEmpty(argDefaultShowText) && argDefaultShowText == "全部")
				{
					associateComboboxDefaultSelectClass.IsChecked = true;
				}
				DataItems.Add(associateComboboxDefaultSelectClass);
			}
			if (!File.Exists(DataPath))
			{
				return;
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			zip.Load(DataPath);
			using Stream stream = zip.GetData("datasource");
			using Stream stream2 = zip.GetData("dataset");
			if (stream == null || stream2 == null)
			{
				return;
			}
			List<DataSourceItem> source = (List<DataSourceItem>)binaryFormatter.Deserialize(stream);
			List<DataSetItem> source2 = (List<DataSetItem>)binaryFormatter.Deserialize(stream2);
			DataSetItem datasetitem = source2.SingleOrDefault((DataSetItem l) => l.ID == argSouceItem.Id);
			if (datasetitem == null)
			{
				return;
			}
			DataSourceItem dataSourceItem = source.SingleOrDefault((DataSourceItem l) => l.ID == datasetitem.SourceID);
			if (dataSourceItem == null)
			{
				return;
			}
			bool flag = false;
			if (dataSourceItem.ID == DataSourceItem.sysId)
			{
				DataItems.Clear();
				if (argFalg)
				{
					DataItems.Add(new AssociateComboboxDefaultSelectClass
					{
						Name = "全部",
						IsChecked = (!string.IsNullOrEmpty(argDefaultShowText) && argDefaultShowText == "全部")
					});
				}
			}
			if (dataSourceItem.ID == DataSourceItem.sysId && datasetitem.Name == "时间单位")
			{
				DataItems.Clear();
				flag = true;
			}
			DataTable source3 = LoadTableData(dataSourceItem.Type, datasetitem.SqlQuery, dataSourceItem.Server, dataSourceItem.DataBase, dataSourceItem.UserName, dataSourceItem.Password, dataSourceItem.FilePath);
			string name = (argSouceItem.HasSpcialName ? argSouceItem.SpcialName : argSouceItem.Name);
			IEnumerable<object> enumerable = (from d in source3.AsEnumerable()
				select d.Field<object>(name)).ToList().Distinct();
			if (!flag)
			{
				enumerable = enumerable.OrderBy((object l) => l);
			}
			foreach (object item in enumerable)
			{
				if (item != null)
				{
					AssociateComboboxDefaultSelectClass associateComboboxDefaultSelectClass2 = new AssociateComboboxDefaultSelectClass
					{
						Name = item.ToString()
					};
					if (!string.IsNullOrEmpty(argDefaultShowText) && argDefaultShowText == item.ToString())
					{
						associateComboboxDefaultSelectClass2.IsChecked = true;
					}
					DataItems.Add(associateComboboxDefaultSelectClass2);
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("InitDataItems()方法初始化datagrid并设置选中项出现异常", exception);
		}
	}

	private DataTable LoadTableData(DatabaseType argType, string argCurrentSql, string argServer = null, string argDataBase = null, string argUserName = null, string argPassword = null, string argFilePath = null)
	{
		DataTable result = new DataTable();
		switch (argType)
		{
		case DatabaseType.MySQL:
			result = new MySqlHelper(argServer, argDataBase, argUserName, argPassword).GetQueryData(argCurrentSql);
			break;
		case DatabaseType.MSSQL:
			result = new MsSqlHelper(argServer, argDataBase, argUserName, argPassword).GetQueryData(argCurrentSql);
			break;
		case DatabaseType.SQLite:
			result = new SqliteHelper(argFilePath).GetQueryData(argCurrentSql);
			break;
		case DatabaseType.InfluxDB:
			result = InfluxDBHelper.InfluxDataStrToDatatable(new InfluxDBHelper(argServer, argDataBase, argUserName, argPassword).QueryPoints(argCurrentSql));
			break;
		}
		return result;
	}

	public DataTable GetSelectDt(int row, DataTable dt)
	{
		if (dt.Rows.Count < row)
		{
			return dt;
		}
		DataTable dataTable = dt.Clone();
		DataRow[] array = dt.Select("1=1");
		for (int i = 0; i < row; i++)
		{
			dataTable.ImportRow(array[i]);
		}
		return dataTable;
	}

	public void CheckedClick(object sender, RoutedEventArgs e)
	{
		foreach (AssociateComboboxDefaultSelectClass dataItem in DataItems)
		{
			if (dataItem.Name == SelectedItem.Name)
			{
				dataItem.IsChecked = true;
			}
			else
			{
				dataItem.IsChecked = false;
			}
		}
		dataGrid.Items.Refresh();
	}

	public void DataGrid_SelectedCellsChanged()
	{
		if (SelectedItem != null)
		{
			foreach (AssociateComboboxDefaultSelectClass dataItem in DataItems)
			{
				if (dataItem.Name == SelectedItem.Name)
				{
					dataItem.IsChecked = true;
				}
				else
				{
					dataItem.IsChecked = false;
				}
			}
		}
		dataGrid.Items.Refresh();
	}

	public void Save()
	{
		int num = 1;
		foreach (AssociateComboboxDefaultSelectClass dataItem in DataItems)
		{
			if (dataItem.IsChecked)
			{
				SelectDefault = dataItem.Name;
				num++;
			}
			if (num > 2)
			{
				SYCMessageBox.Show("初始选中项只能选择一个！");
				return;
			}
		}
		RequestClose(true);
	}
}
