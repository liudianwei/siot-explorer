using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SYC.DBConnectionHelper;
using SYC.DataSetHelper;
using SYC.LogToFile;
using SYC.ProgressBar;
using Stylet;

namespace SCMSExplorer.Pages.Puppages;

public class DataSetPreviewViewModel : AutoScreen, INotifyPropertyChanged
{
	private DataGrid dataGrid;

	public DataTable dtDataSet;

	public DataSourceItem CurrentDataSource
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!object.Equals(field, value))
			{
				field = value;
				OnPropertyChanged("CurrentDataSource");
			}
		}
	}

	public string CurrentSql
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("CurrentSql");
			}
		}
	}

	public string RowCount
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("RowCount");
			}
		}
	}

	public DataTable DtDataSet
	{
		get
		{
			return dtDataSet;
		}
		set
		{
			if (!object.Equals(dtDataSet, value))
			{
				dtDataSet = value;
				OnPropertyChanged("DtDataSet");
				Notify("DtDataSet");
			}
		}
	}

	public new event PropertyChangedEventHandler PropertyChanged;

	public void Notify(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public DataSetPreviewViewModel(DataSourceItem argDataSource, string argSql)
	{
		RowCount = "5";
		CurrentDataSource = argDataSource;
		CurrentSql = argSql;
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
		if (ConnectCheck() == true)
		{
			LoadTableData();
		}
	}

	private bool? ConnectCheck()
	{
		return SYCProgressBar.Show(() =>
		{
			if (CurrentDataSource.Type == DatabaseType.MySQL)
			{
				return new MySqlHelper(CurrentDataSource.Server, CurrentDataSource.DataBase, CurrentDataSource.UserName, CurrentDataSource.Password).IsConnect();
			}
			if (CurrentDataSource.Type == DatabaseType.MSSQL)
			{
				return new MsSqlHelper(CurrentDataSource.Server, CurrentDataSource.DataBase, CurrentDataSource.UserName, CurrentDataSource.Password).IsConnect();
			}
			return CurrentDataSource.Type != DatabaseType.SQLite || new SqliteHelper(CurrentDataSource.FilePath).IsConnect();
		}, "测试连接数据库中...");
	}

	private void LoadTableData()
	{
		try
		{
			DataTable dtResult = new DataTable();
			SYCProgressBar.Show(() =>
			{
				string sqlStr = string.Empty;
				SqlConvert(out sqlStr);
				if (CurrentDataSource.Type == DatabaseType.MySQL)
				{
					MySqlHelper mySqlHelper = new MySqlHelper(CurrentDataSource.Server, CurrentDataSource.DataBase, CurrentDataSource.UserName, CurrentDataSource.Password);
					dtResult = mySqlHelper.GetQueryData(sqlStr);
				}
				if (CurrentDataSource.Type == DatabaseType.MSSQL)
				{
					MsSqlHelper msSqlHelper = new MsSqlHelper(CurrentDataSource.Server, CurrentDataSource.DataBase, CurrentDataSource.UserName, CurrentDataSource.Password);
					dtResult = msSqlHelper.GetQueryData(sqlStr);
				}
				if (CurrentDataSource.Type == DatabaseType.SQLite)
				{
					SqliteHelper sqliteHelper = new SqliteHelper(CurrentDataSource.FilePath);
					dtResult = sqliteHelper.GetQueryData(sqlStr);
				}
				return true;
			}, "查询中...");
			dataGrid.Columns.Clear();
			foreach (DataColumn column in dtResult.Columns)
			{
				dataGrid.Columns.Add(new DataGridTextColumn
				{
					Header = column.ColumnName,
					Binding = new Binding(column.ColumnName),
					ElementStyle = (Style)Application.Current.TryFindResource("DataGrid_TextBlock")
				});
			}
			int result = 0;
			if (!string.IsNullOrEmpty(RowCount))
			{
				int.TryParse(RowCount, out result);
			}
			DtDataSet = GetSelectDt(result, dtResult);
		}
		catch (Exception ex)
		{
			SYCLog.Error("预览数据出错" + ex);
		}
	}

	private void SqlConvert(out string sqlStr)
	{
		string text = CurrentSql.ToLower();
		List<string> list = text.Split(new char[1] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
		int result = 0;
		if (!string.IsNullOrEmpty(RowCount))
		{
			int.TryParse(RowCount, out result);
		}
		if (CurrentDataSource.Type == DatabaseType.MSSQL)
		{
			string value = "top";
			if (!text.Contains(value))
			{
				int index = list.IndexOf("select") + 1;
				list.Insert(index, "top(" + result + ")");
				text = string.Join(" ", list);
			}
		}
		else if (CurrentDataSource.Type == DatabaseType.MySQL || CurrentDataSource.Type == DatabaseType.SQLite)
		{
			string value2 = "limit";
			if (!text.Contains(value2))
			{
				int index2 = list.Count();
				list.Insert(index2, "limit " + result);
				text = string.Join(" ", list);
			}
		}
		sqlStr = text;
	}

	public void RefreshCommand()
	{
		LoadTableData();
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
}
