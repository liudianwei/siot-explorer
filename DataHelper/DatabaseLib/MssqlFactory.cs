using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;

namespace DatabaseLib;

public class MssqlFactory : IDataFactory
{
	public void CallException(string message)
	{
		DataHelper.AddErrorLog(new Exception(message));
	}

	public bool ConnectionTest()
	{
		using (SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString))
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

	public DbParameter CreateParam(string paramName, SqlDbType dbType, object objValue, int size = 0, ParameterDirection direction = ParameterDirection.Input)
	{
		SqlParameter parameter = new SqlParameter(paramName, dbType);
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
		using (SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString))
		{
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
				SqlCommand cmd = new SqlCommand(SQL, m_Conn);
				sqlDataAdapter.SelectCommand = cmd;
				sqlDataAdapter.Fill(ds);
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
		using (SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString))
		{
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
				SqlCommand cmd = new SqlCommand(SQL, m_Conn);
				sqlDataAdapter.SelectCommand = cmd;
				sqlDataAdapter.Fill(ds, TableName);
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
		using (SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString))
		{
			try
			{
				for (int i = 0; i < SQLs.Length; i++)
				{
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
					SqlCommand cmd = new SqlCommand(SQLs[i], m_Conn);
					sqlDataAdapter.SelectCommand = cmd;
					sqlDataAdapter.Fill(ds, TableNames[i]);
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
		using (SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString))
		{
			try
			{
				SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
				SqlCommand cmd = new SqlCommand(SQL, m_Conn);
				sqlDataAdapter.SelectCommand = cmd;
				sqlDataAdapter.Fill(dt);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		SqlTransaction sqlT = null;
		try
		{
			using SqlCommand cmd = new SqlCommand(SQL, m_Conn);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		SqlTransaction sqlT = null;
		SqlCommand cmd = new SqlCommand();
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		SqlTransaction sqlT = null;
		SqlCommand cmd = new SqlCommand();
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
			SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			SqlCommand cmd = new SqlCommand(SQL, m_Conn);
			sqlDataAdapter.SelectCommand = cmd;
			sqlDataAdapter.Fill(ds, TableName);
		}
		catch (Exception ex)
		{
			CallException(SQL + "        " + ex.Message);
		}
	}

	public DbDataReader ExecuteReader(string sSQL)
	{
		SqlConnection connection = new SqlConnection(DataHelper.ConnectString);
		SqlCommand sqlCommand = new SqlCommand(sSQL, connection);
		if (connection.State == ConnectionState.Closed)
		{
			connection.Open();
		}
		return sqlCommand.ExecuteReader(CommandBehavior.CloseConnection);
	}

	public DbDataReader ExecuteProcedureReader(string sSQL, params DbParameter[] ParaName)
	{
		SqlConnection connection = new SqlConnection(DataHelper.ConnectString);
		SqlCommand command = new SqlCommand(sSQL, connection);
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
		SqlTransaction sqlT = null;
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		SqlCommand cmd = new SqlCommand(sSQL, m_Conn);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		try
		{
			SqlCommand cmd = new SqlCommand(ProName, m_Conn)
			{
				CommandType = CommandType.StoredProcedure
			};
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			SqlParameter param = new SqlParameter();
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		try
		{
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			SqlCommand sqlCommand = new SqlCommand(ProName, m_Conn);
			sqlCommand.CommandType = CommandType.StoredProcedure;
			sqlCommand.ExecuteNonQuery();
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		DataSet ds = new DataSet();
		try
		{
			SqlCommand cmd = new SqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			SqlParameter param = new SqlParameter
			{
				Direction = ParameterDirection.ReturnValue
			};
			cmd.Parameters.Add(param);
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = cmd;
			sqlDataAdapter.Fill(ds);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		DataSet ds = new DataSet();
		try
		{
			SqlCommand cmd = new SqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = cmd;
			sqlDataAdapter.Fill(ds);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		DataTable ds = new DataTable();
		try
		{
			SqlCommand cmd = new SqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = cmd;
			sqlDataAdapter.Fill(ds);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		DataTable ds = new DataTable();
		try
		{
			SqlCommand cmd = new SqlCommand(ProName, m_Conn);
			cmd.CommandType = CommandType.StoredProcedure;
			if (ParaName != null)
			{
				cmd.Parameters.AddRange(ParaName);
			}
			SqlParameter param = new SqlParameter
			{
				Direction = ParameterDirection.ReturnValue
			};
			cmd.Parameters.Add(param);
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = cmd;
			sqlDataAdapter.Fill(ds);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		try
		{
			SqlCommand cmd = new SqlCommand(ProName, m_Conn);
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
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = cmd;
			sqlDataAdapter.Fill(table);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		try
		{
			SqlCommand cmd = new SqlCommand(ProName, m_Conn);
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
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter();
			sqlDataAdapter.SelectCommand = cmd;
			sqlDataAdapter.Fill(table);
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
		using SqlConnection m_Conn = new SqlConnection(DataHelper.ConnectString);
		SqlTransaction sqlT = null;
		try
		{
			if (m_Conn.State == ConnectionState.Closed)
			{
				m_Conn.Open();
			}
			sqlT = m_Conn.BeginTransaction();
			if (!string.IsNullOrEmpty(command))
			{
				SqlCommand sqlCommand = new SqlCommand(command, m_Conn);
				sqlCommand.Transaction = sqlT;
				sqlCommand.ExecuteNonQuery();
			}
			SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(m_Conn, options, sqlT);
			sqlBulkCopy.DestinationTableName = tableName;
			sqlBulkCopy.BulkCopyTimeout = 100000;
			sqlBulkCopy.WriteToServer(reader);
			sqlT.Commit();
			m_Conn.Close();
			return true;
		}
		catch (Exception ex)
		{
			sqlT?.Rollback();
			m_Conn.Close();
			CallException(ex.Message);
			return false;
		}
	}
}
