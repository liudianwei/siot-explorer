using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows;
using ICSharpCode.AvalonEdit;
using SYC.CustomMessageBox;
using SYC.DBConnectionHelper;
using SYC.DataSetHelper;
using SYC.LogToFile;
using SYC.ProgressBar;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class DataSetConfigViewModel : AutoScreen
{
	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	private new Window MainWindow;

	private TextEditor TextEditor;

	private Guid targetGuid;

	private string SQLText = string.Empty;

	public ZipHelper zip = new ZipHelper();

	private static List<string> SqlCommands = new List<string> { "INSERT", "DELETE", "UPDATE", "CTEATE", "DROP", "ALTER" };

	private static string DataPath = string.Empty;

	private bool IsAdd;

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
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataSourceSelected");
			}
		}
	}

	public List<string> DataBaseList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataBaseList");
			}
		}
	}

	public string DataBaseSelected
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataBaseSelected");
			}
		}
	}

	public List<string> DataTableList
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("DataTableList");
			}
		}
	}

	public string DataTableSelected
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataTableSelected");
			}
		}
	}

	public string DataSetName
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("DataSetName");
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

	public DataSetItem CurrentDataSet
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentDataSet");
			}
		}
	}

	public Guid CurrentDataSourceID
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!(field == value))
			{
				field = value;
				OnPropertyChanged("CurrentDataSourceID");
			}
		}
	}

	public string BtnContent
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("BtnContent");
			}
		}
	}

	public Guid TargetGuid => targetGuid;

	public DataSetConfigViewModel(ZipHelper argZip, List<DataSetItem> argDataSetList, DataSetItem argDataSet, Guid argDataSourceID, IWindowManager argWindowManager, IViewManager argViewManager, bool argIsAdd)
	{
		DataSourceList = new List<DataSourceItem>();
		DataBaseList = new List<string>();
		DataTableList = new List<string>();
		DataSetList = new List<DataSetItem>();
		DataPath = ShellViewModel.ProjectPath + "\\datasource\\data.ds";
		zip = argZip;
		DataSetList = argDataSetList;
		CurrentDataSet = argDataSet;
		targetGuid = (CurrentDataSourceID = argDataSourceID);
		WindowManager = argWindowManager;
		ViewManager = argViewManager;
		IsAdd = argIsAdd;
		LoadDataSource();
		LoadCurrentData();
	}

	private void LoadDataSource()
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
		DataSourceList = (List<DataSourceItem>)binaryFormatter.Deserialize(stream);
		DataSourceItem dataSourceItem = DataSourceList.FirstOrDefault((DataSourceItem x) => x.ID == DataSourceItem.sysId);
		if (dataSourceItem != null)
		{
			DataSourceList.Remove(dataSourceItem);
		}
		if (DataSourceList.Count > 0)
		{
			DataSourceSelected = DataSourceList.FirstOrDefault((DataSourceItem d) => d.ID == CurrentDataSourceID);
		}
	}

	private void LoadCurrentData()
	{
		if (IsAdd)
		{
			string fullName = string.Empty;
			string text = "数据集";
			int num = 0;
			do
			{
				num++;
				fullName = text + num;
			}
			while (DataSetList.FirstOrDefault((DataSetItem s) => s.Name == fullName) != null);
			DataSetName = fullName;
			BtnContent = "确定";
		}
		else
		{
			BtnContent = "保存";
			DataSetName = CurrentDataSet.Name;
		}
	}

	public void DataSource_SelectionChanged()
	{
		if (DataSourceSelected == null)
		{
			return;
		}
		DataTableList = new List<string>();
		if (DataSourceSelected.Type == DatabaseType.MySQL)
		{
			MySqlHelper mySqlHelper = new MySqlHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password);
			DataTableList = mySqlHelper.GetDataTableList();
			if (DataTableList.Count() > 0)
			{
				DataTableSelected = DataTableList[0];
			}
		}
		if (DataSourceSelected.Type == DatabaseType.MSSQL)
		{
			MsSqlHelper msSqlHelper = new MsSqlHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password);
			DataTableList = msSqlHelper.GetDataTableList();
			if (DataTableList.Count() > 0)
			{
				DataTableSelected = DataTableList[0];
			}
		}
		if (DataSourceSelected.Type == DatabaseType.SQLite)
		{
			SqliteHelper sqliteHelper = new SqliteHelper(DataSourceSelected.FilePath);
			DataTableList = sqliteHelper.GetDataTableList();
			if (DataTableList.Count() > 0)
			{
				DataTableSelected = DataTableList[0];
			}
		}
		if (DataSourceSelected.Type != DatabaseType.InfluxDB)
		{
			return;
		}
		string text = new InfluxDBHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password).QueryMeasurements(DataSourceSelected.DataBase);
		if (text == "无法连接到远程服务器")
		{
			return;
		}
		DataTable dataTable = InfluxDBHelper.InfluxDataStrToDatatable(text);
		if (dataTable.Rows.Count <= 0)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (DataRow row in dataTable.Rows)
		{
			list.Add(row[0].ToString());
		}
		DataTableList = list;
		DataTableSelected = DataTableList[0];
	}

	public void SelectTable()
	{
		int selectionStart = TextEditor.SelectionStart;
		TextEditor.Text = TextEditor.Text.Insert(selectionStart, DataTableSelected);
		TextEditor.SelectionStart = selectionStart + DataTableSelected.Length;
	}

	public void TextEditor_Loaded(object sender, RoutedEventArgs e)
	{
		TextEditor = sender as TextEditor;
		if (IsAdd)
		{
			if (DataTableSelected != null)
			{
				TextEditor.Text = "select * from ";
				TextEditor.SelectionStart = TextEditor.Text.Length;
			}
		}
		else
		{
			TextEditor.Text = CurrentDataSet.SqlQuery;
			TextEditor.SelectionStart = TextEditor.Text.Length;
		}
	}

	public void OpenDataSetPreview()
	{
		if (CheckData() == true)
		{
			DataSetPreviewViewModel viewModel = new DataSetPreviewViewModel(DataSourceSelected, TextEditor.Text);
			WindowManager.ShowDialog(viewModel);
		}
	}

	public void GreateDataSet()
	{
		if (CheckData() != true)
		{
			return;
		}
		if (string.IsNullOrEmpty(DataSetName))
		{
			SYCMessageBox.Show("请输入数据集名称！");
			return;
		}
		try
		{
			if (IsAdd)
			{
				if (DataSetList.FirstOrDefault((DataSetItem d) => d.Name == DataSetName) != null)
				{
					SYCMessageBox.Show("数据集名称已存在，请重新修改！");
					return;
				}
				DataSetItem dataSetItem = new DataSetItem();
				targetGuid = Guid.NewGuid();
				dataSetItem.ID = targetGuid;
				dataSetItem.Name = DataSetName;
				dataSetItem.SourceID = DataSourceSelected.ID;
				dataSetItem.SqlQuery = TextEditor.Text;
				dataSetItem.Columns = GetColumns();
				DataSetList.Add(dataSetItem);
			}
			else
			{
				if (CurrentDataSet.Name != DataSetName && DataSetList.FirstOrDefault((DataSetItem d) => d.Name == DataSetName) != null)
				{
					SYCMessageBox.Show("数据集名称已存在，请重新修改！");
					return;
				}
				DataSetItem dataSetItem2 = DataSetList.FirstOrDefault((DataSetItem d) => d.ID == CurrentDataSet.ID);
				if (dataSetItem2 != null)
				{
					targetGuid = dataSetItem2.ID;
					dataSetItem2.Name = DataSetName;
					dataSetItem2.SourceID = DataSourceSelected.ID;
					dataSetItem2.SqlQuery = TextEditor.Text;
					dataSetItem2.Columns = GetColumns();
				}
			}
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			using (Stream stream = new MemoryStream())
			{
				binaryFormatter.Serialize(stream, DataSetList);
				zip.SetData("dataset", stream);
				zip.Save(DataPath);
			}
			if (IsAdd)
			{
				SYCMessageBox.Show("创建成功！");
			}
			else
			{
				SYCMessageBox.Show("保存成功！");
			}
			RequestClose(true);
		}
		catch (Exception exception)
		{
			SYCLog.Error($"保存数据管理数据{DataPath}失败", exception);
		}
	}

	public bool? CheckData()
	{
		if (DataSourceSelected == null)
		{
			SYCMessageBox.Show("请选择数据源！");
			return false;
		}
		if (string.IsNullOrEmpty(TextEditor.Text))
		{
			SYCMessageBox.Show("请输入SQL查询语句！");
			return false;
		}
		string text = TextEditor.Text.ToUpper();
		foreach (string sqlCommand in SqlCommands)
		{
			if (text.Contains(sqlCommand))
			{
				SYCMessageBox.Show("SQL语句仅支持查询！");
				return false;
			}
		}
		SQLText = TextEditor.Text.ToLower();
		return SYCProgressBar.Show(() =>
		{
			string sqlStr = string.Empty;
			SqlConvert(out sqlStr);
			if (DataSourceSelected.Type == DatabaseType.MySQL)
			{
				string text2 = new MySqlHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password).CheckSql(sqlStr);
				if (text2 != null)
				{
					SYCMessageBox.Show(text2);
					return false;
				}
			}
			if (DataSourceSelected.Type == DatabaseType.MSSQL)
			{
				string text3 = new MsSqlHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password).CheckSql(sqlStr);
				if (text3 != null)
				{
					SYCMessageBox.Show(text3);
					return false;
				}
			}
			if (DataSourceSelected.Type == DatabaseType.SQLite)
			{
				string text4 = new SqliteHelper(DataSourceSelected.FilePath).CheckSql(sqlStr);
				if (text4 != null)
				{
					SYCMessageBox.Show(text4);
					return false;
				}
			}
			return true;
		}, "数据检查中...");
	}

	public List<Column> GetColumns()
	{
		string sqlStr = string.Empty;
		SqlConvert(out sqlStr);
		List<Column> result = new List<Column>();
		if (DataSourceSelected.Type == DatabaseType.MySQL)
		{
			result = new MySqlHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password).GetColumns(sqlStr);
		}
		if (DataSourceSelected.Type == DatabaseType.MSSQL)
		{
			result = new MsSqlHelper(DataSourceSelected.Server, DataSourceSelected.DataBase, DataSourceSelected.UserName, DataSourceSelected.Password).GetColumns(sqlStr);
		}
		if (DataSourceSelected.Type == DatabaseType.SQLite)
		{
			result = new SqliteHelper(DataSourceSelected.FilePath).GetColumns(sqlStr);
		}
		return result;
	}

	private void SqlConvert(out string sqlStr)
	{
		string text = SQLText;
		List<string> list = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
		if (DataSourceSelected.Type == DatabaseType.MSSQL)
		{
			string value = "top";
			if (!text.Contains(value))
			{
				int index = list.IndexOf("select") + 1;
				list.Insert(index, "top(1)");
				text = string.Join(" ", list);
			}
		}
		else if (DataSourceSelected.Type == DatabaseType.MySQL || DataSourceSelected.Type == DatabaseType.SQLite)
		{
			string value2 = "limit";
			if (!text.Contains(value2))
			{
				int index2 = list.Count();
				list.Insert(index2, "limit 1");
				text = string.Join(" ", list);
			}
		}
		sqlStr = text;
	}
}
