using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using SYC.Common;

namespace SYC.InfluxService;

public class InfluxDB
{
	private string _baseAddress;

	private string _username;

	private string _password;

	private string _database;

	private static readonly HttpClient httpClient = new HttpClient();

	public string Database => _database;

	public InfluxDB()
	{
		_baseAddress = "http://" + ConfigurationManagerHelper.Read("ServerName") + ":" + ConfigurationManagerHelper.Read("influx_port");
		_username = ConfigurationManagerHelper.Read("influx_user");
		_password = ConfigurationManagerHelper.Read("influx_password");
		IniFile ini = new IniFile(ConfigurationManagerHelper.Read("ProjectPath") + "\\scms.ini");
		_database = ini.IniReadValue("scms", "guid");
	}

	public InfluxDB(string server, int port, string username, string password, string database)
	{
		_baseAddress = "http://" + server + ":" + port;
		_username = username;
		_password = password;
		_database = database;
	}

	public string QueryPoints(string sql)
	{
		string pathAndQuery = $"/query?db={_database}&epoch=ms&q={sql}";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperGet(url);
	}

	public string QueryPoints(string database, string sql)
	{
		string pathAndQuery = $"/query?db={database}&epoch=ms&q={sql}";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperGet(url);
	}

	public string QueryDataBase()
	{
		string sql = "show databases";
		string pathAndQuery = $"/query?&epoch=ms&q={sql}";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperGet(url);
	}

	public string QueryMeasurements(string dbName)
	{
		string sql = "show measurements";
		string pathAndQuery = $"/query?db={dbName}&epoch=ms&q={sql}";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperGet(url);
	}

	public string QueryUsers()
	{
		string sql = "show users";
		string pathAndQuery = $"/query?q={sql}&u=admin";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperGet(url);
	}

	public string InsertPoints(string paramStr, string database, string rp = "autogen")
	{
		string pathAndQuery = $"/write?db={database}&rp={rp}";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string DataBaseOperating(string paramStr)
	{
		string pathAndQuery = "/query?&epoch=ms&";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string DropMeasureMent(string database, string table)
	{
		string paramStr = "q=drop measurement \"" + table + "\"";
		string pathAndQuery = $"/query?db={database}&epoch=ms&";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string UserOperate(string sql)
	{
		string paramStr = "q=" + sql;
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string DropUser(string user)
	{
		string sql = "drop user " + user;
		string paramStr = "q=" + sql;
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string ModifyIsAdmin(string user, bool privilege)
	{
		string paramStr = ((!privilege) ? $"q=revoke all privileges from {user}" : $"q=grant all privileges to {user}");
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string ModifyPassword(string user, string password)
	{
		string paramStr = $"q=set password for {user}='{password}'";
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string GetRetentionPolicies(string database)
	{
		string paramStr = $"q=show retention policies on {database}";
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string GetUsersPrivileges(string user)
	{
		string paramStr = $"q=show grants for {user}";
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string GrantPrivilege(string user, string database, string privilege)
	{
		string paramStr = $"q=grant {privilege} on {database} to {user}";
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string RevokePrivilege(string user, string database, string privilege)
	{
		string paramStr = $"q=revoke {privilege} on {database} from {user}";
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string DeleteRP(string database, string rp)
	{
		string paramStr = $"q=drop retention policy {rp} on {database}";
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string AddAndModifyRP(string sql)
	{
		string paramStr = "q=" + sql;
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string QueryCQS()
	{
		string paramStr = "q=show continuous queries";
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string DropCQ(string name, string database)
	{
		string paramStr = "q=" + $"drop continuous query {name} on {database}";
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public string CreateCQ(string sql)
	{
		string paramStr = "q=" + sql;
		string pathAndQuery = $"/query?";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperPost(url, paramStr);
	}

	public Task<string> QueryPointsAsync(string sql)
	{
		string pathAndQuery = $"/query?db={_database}&epoch=ms&q={sql}";
		string url = _baseAddress + pathAndQuery;
		return HttpHelperGetAsync(url);
	}

	public async Task<string> HttpHelperGetAsync(string uri)
	{
		_ = 1;
		try
		{
			using HttpRequestMessage msg = new HttpRequestMessage();
			msg.RequestUri = new Uri(uri);
			msg.Method = HttpMethod.Get;
			if (!string.IsNullOrEmpty(_username) && !string.IsNullOrEmpty(_password))
			{
				msg.Headers.Add(_username, _password);
			}
			using HttpResponseMessage rep = await httpClient.SendAsync(msg);
			return await rep.Content.ReadAsStringAsync();
		}
		catch (Exception ex)
		{
			return ex.Message;
		}
	}

	public string HttpHelperGet(string uri)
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

	public string HttpHelperPost(string uri, string paramStr)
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
