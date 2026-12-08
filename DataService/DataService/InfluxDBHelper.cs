using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using SYC.Common;
using SYC.LogToFile;

namespace DataService;

public class InfluxDBHelper
{
	private static string _baseAddress;

	private static string _username;

	private static string _password;

	private static string _database;

	private static string _list;

	public static string influxd_server_path = "influxdb-1.7.10-1\\influxd.exe";

	public static string influxd_config_path = "influxdb-1.7.10-1\\influxdb.conf";

	public string BaseAddress => _baseAddress;

	public string Username => _username;

	public string password => _password;

	public string Database => _database;

	public string List => _list;

	public InfluxDBHelper()
	{
		_baseAddress = "http://127.0.0.1:8086";
		_username = "root";
		_password = "123";
		_list = ConfigurationManagerHelper.Read("influx_tbname");
		_database = new IniFile(ConfigurationManagerHelper.Read("ProjectPath") + "\\scms.ini").IniReadValue("scms", "guid");
		Common_Class.influxdb = this;
	}

	public static bool OpenInfluxdb()
	{
		bool result = false;
		string Path = AppDomain.CurrentDomain.BaseDirectory + influxd_server_path;
		string configPath = AppDomain.CurrentDomain.BaseDirectory + influxd_config_path;
		try
		{
			if (Process.Start(new ProcessStartInfo("\"" + Path + "\"")
			{
				WindowStyle = ProcessWindowStyle.Hidden,
				Arguments = string.Format("-config {0}", "\"" + configPath + "\"")
			}) == null)
			{
				throw new Exception("初始化实时数据库出错！应用路径" + Path);
			}
			int count = 0;
			while (true)
			{
				if (Process.GetProcessesByName("influxd").Length != 0)
				{
					result = true;
					break;
				}
				count++;
				if (count < 5)
				{
					Thread.Sleep(1000);
					continue;
				}
				break;
			}
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
		}
		return result;
	}

	public string QueryPoints(string database, string sql)
	{
		string pathAndQuery = $"/query?db={database}&epoch=ms&q={sql}";
		return HttpHelperGet(_baseAddress + pathAndQuery);
	}

	public string QueryDataBase()
	{
		string sql = "show databases";
		string pathAndQuery = $"/query?&epoch=ms&q={sql}";
		return HttpHelperGet(_baseAddress + pathAndQuery);
	}

	public string QueryMeasurements(string dbName)
	{
		string sql = "show measurements";
		string pathAndQuery = $"/query?db={dbName}&epoch=ms&q={sql}";
		return HttpHelperGet(_baseAddress + pathAndQuery);
	}

	public string QueryUsers()
	{
		string sql = "show users";
		string pathAndQuery = $"/query?q={sql}&u=admin";
		return HttpHelperGet(_baseAddress + pathAndQuery);
	}

	public string InsertPoints(string paramStr, string database)
	{
		string pathAndQuery = $"/write?db={database}";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string DataBaseOperating(string paramStr)
	{
		string pathAndQuery = "/query?&epoch=ms&";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string DropMeasureMent(string database, string table)
	{
		string paramStr = "q=drop measurement \"" + table + "\"";
		string pathAndQuery = $"/query?db={database}&epoch=ms&";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string UserOperate(string sql)
	{
		string paramStr = "q=" + sql;
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string DropUser(string user)
	{
		string sql = "drop user " + user;
		string paramStr = "q=" + sql;
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string ModifyIsAdmin(string user, bool privilege)
	{
		string paramStr = ((!privilege) ? $"q=revoke all privileges from {user}" : $"q=grant all privileges to {user}");
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string ModifyPassword(string user, string password)
	{
		string paramStr = $"q=set password for {user}='{password}'";
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string GetRetentionPolicies(string database)
	{
		string paramStr = $"q=show retention policies on {database}";
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string GetUsersPrivileges(string user)
	{
		string paramStr = $"q=show grants for {user}";
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string GrantPrivilege(string user, string database, string privilege)
	{
		string paramStr = $"q=grant {privilege} on {database} to {user}";
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string RevokePrivilege(string user, string database, string privilege)
	{
		string paramStr = $"q=revoke {privilege} on {database} from {user}";
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string DeleteRP(string database, string rp)
	{
		string paramStr = $"q=drop retention policy {rp} on {database}";
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string AddAndModifyRP(string sql)
	{
		string paramStr = "q=" + sql;
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string QueryCQS()
	{
		string paramStr = "q=show continuous queries";
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string DropCQ(string name, string database)
	{
		string paramStr = "q=" + $"drop continuous query {name} on {database}";
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public string CreateCQ(string sql)
	{
		string paramStr = "q=" + sql;
		string pathAndQuery = $"/query?";
		return HttpHelperPost(_baseAddress + pathAndQuery, paramStr);
	}

	public static string HttpHelperGet(string uri)
	{
		try
		{
			string result = string.Empty;
			HttpWebRequest wbRequest = (HttpWebRequest)WebRequest.Create(uri);
			if (!string.IsNullOrEmpty(_username) && !string.IsNullOrEmpty(_password))
			{
				wbRequest.Credentials = GetCredentialCache(uri, _username, _password);
				wbRequest.Headers.Add(_username, _password);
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

	public static string HttpHelperPost(string uri, string paramStr)
	{
		try
		{
			string result = string.Empty;
			HttpWebRequest wbRequest = (HttpWebRequest)WebRequest.Create(uri);
			wbRequest.Proxy = null;
			wbRequest.Method = "POST";
			wbRequest.ContentType = "application/x-www-form-urlencoded";
			wbRequest.ContentLength = Encoding.UTF8.GetByteCount(paramStr);
			if (!string.IsNullOrEmpty(_username) && !string.IsNullOrEmpty(_password))
			{
				wbRequest.Credentials = GetCredentialCache(uri, _username, _password);
				wbRequest.Headers.Add(_username, _password);
			}
			Encoding.ASCII.GetBytes(paramStr);
			using (Stream requestStream = wbRequest.GetRequestStream())
			{
				using StreamWriter swrite = new StreamWriter(requestStream);
				swrite.Write(paramStr);
			}
			HttpWebResponse wbResponse = (HttpWebResponse)wbRequest.GetResponse();
			using (Stream responseStream = wbResponse.GetResponseStream())
			{
				using StreamReader sread = new StreamReader(responseStream);
				result = sread.ReadToEnd();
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

	private static string GetAuthorization(string username, string password)
	{
		string authorization = $"{username}:{password}";
		return "Basic " + Convert.ToBase64String(new ASCIIEncoding().GetBytes(authorization));
	}
}
