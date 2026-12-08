using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using SYC.DataSetHelper;
using SYC.LogToFile;

namespace SYC.DBConnectionHelper;

public class SqliteHelper
{
	private string connectStr;

	private string filePath;

	public SqliteHelper(string argFilePath)
	{
		filePath = argFilePath;
		connectStr = $"data source={filePath}";
	}

	public bool IsConnect()
	{
		try
		{
			if (!File.Exists(filePath))
			{
				return false;
			}
			return true;
		}
		catch (SQLiteException exception)
		{
			SYCLog.Error("连接数据库出错", exception);
		}
		return false;
	}

	public List<string> GetDataTableList()
	{
		try
		{
			List<string> list = new List<string>();
			using SQLiteConnection conn = new SQLiteConnection(connectStr);
			SQLiteCommand sQLiteCommand = new SQLiteCommand("select name from sqlite_master where type='table' order by name");
			conn.Open();
			sQLiteCommand.Connection = conn;
			SQLiteDataReader reader = sQLiteCommand.ExecuteReader();
			if (reader.HasRows)
			{
				while (reader.Read())
				{
					list.Add(reader.GetString(0));
				}
			}
			conn.Close();
			return list;
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取数据库下的所有表出错", exception);
			return null;
		}
	}

	public DataTable GetQueryData2(string sql)
	{
		sql += " where id =66666";
		DataTable dt = new DataTable();
		using SQLiteConnection conn = new SQLiteConnection(connectStr);
		using SQLiteCommand cmd = new SQLiteCommand(sql);
		conn.Open();
		cmd.Connection = conn;
		SQLiteDataReader dr = cmd.ExecuteReader();
		dt.Load(dr);
		dr.Close();
		return dt;
	}

	public DataTable GetQueryData(string sql)
	{
		try
		{
			DataTable dataTable = new DataTable();
			using (SQLiteConnection conn = new SQLiteConnection(connectStr))
			{
				conn.Open();
				using (SQLiteCommand cmd = new SQLiteCommand(sql))
				{
					cmd.Connection = conn;
					using SQLiteDataReader dr = cmd.ExecuteReader();
					List<int> dtCols = new List<int>();
					List<int> otherCols = new List<int>();
					for (int i = 0; i < dr.FieldCount; i++)
					{
						DataColumn column = new DataColumn();
						column.DataType = typeof(string);
						column.ColumnName = dr.GetName(i);
						dataTable.Columns.Add(column);
						if (dr.GetFieldType(i) == typeof(DateTime))
						{
							dtCols.Add(i);
						}
						else
						{
							otherCols.Add(i);
						}
					}
					while (dr.Read())
					{
						DataRow row = dataTable.NewRow();
						foreach (int i2 in otherCols)
						{
							row[i2] = dr.GetValue(i2);
						}
						foreach (int i3 in dtCols)
						{
							try
							{
								if (DateTime.TryParse(dr.GetString(i3), out var time))
								{
									row[i3] = time.ToString("yyyy-MM-dd HH:mm:ss");
									continue;
								}
								object value = dr.GetValue(i3);
								if (value != null)
								{
									row[i3] = value.ToString();
								}
								else
								{
									row[i3] = "";
								}
							}
							catch (Exception)
							{
								row[i3] = " ";
							}
						}
						dataTable.Rows.Add(row);
					}
					dr.Close();
				}
				conn.Close();
			}
			return dataTable;
		}
		catch (Exception exception)
		{
			SYCLog.Error("通过sql命令查询数据表出错", exception);
			return new DataTable();
		}
	}

	public List<Column> GetColumns(string sql)
	{
		try
		{
			List<Column> list = new List<Column>();
			DataTable dt = new DataTable();
			using SQLiteConnection conn = new SQLiteConnection(connectStr);
			using SQLiteCommand cmd = new SQLiteCommand(sql);
			conn.Open();
			cmd.Connection = conn;
			SQLiteDataReader dr = cmd.ExecuteReader();
			int fieldCount = dr.FieldCount;
			for (int i = 0; i < fieldCount; i++)
			{
				DataColumn dColumn = new DataColumn();
				Type type = dr.GetFieldType(i);
				dColumn.DataType = type;
				dColumn.ColumnName = dr.GetName(i);
				dt.Columns.Add(dColumn);
			}
			if (dt.Columns.Count > 0)
			{
				for (int j = 0; j < dt.Columns.Count; j++)
				{
					Column column = new Column
					{
						Name = dt.Columns[j].ColumnName,
						DataType = dt.Columns[j].DataType.ToString()
					};
					list.Add(column);
				}
			}
			return list;
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取查询语句返回表数据的列名出错", exception);
			return null;
		}
	}

	public string CheckSql(string sql)
	{
		using SQLiteConnection conn = new SQLiteConnection(connectStr);
		using SQLiteCommand cmd = new SQLiteCommand();
		conn.Open();
		cmd.Connection = conn;
		cmd.CommandText = sql;
		try
		{
			cmd.CommandText = sql;
			cmd.ExecuteNonQuery();
			conn.Close();
			return null;
		}
		catch (SQLiteException ex)
		{
			return ex.Message;
		}
	}
}
