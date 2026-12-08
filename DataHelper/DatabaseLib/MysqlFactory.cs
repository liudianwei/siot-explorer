using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.IO;
using MySql.Data.MySqlClient;

namespace DatabaseLib;

public class MysqlFactory : IDataFactory
{
	public void CallException(string message)
	{
		DataHelper.AddErrorLog(new Exception(message));
	}

	public bool ConnectionTest()
	{
		using (MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString))
		{
			try
			{
				m_Conn.Open();
				if (m_Conn.State == ConnectionState.Open)
				{
					return true;
				}
			}
			catch (Exception ex)
			{
				CallException(ex.Message);
			}
		}
		return false;
	}

	public MySqlDbType ConvertType(SqlDbType dbType)
	{
		switch (dbType)
		{
		case SqlDbType.BigInt:
			return MySqlDbType.Int64;
		case SqlDbType.Binary:
			return MySqlDbType.Binary;
		case SqlDbType.Bit:
			return MySqlDbType.Bit;
		case SqlDbType.Date:
			return MySqlDbType.Date;
		case SqlDbType.DateTime:
		case SqlDbType.SmallDateTime:
		case SqlDbType.DateTime2:
			return MySqlDbType.DateTime;
		case SqlDbType.DateTimeOffset:
			return MySqlDbType.Time;
		case SqlDbType.Decimal:
			return MySqlDbType.Decimal;
		case SqlDbType.Float:
			return MySqlDbType.Double;
		case SqlDbType.Image:
			return MySqlDbType.Binary;
		case SqlDbType.Int:
			return MySqlDbType.Int32;
		case SqlDbType.Money:
			return MySqlDbType.Float;
		case SqlDbType.NText:
		case SqlDbType.Text:
			return MySqlDbType.Text;
		case SqlDbType.Real:
			return MySqlDbType.Float;
		case SqlDbType.SmallInt:
			return MySqlDbType.Int16;
		case SqlDbType.Structured:
			return MySqlDbType.Set;
		case SqlDbType.Time:
			return MySqlDbType.Time;
		case SqlDbType.Timestamp:
			return MySqlDbType.Timestamp;
		case SqlDbType.TinyInt:
			return MySqlDbType.Byte;
		case SqlDbType.VarBinary:
			return MySqlDbType.VarBinary;
		case SqlDbType.Char:
		case SqlDbType.NVarChar:
		case SqlDbType.VarChar:
			return MySqlDbType.VarChar;
		default:
			return MySqlDbType.VarChar;
		}
	}

	public DbParameter CreateParam(string paramName, SqlDbType dbType, object objValue, int size = 0, ParameterDirection direction = ParameterDirection.Input)
	{
		if (string.IsNullOrEmpty(paramName))
		{
			return null;
		}
		if (paramName[0] == '@')
		{
			paramName = "p" + paramName.TrimStart('@');
		}
		MySqlParameter parameter = new MySqlParameter(paramName, ConvertType(dbType));
		if (size > 0)
		{
			parameter.Size = size;
		}
		if (objValue == null)
		{
			if (direction == ParameterDirection.Output)
			{
				parameter.Direction = direction;
				return parameter;
			}
			parameter.IsNullable = true;
			parameter.Value = DBNull.Value;
			return parameter;
		}
		parameter.Value = objValue;
		return parameter;
	}

	public DataSet ExecuteDataset(string SQL)
	{
		DataSet ds = new DataSet();
		using (MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString))
		{
			try
			{
				MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
				MySqlCommand cmd = new MySqlCommand(SQL, m_Conn);
				mySqlDataAdapter.SelectCommand = cmd;
				mySqlDataAdapter.Fill(ds);
			}
			catch (Exception ex)
			{
				CallException(SQL + "        " + ex.Message);
			}
		}
		return ds;
	}

	public DataSet ExecuteDataset(string SQL, string TableName)
	{
		DataSet ds = new DataSet();
		using (MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString))
		{
			try
			{
				MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
				MySqlCommand cmd = new MySqlCommand(SQL, m_Conn);
				mySqlDataAdapter.SelectCommand = cmd;
				mySqlDataAdapter.Fill(ds, TableName);
			}
			catch (Exception ex)
			{
				CallException(SQL + "        " + ex.Message);
			}
		}
		return ds;
	}

	public DataSet ExecuteDataset(string[] SQLs, string[] TableNames)
	{
		DataSet ds = new DataSet();
		using (MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString))
		{
			try
			{
				for (int i = 0; i < SQLs.Length; i++)
				{
					MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
					MySqlCommand cmd = new MySqlCommand(SQLs[i], m_Conn);
					mySqlDataAdapter.SelectCommand = cmd;
					mySqlDataAdapter.Fill(ds, TableNames[i]);
				}
			}
			catch (Exception ex)
			{
				CallException(SQLs?.ToString() + "        " + ex.Message);
			}
		}
		return ds;
	}

	public DataTable ExecuteDataTable(string SQL)
	{
		DataTable dt = new DataTable();
		using (MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString))
		{
			try
			{
				MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
				MySqlCommand cmd = new MySqlCommand(SQL, m_Conn);
				mySqlDataAdapter.SelectCommand = cmd;
				mySqlDataAdapter.Fill(dt);
			}
			catch (Exception ex)
			{
				CallException(SQL + "        " + ex.Message);
			}
		}
		return dt;
	}

	public int ExecuteNonQuery(string SQL)
	{
		int res = -1;
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		MySqlTransaction sqlT = null;
		new MySqlBulkLoader(m_Conn);
		try
		{
			using MySqlCommand cmd = new MySqlCommand(SQL, m_Conn);
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			cmd.Connection = m_Conn;
			sqlT = (cmd.Transaction = m_Conn.BeginTransaction());
			res = cmd.ExecuteNonQuery();
			sqlT.Commit();
		}
		catch (Exception ex)
		{
			sqlT?.Rollback();
			CallException(SQL + "   " + ex.Message);
			return -1;
		}
		return res;
	}

	public int ExecuteNonQuery(string[] SQLs)
	{
		int res = -1;
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		MySqlTransaction sqlT = null;
		MySqlCommand cmd = new MySqlCommand();
		try
		{
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			cmd.Connection = m_Conn;
			sqlT = (cmd.Transaction = m_Conn.BeginTransaction());
			for (int i = 0; i < SQLs.Length; i++)
			{
				cmd.CommandText = SQLs[i];
				res = cmd.ExecuteNonQuery();
			}
			sqlT.Commit();
		}
		catch (Exception ex)
		{
			sqlT?.Rollback();
			CallException(SQLs?.ToString() + "        " + ex.Message);
			res = -1;
		}
		return res;
	}

	public int ExecuteNonQuery(string[] SQLs, object[][] Pars)
	{
		int res = -1;
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		MySqlTransaction sqlT = null;
		MySqlCommand cmd = new MySqlCommand();
		try
		{
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			cmd.Connection = m_Conn;
			sqlT = (cmd.Transaction = m_Conn.BeginTransaction());
			for (int i = 0; i < SQLs.Length; i++)
			{
				cmd.CommandText = SQLs[i];
				cmd.Parameters.Clear();
				for (int j = 0; j < Pars[i].Length; j++)
				{
					cmd.Parameters.AddWithValue("@p" + j, Pars[i][j]);
				}
				res = cmd.ExecuteNonQuery();
			}
			sqlT.Commit();
		}
		catch (Exception ex)
		{
			sqlT?.Rollback();
			CallException(SQLs?.ToString() + "        " + ex.Message);
			res = -1;
		}
		return res;
	}

	public void FillDataSet(ref DataSet ds, string SQL, string TableName)
	{
		try
		{
			MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
			MySqlCommand cmd = new MySqlCommand(SQL, m_Conn);
			mySqlDataAdapter.SelectCommand = cmd;
			mySqlDataAdapter.Fill(ds, TableName);
		}
		catch (Exception ex)
		{
			CallException(SQL + "        " + ex.Message);
		}
	}

	public DbDataReader ExecuteReader(string sSQL)
	{
		MySqlConnection connection = new MySqlConnection(DataHelper.ConnectString);
		MySqlCommand mySqlCommand = new MySqlCommand(sSQL, connection);
		if (connection.State == ConnectionState.Closed)
		{
			connection.Open();
		}
		return mySqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
	}

	public DbDataReader ExecuteProcedureReader(string sSQL, params DbParameter[] ParaName)
	{
		MySqlConnection connection = new MySqlConnection(DataHelper.ConnectString);
		MySqlCommand command = new MySqlCommand(sSQL, connection);
		command.CommandType = CommandType.StoredProcedure;
		if (ParaName != null)
		{
			command.Parameters.AddRange(ParaName);
		}
		try
		{
			if (connection.State == ConnectionState.Closed)
			{
				connection.Open();
			}
			return command.ExecuteReader(CommandBehavior.CloseConnection);
		}
		catch (Exception ex)
		{
			CallException(sSQL + "        " + ex.Message);
			return null;
		}
	}

	public object ExecuteScalar(string sSQL)
	{
		MySqlTransaction sqlT = null;
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		MySqlCommand cmd = new MySqlCommand(sSQL, m_Conn);
		try
		{
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			sqlT = (cmd.Transaction = m_Conn.BeginTransaction());
			object res = cmd.ExecuteScalar();
			sqlT.Commit();
			if (res == DBNull.Value)
			{
				res = null;
			}
			return res;
		}
		catch (Exception ex)
		{
			sqlT?.Rollback();
			CallException(sSQL + "        " + ex.Message);
			return null;
		}
	}

	public int ExecuteStoredProcedure(string ProName, params DbParameter[] ParaName)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		try
		{
			MySqlCommand cmd = new MySqlCommand(ProName, m_Conn)
			{
				CommandType = CommandType.StoredProcedure
			};
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			MySqlParameter param = new MySqlParameter();
			cmd.Parameters.Add(param);
			param.Direction = ParameterDirection.ReturnValue;
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			cmd.ExecuteNonQuery();
			return (int)param.Value;
		}
		catch (Exception ex)
		{
			CallException(ProName + "        " + ex.Message);
			return -1;
		}
	}

	public bool ExecuteStoredProcedure(string ProName)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		try
		{
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			MySqlCommand mySqlCommand = new MySqlCommand(ProName, m_Conn);
			mySqlCommand.CommandType = CommandType.StoredProcedure;
			mySqlCommand.ExecuteNonQuery();
			return true;
		}
		catch (Exception ex)
		{
			CallException(ProName + "        " + ex.Message);
			return false;
		}
	}

	public DataSet ExecuteDataSetProcedure(string ProName, ref int returnValue, params DbParameter[] ParaName)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		DataSet ds = new DataSet();
		try
		{
			MySqlCommand cmd = new MySqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			MySqlParameter param = new MySqlParameter
			{
				Direction = ParameterDirection.ReturnValue
			};
			cmd.Parameters.Add(param);
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
			mySqlDataAdapter.SelectCommand = cmd;
			mySqlDataAdapter.Fill(ds);
			returnValue = (int)param.Value;
			return ds;
		}
		catch (Exception ex)
		{
			CallException(ProName + "        " + ex.Message);
			return null;
		}
	}

	public DataSet ExecuteDataSetProcedure(string ProName, params DbParameter[] ParaName)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		DataSet ds = new DataSet();
		try
		{
			MySqlCommand cmd = new MySqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
			mySqlDataAdapter.SelectCommand = cmd;
			mySqlDataAdapter.Fill(ds);
			return ds;
		}
		catch (Exception ex)
		{
			CallException(ProName + "        " + ex.Message);
			return null;
		}
	}

	public DataTable ExecuteDataTableProcedure(string ProName, params DbParameter[] ParaName)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		DataTable ds = new DataTable();
		try
		{
			MySqlCommand cmd = new MySqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
			mySqlDataAdapter.SelectCommand = cmd;
			mySqlDataAdapter.Fill(ds);
			return ds;
		}
		catch (Exception ex)
		{
			CallException(ProName + "        " + ex.Message);
			return null;
		}
	}

	public DataTable ExecuteDataTableProcedure(string ProName, ref int returnValue, DbParameter[] ParaName)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		DataTable ds = new DataTable();
		try
		{
			MySqlCommand cmd = new MySqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			MySqlParameter param = new MySqlParameter
			{
				Direction = ParameterDirection.ReturnValue
			};
			cmd.Parameters.Add(param);
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
			mySqlDataAdapter.SelectCommand = cmd;
			mySqlDataAdapter.Fill(ds);
			returnValue = (int)param.Value;
			return ds;
		}
		catch (Exception ex)
		{
			CallException(ProName + "        " + ex.Message);
			return null;
		}
	}

	public DataRow ExecuteDataRowProcedure(string ProName, params DbParameter[] ParaName)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		try
		{
			MySqlCommand cmd = new MySqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			DataTable table = new DataTable();
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
			mySqlDataAdapter.SelectCommand = cmd;
			mySqlDataAdapter.Fill(table);
			if (table.Rows.Count > 0)
			{
				return table.Rows[0];
			}
			return table.NewRow();
		}
		catch (Exception ex)
		{
			CallException(ProName + "        " + ex.Message);
			return null;
		}
	}

	public DataRowView ExecuteDataRowViewProcedure(string ProName, params DbParameter[] ParaName)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		try
		{
			MySqlCommand cmd = new MySqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			DataTable table = new DataTable();
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter();
			mySqlDataAdapter.SelectCommand = cmd;
			mySqlDataAdapter.Fill(table);
			if (table.Rows.Count > 0)
			{
				return table.DefaultView[0];
			}
			return table.DefaultView.AddNew();
		}
		catch (Exception ex)
		{
			CallException(ProName + "        " + ex.Message);
			return null;
		}
	}

	public bool BulkCopy(IDataReader reader, string tableName, string command = null, SqlBulkCopyOptions options = SqlBulkCopyOptions.Default)
	{
		using MySqlConnection m_Conn = new MySqlConnection(DataHelper.ConnectString);
		MySqlTransaction sqlT = null;
		try
		{
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			sqlT = m_Conn.BeginTransaction();
			if (!string.IsNullOrEmpty(command))
			{
				MySqlCommand mySqlCommand = new MySqlCommand(command, m_Conn);
				mySqlCommand.Transaction = sqlT;
				mySqlCommand.ExecuteNonQuery();
			}
			string tmpPath = Path.GetTempFileName();
			string csv = DataHelper.ReaderToCsv(reader);
			File.WriteAllText(tmpPath, csv);
			MySqlBulkLoader mySqlBulkLoader = new MySqlBulkLoader(m_Conn);
			mySqlBulkLoader.FieldTerminator = ",";
			mySqlBulkLoader.FieldQuotationCharacter = '"';
			mySqlBulkLoader.EscapeCharacter = '"';
			mySqlBulkLoader.LineTerminator = "\r\n";
			mySqlBulkLoader.FileName = tmpPath;
			mySqlBulkLoader.NumberOfLinesToSkip = 0;
			mySqlBulkLoader.TableName = tableName;
			mySqlBulkLoader.Load();
			sqlT.Commit();
			m_Conn.Close();
			File.Delete(tmpPath);
			return true;
		}
		catch (Exception e)
		{
			sqlT?.Rollback();
			m_Conn.Close();
			DataHelper.AddErrorLog(e);
			return false;
		}
	}
}
