using System.Collections.Generic;
using System.Configuration;

namespace SYC.IOService;

public class DAServerHttp
{
	private IIODriven _client;

	private Dictionary<string, string> _tags;

	public IIODriven Client => _client;

	public DAServerHttp()
	{
		InitConfig();
		InitClient();
	}

	private void InitConfig()
	{
		_tags = new Dictionary<string, string>();
	}

	private void InitClient()
	{
		string server = ConfigurationManager.AppSettings["ServerName"];
		int port = int.Parse(ConfigurationManager.AppSettings["ServerPort"]);
		string version = ConfigurationManager.AppSettings["ServerVersion"];
		_client = new HttpIODriven(server, port, version, _tags);
	}

	public int Write(string name, string value)
	{
		if (!_tags.ContainsKey(name))
		{
			return -1;
		}
		return _client.SingleWrite(name, value);
	}

	public int Write(string name, object value)
	{
		if (!_tags.ContainsKey(name))
		{
			return -1;
		}
		return _client.SingleWrite(name, value);
	}

	public string Read(string name)
	{
		if (!_tags.ContainsKey(name))
		{
			return null;
		}
		return _client.SingleRead(name).data;
	}

	public int SIOTExit()
	{
		if (_client != null)
		{
			return _client.Exit();
		}
		return -1;
	}

	public void Dispose()
	{
		if (_client != null)
		{
			_client.Dispose();
		}
	}
}
