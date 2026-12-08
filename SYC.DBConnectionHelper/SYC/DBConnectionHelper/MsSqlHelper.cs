using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using SYC.DataSetHelper;
using SYC.LogToFile;

namespace SYC.DBConnectionHelper;

public class MsSqlHelper : SqlHelper<SqlConnection>
{
	protected readonly string connectStr;

	private string server;

	private string database;

	private string userId;

	private string pwd;

	public MsSqlHelper(string argServer, string argDatabase, string argUserID, string argPwd)
	{
		server = argServer;
		database = argDatabase;
		userId = argServer;
		pwd = argPwd;
		connectStr = $"Data Source={argServer};Initial Catalog={argDatabase};Persist Security Info=True;User Id={argUserID};Password={argPwd};Max Pool Size=512;Connect Timeout=1";
	}

	public virtual bool IsConnect()
	{
		bool success = false;
		SqlConnection connection = GetConnection();
		try
		{
			if (connection.State == ConnectionState.Open)
			{
				return true;
			}
			Task connectTask = Task.Run(() =>
			{
				try
				{
					EnsureConnectionOpen(connection);
					success = connection.State == ConnectionState.Open;
				}
				catch (Exception)
				{
				}
			});
			Task waitTask = Task.Delay(10000);
			if (Task.WhenAny(connectTask, waitTask).GetAwaiter().GetResult() == waitTask)
			{
				return false;
			}
			return success;
		}
		finally
		{
			ResetConnection(connection);
		}
	}

	public List<string> GetDataBaseList()
	{
		SqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			List<string> list = new List<string>();
			SqlDataReader reader = new SqlCommand("select name from master.dbo.SysDatabases")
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
		SqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			List<string> list = new List<string>();
			SqlDataReader reader = new SqlCommand("select name from sysobjects where xtype='u'")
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
		SqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			using SqlDataAdapter ada = new SqlDataAdapter(sql, conn);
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
		SqlConnection conn = GetConnection();
		try
		{
			List<Column> list = new List<Column>();
			string sqlUpper = sql.ToUpper();
			_ = sqlUpper.Split(new string[1] { "FROM" }, StringSplitOptions.None)[1];
			sqlUpper.Trim().Split(new string[1] { " " }, StringSplitOptions.None);
			EnsureConnectionOpen(conn);
			using SqlDataAdapter ada = new SqlDataAdapter(sql, conn);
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
		SqlConnection conn = GetConnection();
		try
		{
			EnsureConnectionOpen(conn);
			using SqlCommand cmd = new SqlCommand();
			cmd.Connection = conn;
			cmd.CommandText = sql;
			try
			{
				cmd.CommandText = sql;
				cmd.ExecuteNonQuery();
				return null;
			}
			catch (SqlException ex)
			{
				return ex.Message;
			}
		}
		finally
		{
			ResetConnection(conn);
		}
	}

	protected override SqlConnection GetConnection(string connectStr)
	{
		return new SqlConnection(connectStr);
	}

	protected virtual SqlConnection GetConnection()
	{
		return GetConnection(connectStr);
	}

	protected virtual void EnsureConnectionOpen(SqlConnection conn)
	{
		if (conn.State != ConnectionState.Open)
		{
			conn.Open();
		}
	}

	protected override void ResetConnection(SqlConnection conn)
	{
		conn.Dispose();
	}

	public override void Dispose()
	{
	}
}
