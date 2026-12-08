using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using MySql.Data.MySqlClient;

namespace DatabaseLib;

public static class DataHelper
{
	private static string m_ConnStr;

	private static string m_Path;

	private static string m_host;

	private static string m_type;

	private const string CFGPATH = "C:\\DataConfig\\host.cfg";

	private const string INIPATH = "C:\\DataConfig\\host.ini";

	private const string DATALOGSOURCE = "Data Operations";

	private const string DATALOGNAME = "Data Log";

	private const int STRINGMAX = 255;

	private static EventLog Log;

	private static IDataFactory _ins;

	public static IDataFactory Instance => _ins;

	public static string HostName => m_host;

	public static string ConnectString => m_ConnStr;

	public static string HdaPath => m_Path;

	static DataHelper()
	{
		m_ConnStr = "Data Source=.\\SQLEXPRESS;Initial Catalog=SCADA;Integrated Security=True";
		m_Path = "D:\\HDA";
		m_host = Environment.MachineName;
		m_type = "MSSQL";
		if (!EventLog.SourceExists("Data Operations"))
		{
			EventLog.CreateEventSource("Data Operations", "Data Log");
		}
		Log = new EventLog("Data Log");
		try
		{
			if (File.Exists("C:\\DataConfig\\host.ini"))
			{
				StringBuilder sb = new StringBuilder(255);
				WinAPI.GetPrivateProfileString("HOST", "SERVER", m_host, sb, 255, "C:\\DataConfig\\host.ini");
				m_host = sb.ToString();
				WinAPI.GetPrivateProfileString("DATABASE", "CONNSTRING", m_ConnStr, sb, 255, "C:\\DataConfig\\host.ini");
				m_ConnStr = sb.ToString();
				WinAPI.GetPrivateProfileString("DATABASE", "ARCHIVE", m_Path, sb, 255, "C:\\DataConfig\\host.ini");
				m_Path = sb.ToString();
				WinAPI.GetPrivateProfileString("DATABASE", "TYPE", m_type, sb, 255, "C:\\DataConfig\\host.ini");
				m_type = sb.ToString();
			}
			else if (File.Exists("C:\\DataConfig\\host.cfg"))
			{
				using StreamReader objReader = new StreamReader("C:\\DataConfig\\host.cfg");
				m_host = objReader.ReadLine();
				m_ConnStr = objReader.ReadLine();
				m_Path = objReader.ReadLine();
			}
			if (string.IsNullOrEmpty(m_host) || !IPAddress.TryParse(m_host, out var _))
			{
				m_host = Environment.MachineName;
			}
			string text = m_type.ToUpper();
			if (!(text == "MSSQL"))
			{
				if (text == "MYSQL")
				{
					_ins = new MysqlFactory();
				}
				else
				{
					_ins = new MssqlFactory();
				}
			}
			else
			{
				_ins = new MssqlFactory();
			}
		}
		catch (Exception e)
		{
			AddErrorLog(e);
		}
	}

	public static DbParameter CreateParam(string paramName, SqlDbType dbType, object objValue, int size = 0, ParameterDirection direction = ParameterDirection.Input)
	{
		return _ins.CreateParam(paramName, dbType, objValue, size, direction);
	}

	public static string DataTableToCsv(DataTable table)
	{
		StringBuilder sb = new StringBuilder();
		foreach (DataRow row in table.Rows)
		{
			for (int i = 0; i < table.Columns.Count; i++)
			{
				DataColumn colum = table.Columns[i];
				if (i != 0)
				{
					sb.Append(",");
				}
				string txt = ((row[colum] == null) ? "" : row[colum].ToString());
				if (colum.DataType == typeof(string) && txt.Contains(","))
				{
					sb.Append("\"" + txt.Replace("\"", "\"\"") + "\"");
				}
				else
				{
					sb.Append(txt);
				}
			}
			sb.AppendLine();
		}
		return sb.ToString();
	}

	public static string ReaderToCsv(IDataReader reader)
	{
		StringBuilder sb = new StringBuilder();
		int colcount = reader.FieldCount;
		while (reader.Read())
		{
			for (int i = 0; i < colcount; i++)
			{
				if (i != 0)
				{
					sb.Append(",");
				}
				string txt = ((reader[i] == null) ? "" : reader[i].ToString());
				if (txt.Contains(","))
				{
					sb.Append("\"" + txt.Replace("\"", "\"\"") + "\"");
				}
				else
				{
					sb.Append(txt);
				}
			}
			sb.AppendLine();
		}
		return sb.ToString();
	}

	public static void AddErrorLog(Exception e)
	{
		string err = "";
		for (Exception exp = e; exp != null; exp = exp.InnerException)
		{
			err += $"\n {exp.Message}";
		}
		err += $"\n {e.StackTrace}";
		Log.Source = "Data Operations";
		Log.WriteEntry(err, EventLogEntryType.Error);
	}

	public static string GetNullableString(this DbDataReader reader, int index)
	{
		if (reader is SqlDataReader dataReader)
		{
			SqlString svr = dataReader.GetSqlString(index);
			if (!svr.IsNull)
			{
				return svr.Value;
			}
			return null;
		}
		return reader.GetString(index);
	}

	public static DateTime? GetNullableTime(this DbDataReader reader, int index)
	{
		if (!(reader is SqlDataReader dataReader))
		{
			return reader.GetDateTime(index);
		}
		SqlDateTime svr = dataReader.GetSqlDateTime(index);
		if (!svr.IsNull)
		{
			return svr.Value;
		}
		return null;
	}

	public static int GetTimeTick(this DbDataReader reader, int index)
	{
		if (reader is SqlDataReader dataReader)
		{
			return dataReader.GetSqlDateTime(index).TimeTicks;
		}
		TimeSpan value = reader.GetDateTime(index).Subtract(new DateTime(1900, 1, 1));
		long num2 = value.Ticks - value.Days * 864000000000L;
		if (num2 < 0)
		{
			num2 += 864000000000L;
		}
		int num3 = (int)((double)num2 / 10000.0 * 0.3 + 0.5);
		if (num3 > 25919999)
		{
			num3 = 0;
		}
		return num3;
	}

	public static object GetSqlValue(this DbDataReader reader, int index)
	{
		if (reader is SqlDataReader dataReader)
		{
			return dataReader.GetSqlValue(index);
		}
		if (reader is MySqlDataReader mq)
		{
			return mq.GetValue(index);
		}
		return "";
	}
}
