using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using MySql.Data.MySqlClient;
using SYC.Common;
using SYC.LogToFile;

namespace SYC.MYSQl;

public class MySqlHelper
{
	private string connString;

	private string serverString;

	private string useridString;

	private string pwdString;

	private string databaseString;

	private string portString;

	public MySqlHelper(string argDatabase = "sys")
	{
		serverString = ConfigurationManagerHelper.Read("MySQLServer");
		useridString = ConfigurationManagerHelper.Read("MySQLUserID");
		pwdString = ConfigurationManagerHelper.Read("MySQLPassword");
		databaseString = argDatabase;
		portString = ConfigurationManagerHelper.Read("MySQLPort");
		connString = "server=" + serverString + ";user id=" + useridString + ";password=" + pwdString + ";database=" + databaseString + ";port=" + portString + ";persistsecurityinfo=true;charset=utf8mb4";
	}

	public MySqlHelper(string argServer, string argUserID, string argPWD, string argDatabase = "sys", string argPort = "3306")
	{
		serverString = argServer;
		useridString = argUserID;
		pwdString = argPWD;
		databaseString = argDatabase;
		portString = argPort;
		connString = string.Format("server={0};user id={2};password={3};persistsecurityinfo=true;port={4};database={1};charset=utf8mb4", argServer, argDatabase, argUserID, argPWD, argPort);
	}

	~MySqlHelper()
	{
	}

	public string GetConnectionString()
	{
		return connString;
	}

	public bool IsConnect()
	{
		try
		{
			using MySqlConnection connection = new MySqlConnection(connString);
			connection.Open();
			connection.Close();
			return true;
		}
		catch (Exception exception)
		{
			SYCLog.Error("连接数据库出错", exception);
		}
		return false;
	}

	public bool CreateDatabase(string argDatabase)
	{
		string tmp = connString;
		try
		{
			if (string.IsNullOrEmpty(argDatabase))
			{
				return false;
			}
			connString = string.Format("server={0};user id={2};password={3};persistsecurityinfo=true;port={4};database={1};charset=utf8mb4", serverString, "sys", useridString, pwdString, portString);
			string sql = $"Create Database If Not Exists `{argDatabase}` Character Set utf8mb4";
			if (ExecuteNonQuery(sql) > 0)
			{
				connString = tmp;
				return true;
			}
		}
		catch (Exception ex)
		{
			throw ex;
		}
		finally
		{
			connString = tmp;
		}
		return false;
	}

	public object ExecuteScalar(string commandText, CommandType commandType, MySqlParameter[] parameters)
	{
		object result = null;
		using MySqlConnection connection = new MySqlConnection(connString);
		using MySqlCommand command = new MySqlCommand(commandText, connection);
		command.CommandType = commandType;
		if (parameters != null)
		{
			foreach (MySqlParameter parameter in parameters)
			{
				command.Parameters.Add(parameter);
			}
		}
		connection.Open();
		return command.ExecuteScalar();
	}

	public DataTable ExecuteDataTable(string commandText, CommandType commandType, MySqlParameter[] parameters)
	{
		DataTable data = new DataTable();
		using (MySqlConnection connection = new MySqlConnection(connString))
		{
			using MySqlCommand command = new MySqlCommand(commandText, connection);
			command.CommandType = commandType;
			command.CommandTimeout = 0;
			if (parameters != null)
			{
				foreach (MySqlParameter parameter in parameters)
				{
					command.Parameters.Add(parameter);
				}
			}
			new MySqlDataAdapter(command)?.Fill(data);
		}
		return data;
	}

	public DataTable ExecuteDataTable(string commandText)
	{
		return ExecuteDataTable(commandText, CommandType.Text, null);
	}

	public DataTable ExecuteDataTable(string commandText, CommandType commandType)
	{
		return ExecuteDataTable(commandText, commandType, null);
	}

