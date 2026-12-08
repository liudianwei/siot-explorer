using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using SYC.DataSetHelper;
using SYC.LogToFile;

namespace SYC.DBConnectionHelper;

public class MySqlHelper : SqlHelper<MySqlConnection>
{
	protected readonly string connectStr;

	private string server;

	private string database;

	private string userId;

	private string pwd;

	public MySqlHelper(string argServer, string argDatabase, string argUserID, string argPwd, string argPort = "3306")
	{
		server = argServer;
		database = argDatabase;
		userId = argServer;
		pwd = argPwd;
		connectStr = string.Format("server={0};user id={2};password={3};persistsecurityinfo=true;port={4};database={1};charset=utf8mb4", argServer, argDatabase, argUserID, argPwd, argPort);
	}

	protected override MySqlConnection GetConnection(string connectStr)
	{
		return GetConnection();
	}

	protected virtual MySqlConnection GetConnection()
	{
		return new MySqlConnection(connectStr);
	}

	protected virtual void EnsureConnectionOpen(MySqlConnection conn)
	{
		if (conn.State != ConnectionState.Open)
		{
			conn.Open();
		}
	}

	protected override void ResetConnection(MySqlConnection conn)
	{
		conn.Close();
		conn.Dispose();
	}

	public bool IsConnect()
	{
		MySqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			return conn.Ping();
		}
		catch (Exception exception)
		{
			SYCLog.Error("连接数据库出错", exception);
			return false;
		}
		finally
		{
			ResetConnection(conn);
		}
	}

	public List<string> GetDataBaseList()
	{
		MySqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			List<string> list = new List<string>();
			MySqlDataReader reader = new MySqlCommand("show databases;")
			{
				Connection = conn
			}.ExecuteReader();
			if (reader.HasRows)
			{
				while (reader.Read())
				{
					list.Add(reader["Database"].ToString());
				}
			}
			ResetConnection(conn);
			return list;
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取数据源下的所有数据库出错", exception);
			return null;
		}
		finally
		{
			ResetConnection(conn);
		}
	}

	public List<string> GetDataTableList()
	{
		MySqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			List<string> list = new List<string>();
			MySqlDataReader reader = new MySqlCommand($"select table_name from information_schema.tables where table_schema='{database}'; ")
			{
				Connection = conn
			}.ExecuteReader();
			if (reader.HasRows)
			{
				while (reader.Read())
				{
					list.Add(reader.GetString(0));
				}
			}
			return list;
		}
		catch (Exception exception)
		{
			SYCLog.Error("获取数据库下的所有表出错", exception);
			return null;
		}
		finally
		{
			ResetConnection(conn);
		}
	}

	public DataTable GetQueryData(string sql)
	{
		MySqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			using MySqlDataAdapter ada = new MySqlDataAdapter(sql, conn);
			DataSet ds = new DataSet();
			ada.Fill(ds);
			DataTable temp = ds.Tables[0];
			DataTable dataTable = new DataTable();
			List<int> dtCols = new List<int>();
			List<int> otherCols = new List<int>();
			for (int i = 0; i < temp.Columns.Count; i++)
			{
				DataColumn dColumn = new DataColumn();
				if (temp.Columns[i].DataType == typeof(DateTime))
				{
					dColumn.DataType = typeof(string);
					dColumn.ColumnName = temp.Columns[i].ColumnName;
					dtCols.Add(i);
				}
				else
				{
					dColumn.DataType = temp.Columns[i].DataType;
					dColumn.ColumnName = temp.Columns[i].ColumnName;
					otherCols.Add(i);
				}
				dataTable.Columns.Add(dColumn);
			}
			for (int j = 0; j < temp.Rows.Count; j++)
			{
				DataRow row = dataTable.NewRow();
				foreach (int index in otherCols)
				{
					row[index] = temp.Rows[j][index];
				}
				foreach (int index2 in dtCols)
				{
					if (temp.Rows[j][index2] != null)
					{
						if (DateTime.TryParse(temp.Rows[j][index2].ToString(), out var time))
						{
							row[index2] = time.ToString("yyyy-MM-dd HH:mm:ss");
						}
						else
						{
							row[index2] = "";
						}
					}
					else
					{
						row[index2] = "";
					}
				}
				dataTable.Rows.Add(row);
			}
			return dataTable;
		}
		catch (Exception exception)
		{
			SYCLog.Error("通过sql命令查询数据表出错", exception);
			return new DataTable();
		}
		finally
		{
			ResetConnection(conn);
		}
	}

	public List<Column> GetColumns(string sql)
	{
		MySqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			List<Column> list = new List<Column>();
			using MySqlDataAdapter ada = new MySqlDataAdapter(sql, conn);
			DataSet ds = new DataSet();
			ada.Fill(ds);
			DataTable dt = ds.Tables[0];
			if (dt.Columns.Count > 0)
			{
				for (int i = 0; i < dt.Columns.Count; i++)
				{
					Column column = new Column
					{
						Name = dt.Columns[i].ColumnName,
						DataType = dt.Columns[i].DataType.ToString()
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
		finally
		{
			ResetConnection(conn);
		}
	}

	public string CheckSql(string sql)
	{
		MySqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			using MySqlCommand cmd = new MySqlCommand();
			cmd.Connection = conn;
			cmd.CommandText = sql;
			try
			{
				cmd.CommandText = sql;
				cmd.ExecuteNonQuery();
				return null;
			}
			catch (MySqlException ex)
			{
				return ex.Message;
			}
		}
		finally
		{
			ResetConnection(conn);
		}
	}

	public override void Dispose()
	{
	}
}
