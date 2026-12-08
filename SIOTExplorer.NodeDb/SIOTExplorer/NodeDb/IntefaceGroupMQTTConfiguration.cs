using SYC.Common;

namespace SIOTExplorer.NodeDb;

public class IntefaceGroupMQTTConfiguration : NotifyPropertyChangedBase
{
	private string _host;

	private string _clientId;

	private string _userName;

	private string _pwd;

	private int _qoS;

	public string Host
	{
		get
		{
			return _host;
		}
		set
		{
			_host = value;
			OnPropertyChanged("Host");
		}
	}

	public string ClientId
	{
		get
		{
			return _clientId;
		}
		set
		{
			_clientId = value;
			OnPropertyChanged("ClientId");
		}
	}

	public string UserName
	{
		get
		{
			return _userName;
		}
		set
		{
			_userName = value;
			OnPropertyChanged("UserName");
		}
	}

	public string PWD
	{
		get
		{
			return _pwd;
		}
		set
		{
			_pwd = value;
			OnPropertyChanged("PWD");
		}
	}

	public int QoS
	{
		get
		{
			return _qoS;
		}
		set
		{
			_qoS = value;
			OnPropertyChanged("QoS");
		}
	}

	public bool Validate(out string error)
	{
		error = null;
		if (string.IsNullOrWhiteSpace(Host))
		{
			error = "请输入服务环境";
			return false;
		}
		if (string.IsNullOrWhiteSpace(ClientId))
		{
			error = "请输入Client ID";
			return false;
		}
		return true;
	}
}
