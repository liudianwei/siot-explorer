using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using SYC.DataSetHelper;
using SYC.LogToFile;

namespace SYC.DBConnectionHelper;

public class InfluxDBHelper
{
	private static string server;

	private static string database;

	private static string user;

	private static string pwd;

	public InfluxDBHelper(string argServer, string argDatabase, string argUser, string argPwd)
	{
		server = "http://" + argServer + ":8086";
		database = argDatabase;
		user = argUser;
		pwd = argPwd;
	}

	public string QueryPoints(string sql)
	{
		string pathAndQuery = $"/query?db={database}&epoch=ms&q={sql}";
		return HttpHelperGet(server + pathAndQuery);
	}

	public List<Column> GetColumns(string sql)
	{
		try
		{
			List<Column> list = new List<Column>();
			DataTable dt = InfluxDataStrToDatatable(QueryPoints(sql));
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
	}

	public string QueryMeasurements(string dbName)
	{
		string sql = "show measurements";
		string pathAndQuery = $"/query?db={dbName}&epoch=ms&q={sql}";
		return HttpHelperGet(server + pathAndQuery);
	}

	public static string HttpHelperGet(string uri)
	{
		try
		{
			string result = string.Empty;
			HttpWebRequest wbRequest = (HttpWebRequest)WebRequest.Create(uri);
			if (!string.IsNullOrEmpty(user) && !string.IsNullOrEmpty(pwd))
			{
				wbRequest.Credentials = GetCredentialCache(uri, user, pwd);
				wbRequest.Headers.Add(user, pwd);
			}
			wbRequest.Method = "GET";
			HttpWebResponse wbResponse = (HttpWebResponse)wbRequest.GetResponse();
			using (Stream responseStream = wbResponse.GetResponseStream())
			{
				using StreamReader sReader = new StreamReader(responseStream);
				result = sReader.ReadToEnd();
			}
			wbResponse.Dispose();
			return result;
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	private static CredentialCache GetCredentialCache(string uri, string username, string password)
	{
		_ = $"{username}:{password}";
		return new CredentialCache { 
		{
			new Uri(uri),
			"Basic",
			new NetworkCredential(username, password)
		} };
	}

	public static DataTable InfluxDataStrToDatatable(string result)
	{
		try
		{
			DataTable dt = new DataTable();
			int start = result.IndexOf("\"columns\":[") + 11;
			int end = result.IndexOf("],\"values\":");
			if (start == -1)
			{
				return null;
			}
			if (end == -1)
			{
				return dt;
			}
			string[] str_ = result.Substring(start, end - start).Replace("\"", "").Split(',');
			string[] columnsName = new string[str_.Length];
			for (int i = 0; i < str_.Length; i++)
			{
				columnsName[i] = str_[i].Replace("\\u0026", "&");
				dt.Columns.Add(columnsName[i], Type.GetType("System.String"));
			}
			start = result.IndexOf("\"values\":[") + 10;
			end = result.IndexOf("]}]}]}");
			if (end == -1)
			{
				end = result.IndexOf(",\"partial\"");
			}
			str_ = result.Substring(start, end - start).Replace("\"", "").Split(new string[1] { "],[" }, StringSplitOptions.None);
			for (int j = 0; j < str_.Length; j++)
			{
				DataRow newRow = dt.NewRow();
				string[] str__ = str_[j].Replace("[", "").Replace("]", "").Split(',');
				for (int k = 0; k < str__.Length; k++)
				{
					newRow[columnsName[k]] = str__[k];
				}
				dt.Rows.Add(newRow);
			}
			return dt;
		}
		catch (Exception)
		{
			return null;
		}
	}
}
