using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using SYC.MYSQl;

namespace SYC.Tool.MySql2Sqlite;

public class MySql2Sqlite
{
	private const string FixTmpDBName = "setting-tmp.sqlite";

	private const string FixDBName = "setting.sqlite";

	private MySqlHelper _mySqlHelper { get; set; }

	public MySql2Sqlite(string mysqlDBName, string[] tableNames, string saveDirectory)
	{
		_mySqlHelper = new MySqlHelper(mysqlDBName);
		string directory = Path.Combine(saveDirectory, "configuration");
		if (!Directory.Exists(directory))
		{
			Directory.CreateDirectory(directory);
		}
		string path = Path.Combine(directory, "setting.sqlite");
		try
		{
			File.OpenWrite(path).Close();
		}
		catch (IOException)
		{
			throw new Exception($"文件<{path}>被占用，请先取消其它软件对文件的占用！");
		}
		List<TableInfo_Sqlite> ts = Convert(mysqlDBName, tableNames);
		string tmpPath = Path.Combine(directory, "setting-tmp.sqlite");
		File.Delete(tmpPath);
		SQLiteConnection.CreateFile(tmpPath);
		using (SQLiteConnection conn = new SQLiteConnection("Data Source=" + tmpPath + ";Version=3"))
		{
			using SQLiteCommand cmd = new SQLiteCommand();
			conn.Open();
			SQLiteTransaction trans = conn.BeginTransaction();
			cmd.Connection = conn;
			int index = 0;
			foreach (TableInfo_Sqlite item in ts)
			{
				foreach (string sql in item.ToSql)
				{
					index++;
					cmd.CommandText = sql;
					cmd.ExecuteNonQuery();
					if (index == 5000)
					{
						index = 0;
						trans.Commit();
						trans = conn.BeginTransaction();
					}
				}
			}
			trans.Commit();
		}
		File.Delete(path);
		File.Move(tmpPath, path);
		File.Delete(tmpPath);
	}

	private List<TableInfo_Sqlite> Convert(string dbName, string[] tableNames)
	{
		List<TableInfo_Sqlite> result = new List<TableInfo_Sqlite>();
		string sql = "SELECT * FROM information_schema.COLUMNS where TABLE_SCHEMA = '" + dbName + "' and TABLE_NAME in ('" + string.Join("','", tableNames) + "')";
		foreach (DataRow rowColumn in _mySqlHelper.ExecuteDataTable(sql).Rows)
		{
			string tableName = (string)rowColumn["TABLE_NAME"];
			TableInfo_Sqlite exist = result.FirstOrDefault((TableInfo_Sqlite e) => e.TableName == tableName);
			if (exist == null)
			{
				exist = new TableInfo_Sqlite
				{
					TableName = tableName
				};
				result.Add(exist);
			}
			exist.ColumnInfos.Add(new ColumnInfo
			{
				COLUMN_NAME = (string)rowColumn["COLUMN_NAME"],
				IS_NULLABLE = ((string)rowColumn["IS_NULLABLE"] != "NO"),
				COLUMN_TYPE = (string)rowColumn["COLUMN_TYPE"],
				IsPrimaryKey = ((string)rowColumn["COLUMN_KEY"] == "PRI")
			});
		}
		foreach (TableInfo_Sqlite item in result)
		{
			foreach (DataRow rowData in _mySqlHelper.ExecuteDataTable("select * from " + item.TableName).Rows)
			{
				RowInfo rowInfo = new RowInfo();
				foreach (ColumnInfo columnInfo in item.ColumnInfos)
				{
					object rowValue = rowData[columnInfo.COLUMN_NAME];
					rowInfo.Add((rowValue == DBNull.Value) ? null : rowValue);
				}
				item.RowInfos.Add(rowInfo);
			}
		}
		return result;
	}
}
