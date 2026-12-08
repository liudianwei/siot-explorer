using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SYC.LogToFile;

namespace SIOTGatewayAPI;

public class SIOTGatewayUDP
{
	private int _portSend;

	private int _portServer;

	private bool _isDispose;

	private UdpClient _udpServer;

	private IPEndPoint _ipEndPoint;

	private bool _isReceiveTaskStart;

	private ConcurrentQueue<string> _receivedQueue = new ConcurrentQueue<string>();

	private Action<string> _received;

	public SIOTGatewayUDP(Action<string> received, int sendPort = 8888, int serverPort = 9999)
	{
		if (received == null)
		{
			throw new ArgumentNullException("received");
		}
		_received = received;
		_portSend = sendPort;
		_portServer = serverPort;
		_udpServer = new UdpClient(serverPort);
		_ipEndPoint = new IPEndPoint(IPAddress.Any, serverPort);
		_udpServer.BeginReceive(Received, _udpServer);
	}

	protected virtual string CreateCmdRequest(string cmd)
	{
		return "{\"cmd\":\"" + cmd?.Trim() + "\"}";
	}

	public void SendCMD(string cmd)
	{
		IPEndPoint ipEndPoint = new IPEndPoint(new IPAddress(new byte[4] { 255, 255, 255, 255 }), _portSend);
		byte[] buffer = Encoding.UTF8.GetBytes(CreateCmdRequest(cmd));
		_udpServer.Send(buffer, buffer.Length, ipEndPoint);
	}

	private void StartReceiveTask()
	{
		if (_isReceiveTaskStart || _isDispose)
		{
			return;
		}
		_isReceiveTaskStart = true;
		string msg = "";
		Task.Run(() =>
		{
			while (!_isDispose)
			{
				try
				{
					if (!_receivedQueue.TryDequeue(out msg))
					{
						Thread.Sleep(20);
					}
					else
					{
						_received?.Invoke(msg);
					}
				}
				catch (Exception exception)
				{
					SYCLog.Error("处理信息接收异常！", exception);
					Thread.Sleep(1000);
				}
			}
		});
	}

	private void Received(IAsyncResult iar)
	{
		if (_isDispose)
		{
			return;
		}
		UdpClient udpServer = iar.AsyncState as UdpClient;
		try
		{
			byte[] buffer = udpServer.EndReceive(iar, ref _ipEndPoint);
			if (buffer != null && buffer.Length != 0)
			{
				string m = Encoding.UTF8.GetString(buffer).Trim();
				_receivedQueue.Enqueue(m);
			}
			if (!_isDispose)
			{
				StartReceiveTask();
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("UDP接收信息异常", exception);
		}
		finally
		{
			try
			{
				if (!_isDispose)
				{
					udpServer.BeginReceive(Received, _udpServer);
				}
			}
			catch
			{
			}
		}
	}

	private IEnumerable<IPAddress> GetBroadcastIPs()
	{
		IEnumerable<NetworkInterface> interfaces = from p in NetworkInterface.GetAllNetworkInterfaces()
			where !p.IsReceiveOnly && p.SupportsMulticast && p.OperationalStatus == OperationalStatus.Up && (p.NetworkInterfaceType == NetworkInterfaceType.Ethernet || p.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
			select p;
		foreach (NetworkInterface item in interfaces)
		{
			IEnumerable<UnicastIPAddressInformation> unicastAddresses = item.GetIPProperties().UnicastAddresses.Where((UnicastIPAddressInformation p) => p.Address.AddressFamily == AddressFamily.InterNetwork);
			foreach (UnicastIPAddressInformation ipinfo in unicastAddresses)
			{
				yield return GetBroadcastIP(ipinfo.Address, ipinfo.IPv4Mask);
			}
		}
	}

	private IPAddress GetBroadcastIP(IPAddress address, IPAddress mask)
	{
		uint num = BitConverter.ToUInt32(address.GetAddressBytes(), 0);
		uint ipMaskV4 = BitConverter.ToUInt32(mask.GetAddressBytes(), 0);
		return new IPAddress(BitConverter.GetBytes(num | ~ipMaskV4));
	}

	public void Dispose()
	{
		_isDispose = true;
		try
		{
			_received = null;
			_udpServer?.Close();
		}
		catch (Exception exception)
		{
			SYCLog.Error("关闭释放UDP失败", exception);
		}
	}
}