	public DataSet ExecuteDataSet(string commandText, CommandType commandType, MySqlParameter[] parameters)
	{
		DataSet data = new DataSet();
		using (MySqlConnection connection = new MySqlConnection(connString))
		{
			using MySqlCommand command = new MySqlCommand(commandText, connection);
			command.CommandType = commandType;
			command.CommandTimeout = 0;
			if (parameters != null)
			{
				foreach (MySqlParameter parameter in parameters)
				{
					command.Parameters.Add(parameter);
				}
			}
			new MySqlDataAdapter(command)?.Fill(data);
		}
		return data;
	}

	public DataSet ExecuteDataSet(string commandText)
	{
		return ExecuteDataSet(commandText, CommandType.Text, null);
	}

	public DataSet ExecuteDataSet(string commandText, CommandType commandType)
	{
		return ExecuteDataSet(commandText, commandType, null);
	}

	public int ExecuteNonQuery(string commandText, CommandType commandType, Dictionary<string, object> parametersDic)
	{
		MySqlParameter[] parameters = null;
		if (parametersDic != null && parametersDic.Count > 0)
		{
			parameters = new MySqlParameter[parametersDic.Count];
			int i = 0;
			foreach (KeyValuePair<string, object> item in parametersDic)
			{
				parameters[i++] = new MySqlParameter(item.Key, item.Value);
			}
		}
		return ExecuteNonQuery(commandText, commandType, parameters);
	}

	public int ExecuteNonQuery(string commandText, CommandType commandType, MySqlParameter[] parameters)
	{
		int count = 0;
		using MySqlConnection connection = new MySqlConnection(connString);
		using MySqlCommand command = new MySqlCommand(commandText, connection);
		command.CommandType = commandType;
		if (parameters != null)
		{
			foreach (MySqlParameter parameter in parameters)
			{
				command.Parameters.Add(parameter);
			}
		}
		connection.Open();
		return command.ExecuteNonQuery();
	}

	public int ExecuteNonQuery(string commandText, CommandType commandType, Dictionary<string, object> parametersDic, ref long newid)
	{
		MySqlParameter[] parameters = null;
		if (parametersDic != null && parametersDic.Count > 0)
		{
			parameters = new MySqlParameter[parametersDic.Count];
			int i = 0;
			foreach (KeyValuePair<string, object> item in parametersDic)
			{
				parameters[i++] = new MySqlParameter(item.Key, item.Value);
			}
		}
		return ExecuteNonQuery(commandText, commandType, parameters, ref newid);
	}

	public int ExecuteNonQuery(string commandText, CommandType commandType, MySqlParameter[] parameters, ref long newid)
	{
		int count = 0;
		using MySqlConnection connection = new MySqlConnection(connString);
		using MySqlCommand command = new MySqlCommand(commandText, connection);
		command.CommandType = commandType;
		if (parameters != null)
		{
			foreach (MySqlParameter parameter in parameters)
			{
				command.Parameters.Add(parameter);
			}
		}
		connection.Open();
		count = command.ExecuteNonQuery();
		newid = command.LastInsertedId;
		return count;
	}

	public int ExecuteNonQuery(string commandText)
	{
		return ExecuteNonQuery(commandText, CommandType.Text, new Dictionary<string, object>());
	}

	public int ExecuteNonQuery(string commandText, CommandType commandType)
	{
		return ExecuteNonQuery(commandText, commandType, new Dictionary<string, object>());
	}

	public DataRow GetDataRow(string sql)
	{
		try
		{
			using MySqlConnection conn = new MySqlConnection(connString);
			MySqlDataAdapter mySqlDataAdapter = new MySqlDataAdapter(sql, conn);
			DataTable dt = new DataTable();
			mySqlDataAdapter.Fill(dt);
			if (dt.Rows.Count > 0)
			{
				return dt.Rows[0];
			}
			return null;
		}
		catch (Exception)
		{
			throw;
		}
	}

	public void BeginAndCommitTransaction(string sql)
	{
		using MySqlConnection conn = new MySqlConnection(connString);
		conn.Open();
		using (DbTransaction trans = conn.BeginTransaction())
		{
			using (MySqlCommand command = new MySqlCommand(sql, conn))
			{
				command.ExecuteNonQuery();
			}
			trans.Commit();
		}
		conn.Close();
	}
}
