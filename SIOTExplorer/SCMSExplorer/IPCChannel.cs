using System;
using System.Collections.Generic;
using System.Runtime.Remoting;
using System.Runtime.Remoting.Channels;
using System.Runtime.Remoting.Channels.Ipc;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using SYC.LogToFile;
using Stylet;

namespace SCMSExplorer;

public class IPCChannel
{
	private static Lazy<IPCChannel> m_Instance = new Lazy<IPCChannel>(() => new IPCChannel(), isThreadSafe: true);

	private volatile bool _isDisposed;

	private volatile bool _isStarted;

	private Thread _serverThread;

	private IpcServerChannel _ipcServerChannel;

	public static IPCChannel Instance => m_Instance.Value;

	private IPCChannel()
	{
	}

	public void Close()
	{
		try
		{
			_isDisposed = true;
			if (_ipcServerChannel != null)
			{
				ChannelServices.UnregisterChannel(_ipcServerChannel);
				_ipcServerChannel = null;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("IPC服务释放异常！", exception);
		}
	}

	public void Start()
	{
		if (_isStarted)
		{
			return;
		}
		_isStarted = true;
		try
		{
			IpcServerChannel ipcServerChannel = new IpcServerChannel("IPCServer59FAA4A4CF2FB10E2AADBFC17996E2E6");
			ChannelServices.RegisterChannel(ipcServerChannel, ensureSecurity: false);
			RemotingConfiguration.RegisterWellKnownServiceType(typeof(IPCRemoteObject), typeof(IPCRemoteObject).Name, WellKnownObjectMode.SingleCall);
			_ipcServerChannel = ipcServerChannel;
			_serverThread = new Thread(ReceviceMessage);
			_serverThread.IsBackground = true;
			_serverThread.Start();
		}
		catch (Exception exception)
		{
			_isStarted = false;
			SYCLog.Error("初始化IPC服务启动异常！", exception);
		}
	}

	public bool SendMessage(string message)
	{
		message = message?.Trim();
		if (string.IsNullOrEmpty(message))
		{
			return false;
		}
		IpcChannel chnl = new IpcChannel();
		try
		{
			ChannelServices.RegisterChannel(chnl, ensureSecurity: false);
			((IPCRemoteObject)Activator.GetObject(typeof(IPCRemoteObject), "ipc://IPCServer59FAA4A4CF2FB10E2AADBFC17996E2E6/" + typeof(IPCRemoteObject).Name)).SendMessage(message);
		}
		catch (Exception exception)
		{
			SYCLog.Error("IPC发送消息失败！", exception);
		}
		finally
		{
			ChannelServices.UnregisterChannel(chnl);
		}
		return true;
	}

	private void ReceviceMessage()
	{
		while (!_isDisposed)
		{
			try
			{
				Queue<string> message = IPCRemoteObject.Message;
				if (message != null && message.Count > 0)
				{
					string text = message.Dequeue();
					if ("ActiveMainWindow_59FAA4A4CF2FB10E2AADBFC17996E2E6" == text)
					{
						Execute.OnUIThreadAsync(ActiveMainWindow);
					}
				}
			}
			catch
			{
			}
			finally
			{
				Thread.Sleep(500);
			}
		}
	}

	private async void ActiveMainWindow()
	{
		Window mainWindow = Application.Current.MainWindow;
		if (mainWindow != null)
		{
			bool topmost = mainWindow.Topmost;
			mainWindow.Topmost = true;
			if (mainWindow.WindowState == WindowState.Minimized)
			{
				mainWindow.WindowState = WindowState.Normal;
			}
			mainWindow.Activate();
			await Task.Delay(500);
			mainWindow.Topmost = topmost;
		}
	}
}
