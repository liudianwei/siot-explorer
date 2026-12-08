using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net.Sockets;
using DataService;

namespace ClientDriver;

[Description("客户端驱动")]
public class ClientReader : IDriver, IDisposable
{
	private Guid _id;

	private int _timeout;

	private string _name;

	private string _supplier;

	private string _model;

	private string _ip;

	internal Socket tcpSend;

	internal Socket tcpRecive;

	private List<IGroup> _grps = new List<IGroup>(1);

	private IDataServer _server;

	public Guid ID => _id;

	public int TimeOut
	{
		get
		{
			return _timeout;
		}
		set
		{
			_timeout = value;
		}
	}

	public string Name => _name;

	public string Supplier
	{
		get
		{
			return _supplier;
		}
		set
		{
			_supplier = value;
		}
	}

	public string Model
	{
		get
		{
			return _model;
		}
		set
		{
			_model = value;
		}
	}

	public string ServerName
	{
		get
		{
			return _ip;
		}
		set
		{
			_ip = value;
		}
	}

	public bool IsClosed
	{
		get
		{
			if (tcpSend != null && tcpRecive != null && tcpSend.Connected)
			{
				return !tcpRecive.Connected;
			}
			return true;
		}
		set
		{
		}
	}

	public IEnumerable<IGroup> Groups => _grps;

	public IDataServer Parent => _server;

	public event IOErrorEventHandler OnError;

	public ClientReader(IDataServer server, Guid id, string name)
	{
		_id = id;
		_server = server;
		_name = name;
	}

	public bool Connect()
	{
		int port = 6600;
		lock (this)
		{
			try
			{
				if (tcpRecive != null)
				{
					tcpRecive.Dispose();
				}
				if (tcpSend != null)
				{
					tcpSend.Dispose();
				}
				tcpRecive = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				tcpRecive.Connect(_ip, port);
				tcpRecive.SendTimeout = _timeout;
				tcpRecive.ReceiveTimeout = -1;
				tcpSend = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
				tcpSend.Connect(_ip, port);
				tcpSend.SendTimeout = _timeout;
				tcpSend.ReceiveTimeout = _timeout;
				return true;
			}
			catch (SocketException ex)
			{
				if (OnError != null)
				{
					OnError(this, new IOErrorEventArgs(ex.Message));
				}
				return false;
			}
		}
	}

	public IGroup AddGroup(string name, Guid id, int updateRate, float deadBand = 0f, bool active = false)
	{
		ClientGroup grp = new ClientGroup(id, name, updateRate, active, this);
		_grps.Add(grp);
		return grp;
	}

	public bool RemoveGroup(IGroup grp)
	{
		grp.IsActive = false;
		return _grps.Remove(grp);
	}

	public void Dispose()
	{
		foreach (IGroup grp in _grps)
		{
			grp.Dispose();
		}
		_grps.Clear();
		try
		{
			if (tcpRecive != null)
			{
				if (tcpRecive.Connected)
				{
					tcpRecive.Disconnect(reuseSocket: false);
					tcpRecive.Shutdown(SocketShutdown.Both);
				}
				tcpRecive.Dispose();
			}
			if (tcpSend != null)
			{
				if (tcpSend.Connected)
				{
					tcpSend.Disconnect(reuseSocket: false);
					tcpSend.Shutdown(SocketShutdown.Both);
				}
				tcpSend.Dispose();
			}
		}
		catch (SocketException ex)
		{
			if (OnError != null)
			{
				OnError(this, new IOErrorEventArgs(ex.Message));
			}
		}
	}
}
