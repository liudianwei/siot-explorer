using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MQTTnet;
using MQTTnet.Client.Connecting;
using MQTTnet.Client.Disconnecting;
using MQTTnet.Client.Options;
using MQTTnet.Extensions.ManagedClient;
using MQTTnet.Formatter;
using SYC.LogToFile;

namespace SCMSExplorer.Common;

public class MqttClientHelper
{
	private const ushort DEFAULT_KEEPLIVE = 30;

	private const ushort RECONNECT_TIME = 60;

	private const ushort DEFAULT_COMMUNICATION_TIMEOUT = 1;

	private CancellationTokenSource tokenSource;

	private readonly object lockObj = new object();

	private bool connectResult;

	private IManagedMqttClient mqttClient;

	public MqttClientHelper()
	{
		mqttClient = new MqttFactory().CreateManagedMqttClient();
		mqttClient.ConnectedHandler = new MqttClientConnectedHandlerDelegate((Action<MqttClientConnectedEventArgs>)OnMqttClientConnected);
		mqttClient.DisconnectedHandler = new MqttClientDisconnectedHandlerDelegate((Action<MqttClientDisconnectedEventArgs>)OnMqttClientDisconnected);
	}

	public bool ConnectResult(string serverName, int port, string clientId, string username, string password)
	{
		ManagedMqttClientOptions options = new ManagedMqttClientOptionsBuilder().WithAutoReconnectDelay(TimeSpan.FromSeconds(60.0)).WithClientOptions(new MqttClientOptionsBuilder().WithTcpServer(serverName, port).WithCommunicationTimeout(TimeSpan.FromSeconds(1.0)).WithCredentials(username, password)
			.WithClientId(clientId)
			.WithKeepAlivePeriod(TimeSpan.FromSeconds(30.0))
			.WithCleanSession()
			.WithProtocolVersion(MqttProtocolVersion.V311)
			.Build()).Build();
		lock (lockObj)
		{
			tokenSource = new CancellationTokenSource();
			connectResult = false;
			mqttClient.StartAsync(options).Wait();
			int num = 0;
			while (!tokenSource.IsCancellationRequested)
			{
				Thread.Sleep(200);
				num++;
				if (num == 10)
				{
					break;
				}
			}
			return connectResult;
		}
	}

	public void Close()
	{
		if (mqttClient == null)
		{
			return;
		}
		Task.Factory.StartNew(() =>
		{
			Task task = mqttClient.StopAsync();
			task.Wait(5000);
			if (!task.IsCompleted)
			{
				SYCLog.Info("mqtt 5秒后未释放连接");
			}
		});
	}

	private void OnMqttClientConnected(MqttClientConnectedEventArgs e)
	{
		connectResult = true;
		tokenSource?.Cancel();
	}

	private void OnMqttClientDisconnected(MqttClientDisconnectedEventArgs e)
	{
		connectResult = false;
		tokenSource?.Cancel();
	}

	public bool ConnectResult(string serverName, int port, string deviceId, string originalSecret)
	{
		string text = DateTime.UtcNow.ToString("yyyyMMddHH");
		string clientId = deviceId + "_0_0_" + text;
		string password = HmacSHA256(originalSecret, text);
		return ConnectResult(serverName, port, clientId, deviceId, password);
	}

	private static string HmacSHA256(string secret, string signKey)
	{
		if (string.IsNullOrEmpty(secret))
		{
			return "";
		}
		string empty = string.Empty;
		using HMACSHA256 hMACSHA = new HMACSHA256(Encoding.UTF8.GetBytes(signKey));
		return ToHexString(hMACSHA.ComputeHash(Encoding.UTF8.GetBytes(secret)));
	}

	private static string ToHexString(byte[] bytes)
	{
		string result = string.Empty;
		if (bytes != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (byte b in bytes)
			{
				stringBuilder.AppendFormat("{0:x2}", b);
			}
			result = stringBuilder.ToString();
		}
		return result;
	}
}
