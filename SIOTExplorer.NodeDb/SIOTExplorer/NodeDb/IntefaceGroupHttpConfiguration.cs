using SYC.Common;

namespace SIOTExplorer.NodeDb;

public class IntefaceGroupHttpConfiguration : NotifyPropertyChangedBase
{
	private bool _isLocal;

	private string _host;

	public bool IsLocal
	{
		get
		{
			return _isLocal;
		}
		set
		{
			if (_isLocal != value)
			{
				_isLocal = value;
				if (value)
				{
					Host = "http://127.0.0.1:6700";
				}
				else
				{
					Host = null;
				}
				OnPropertyChanged("IsLocal");
			}
		}
	}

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

	public bool Validate(out string error)
	{
		error = null;
		if (string.IsNullOrWhiteSpace(Host))
		{
			error = "请输入服务环境";
			return false;
		}
		return true;
	}
}
