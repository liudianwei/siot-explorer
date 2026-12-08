using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using SIOTGatewayAPI.Model;

namespace SIOTGatewayAPI;

public class SIOTGatewayAPI
{
	private HttpClient _apiClient;

	public string BaseAddress { get; set; }

	public string IP { get; set; }

	public int Port { get; set; }

	public TimeSpan Timeout { get; set; }

	public int Int_Timeout { get; set; }

	public SIOTGatewayAPI(string ip, int port = 0, int timeout = 5000)
	{
		IP = ip;
		Port = port;
		Int_Timeout = timeout;
		Timeout = TimeSpan.FromMilliseconds(timeout);
		BaseAddress = ((Port <= 0) ? ("http://" + IP) : $"http://{IP}:{Port}");
		_apiClient = CreateHttpClient();
	}

	protected virtual HttpClient CreateHttpClient()
	{
		HttpClient client = new HttpClient(new HttpClientHandler
		{
			AutomaticDecompression = (DecompressionMethods.GZip | DecompressionMethods.Deflate)
		})
		{
			BaseAddress = ((Port <= 0) ? new Uri("http://" + IP) : new Uri($"http://{IP}:{Port}")),
			Timeout = Timeout
		};
		return CreateHeader(client);
	}

	protected virtual HttpClient CreateHeader(HttpClient client)
	{
		client.DefaultRequestHeaders.Add("Cache-Control", "no-cache");
		return client;
	}

	protected virtual WebResponse Post(string rawData, string apiUri)
	{
		byte[] byteArray = Encoding.GetEncoding("utf-8").GetBytes(rawData ?? "");
		HttpWebRequest request = WebRequest.CreateHttp(BaseAddress + "/" + apiUri);
		request.Method = "POST";
		request.Timeout = Int_Timeout;
		request.ContentLength = byteArray.Length;
		request.Headers.Add("traceId", Guid.NewGuid().ToString());
		using (Stream reqStream = request.GetRequestStream())
		{
			reqStream.Write(byteArray, 0, byteArray.Length);
		}
		return request.GetResponse();
	}

	protected string GetResponse(WebResponse myWebResponse)
	{
		string json = "";
		Encoding encode = Encoding.GetEncoding("utf-8");
		using (Stream ReceiveStream = myWebResponse.GetResponseStream())
		{
			using StreamReader readStream = new StreamReader(ReceiveStream, encode);
			json = readStream.ReadToEnd();
		}
		myWebResponse.Dispose();
		return json;
	}

	protected virtual WebResponse Post<T>(T data, string apiUri)
	{
		string request = JsonConvert.SerializeObject(data, Formatting.None);
		return Post(request, apiUri);
	}

	protected virtual HttpResponseMessage PostHttp(string rawData, string apiUri)
	{
		string traceId = Guid.NewGuid().ToString();
		_apiClient.DefaultRequestHeaders.Remove("traceId");
		_apiClient.DefaultRequestHeaders.Add("traceId", traceId);
		if (string.IsNullOrEmpty(rawData))
		{
			return _apiClient.PostAsync(apiUri, null).ConfigureAwait(continueOnCapturedContext: false).GetAwaiter()
				.GetResult()
				.EnsureSuccessStatusCode();
		}
		using StringContent content = new StringContent(rawData);
		return _apiClient.PostAsync(apiUri, content).GetAwaiter().GetResult()
			.EnsureSuccessStatusCode();
	}

	protected virtual HttpResponseMessage PostHttp<T>(T data, string apiUri)
	{
		string request = JsonConvert.SerializeObject(data, Formatting.None);
		return PostHttp(request, apiUri);
	}

	protected virtual T GetResult<T>(string json)
	{
		return JsonConvert.DeserializeObject<T>(json ?? "");
	}

	protected virtual string CreateCmdRequest(string cmd)
	{
		return "{\"cmd\":\"" + cmd?.Trim() + "\"}";
	}

	public GatewayRestartResult Restart(string cmd = "restart")
	{
		try
		{
			using WebResponse rsp = Post(CreateCmdRequest(cmd), "v1/siot/base/restart");
			string json = GetResponse(rsp);
			return GetResult<GatewayRestartResult>(json);
		}
		catch
		{
			return null;
		}
	}

	public GatewayRestartResult RestartStatus()
	{
		return Restart("status");
	}

	public GatewayHeartBeatResult HeartBeat()
	{
		try
		{
			using WebResponse rsp = Post(CreateCmdRequest("heartbeat"), "v1/siot/base/heartbeat");
			string json = GetResponse(rsp);
			return GetResult<GatewayHeartBeatResult>(json);
		}
		catch
		{
			return null;
		}
	}

	public GatewayInfoResult GetInfo()
	{
		using WebResponse rsp = Post(CreateCmdRequest("info"), "v1/siot/base/info");
		string json = GetResponse(rsp);
		return GetResult<GatewayInfoResult>(json);
	}

	public GatewayAuthResult DownAuth(string license)
	{
		using WebResponse rsp = Post(new GatewayAuthConfig(license), "v1/siot/base/auth");
		string json = GetResponse(rsp);
		return GetResult<GatewayAuthResult>(json);
	}

	public CodeResultBase DownDeviceConfig(GatewayDeviceConfig config)
	{
		using WebResponse rsp = Post(config, "v1/siot/base/config/write");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json);
	}

	public GatewayDeviceConfig GetDeviceConfig()
	{
		using WebResponse rsp = Post("", "v1/siot/base/config/read");
		string json = GetResponse(rsp);
		return GetResult<GatewayDeviceConfig>(json);
	}

	public CodeResultBase DownIOTDAConfig(GatewayIOTDAConfig config)
	{
		using WebResponse rsp = Post(config, "v1/siot/iotda/config/write");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json);
	}

	public GatewayIOTDAConfig GetIOTDAConfig()
	{
		using WebResponse rsp = Post("", "v1/siot/iotda/config/read");
		string json = GetResponse(rsp);
		return GetResult<GatewayIOTDAConfig>(json);
	}

	public CodeResultBase DownMQTTConfig(GatewayMQTTConfig config)
	{
		using WebResponse rsp = Post(config, "v1/siot/mqtt/config/write");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json);
	}

	public GatewayMQTTConfig GetMQTTConfig()
	{
		using WebResponse rsp = Post("", "v1/siot/mqtt/config/read");
		string json = GetResponse(rsp);
		return GetResult<GatewayMQTTConfig>(json);
	}

	public CodeResultBase DownInnerVarConfig(GatewayInnerVarConfig config)
	{
		using WebResponse rsp = Post(config, "v1/siot/base/innervariable/config/write");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json);
	}

	public GatewayInnerVarConfig GetInnerVarConfig()
	{
		using WebResponse rsp = Post("", "v1/siot/base/innervariable/config/read");
		string json = GetResponse(rsp);
		return GetResult<GatewayInnerVarConfig>(json);
	}

	public CodeResultBase DownRemoteConfig(GatewayRemoteConfig config)
	{
		using WebResponse rsp = Post(config, "v1/siot/remote/config/write");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json);
	}

	public GatewayRemoteConfig GetRemoteConfig()
	{
		using WebResponse rsp = Post("", "v1/siot/remote/config/read");
		string json = GetResponse(rsp);
		return GetResult<GatewayRemoteConfig>(json);
	}

	public GatewayIntefaceConfigResponse DownIntefaceConfig(GatewayIntefaceConfig intefaceConfig)
	{
		using WebResponse rsp = Post(intefaceConfig, "v1/siot/openapi/config/write");
		string json = GetResponse(rsp);
		return GetResult<GatewayIntefaceConfigResponse>(json);
	}

	public GatewayIntefaceConfig GetIntefaceConfig()
	{
		using WebResponse rsp = Post(CreateCmdRequest("openapi-rsp"), "v1/siot/openapi/config/read");
		string json = GetResponse(rsp);
		return GetResult<GatewayIntefaceConfig>(json);
	}

	public CodeResultBase DownAlarmLockConfig(GatewayAlarmLockConfig lockConfig)
	{
		using WebResponse rsp = Post(lockConfig, "v1/siot/alarmlock/config/write");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json);
	}

	public GatewayAlarmLockConfig GetAlarmLockConfig()
	{
		using WebResponse rsp = Post("", "v1/siot/alarmlock/config/read");
		string json = GetResponse(rsp);
		return GetResult<GatewayAlarmLockConfig>(json);
	}

	public WriteTagResults WriteTag(string tagName, string tagValue)
	{
		return WriteTag(new Dictionary<string, string> { { tagName, tagValue } });
	}

	public WriteTagResults WriteTag(Dictionary<string, string> tagDatas)
	{
		using WebResponse rsp = Post(new { tagDatas }, "v1/cms/io/write");
		string json = GetResponse(rsp);
		return GetResult<ResponseRoot<WriteTagResults>>(json)?.body;
	}

	public ReadTagResults ReadTag(string tagName)
	{
		return ReadTag(new string[1] { tagName });
	}

	public ReadTagResults ReadTag(IEnumerable<string> tagNames)
	{
		using WebResponse rsp = Post(new { tagNames }, "v1/cms/io/read");
		string json = GetResponse(rsp);
		return GetResult<ResponseRoot<ReadTagResults>>(json)?.body;
	}

	public ResponseDebugVariables GetDebugVariables(List<string> devices)
	{
		using WebResponse rsp = Post(new RequestDebugDatas
		{
			cmd = "debug-var",
			devices = devices
		}, "v1/siot/debug/info/var");
		string json = GetResponse(rsp);
		return GetResult<ResponseDebugVariables>(json);
	}

	public ResponseDebugMessages GetDebugMessages(List<string> devices)
	{
		using WebResponse rsp = Post(new RequestDebugDatas
		{
			cmd = "debug-msg",
			devices = devices
		}, "v1/siot/debug/info/msg");
		string json = GetResponse(rsp);
		return GetResult<ResponseDebugMessages>(json);
	}

	public ResponseDeviceConnect SetDeviceConnect(Dictionary<string, int> devices)
	{
		using WebResponse rsp = Post(new RequestDeviceConnect
		{
			cmd = "debug-set-connect",
			devices = devices
		}, "v1/siot/debug/set/connect");
		string json = GetResponse(rsp);
		return GetResult<ResponseDeviceConnect>(json);
	}

	public CodeResultBase QuitSIOT()
	{
		using WebResponse rsp = Post(null, "v1/cms/control/exit");
		string json = GetResponse(rsp);
		return GetResult<ResponseRoot<CodeResultBase>>(json)?.body;
	}

	public CodeResultBase OpcUaConfigWrite(object scmsopcuaserver)
	{
		using WebResponse rsp = Post(new { scmsopcuaserver }, "v1/siot/opc-ua-server/config/write");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json);
	}

	public OpcUaConfigModel OpcUaConfigRead()
	{
		using WebResponse rsp = Post(null, "v1/siot/opc-ua-server/config/read");
		string json = GetResponse(rsp);
		return GetResult<OpcUaConfigModel>(json);
	}

	public ResponseCollect GetDataAcquisition(List<string> devices)
	{
		using WebResponse rsp = Post(new
		{
			cmd = "debug-collect",
			devices = devices
		}, "v1/siot/debug/info/collect");
		string json = GetResponse(rsp);
		return GetResult<ResponseCollect>(json);
	}

	public ResponseControl GetControlMonitorDatas()
	{
		using WebResponse rsp = Post(new
		{
			cmd = "debug-control"
		}, "v1/siot/debug/info/control");
		string json = GetResponse(rsp);
		return GetResult<ResponseControl>(json);
	}

	public ResponseLog GetInfoLogs()
	{
		using WebResponse rsp = Post(new
		{
			cmd = "debug-log"
		}, "v1/siot/debug/info/log");
		string json = GetResponse(rsp);
		return GetResult<ResponseLog>(json);
	}

	public CodeResultBase BasicinfoWrite(BaseInfoModel scmsbasicconfig)
	{
		using WebResponse rsp = Post(scmsbasicconfig, "v1/siot/basicinfo/config/write");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json);
	}

	public BaseInfoModel BasicinfoRead()
	{
		using WebResponse rsp = Post(null, "v1/siot/basicinfo/config/read");
		string json = GetResponse(rsp);
		return GetResult<BaseInfoModel>(json);
	}

	public NetworkInfoRoot GetNetworkInfos()
	{
		using WebResponse rsp = Post(null, "v1/siot/base/adapter/info");
		string json = GetResponse(rsp);
		return GetResult<NetworkInfoRoot>(json);
	}

	public int IotdaConfigTest(string serverName, int port, string deviceId)
	{
		using WebResponse rsp = Post(new
		{
			ServerName = serverName,
			Port = port,
			CloudDeviceId = deviceId
		}, "v1/siot/iotda/config/test");
		string json = GetResponse(rsp);
		return GetResult<CodeResultBase>(json)?.code ?? (-1);
	}

	public List<PluginParamRoot> QueryPlugin(string pluginType)
	{
		using WebResponse rsp = Post(new { pluginType }, "v1/siot/plugin/query");
		string json = GetResponse(rsp);
		return GetResult<Plugin>(json)?.plugins ?? new List<PluginParamRoot>();
	}

	public List<PluginParamRoot> InstallPlugin(IEnumerable<PluginParamRoot> plugins)
	{
		using MultipartFormDataContent formData = new MultipartFormDataContent();
		StringContent fileContent = new StringContent(JsonConvert.SerializeObject(new { plugins }));
		fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
		formData.Add(fileContent, "\"plugins\"");
		foreach (PluginParamRoot plugin in plugins)
		{
			ByteArrayContent fileContent2 = new ByteArrayContent(File.ReadAllBytes(plugin.filePath));
			if (fileContent2.Headers.ContentDisposition == null)
			{
				ContentDispositionHeaderValue contentDispositionHeaderValue = new ContentDispositionHeaderValue("form-data");
				contentDispositionHeaderValue.Name = "\"" + plugin.pluginName + "\"";
				contentDispositionHeaderValue.FileName = "\"" + Path.GetFileName(plugin.filePath) + "\"";
				fileContent2.Headers.ContentDisposition = contentDispositionHeaderValue;
			}
			fileContent2.Headers.ContentType = new MediaTypeHeaderValue("application/zip");
			formData.Add(fileContent2);
		}
		string json = _apiClient.PostAsync("v1/siot/plugin/install", formData).GetAwaiter().GetResult()
			.EnsureSuccessStatusCode()
			.Content.ReadAsStringAsync().GetAwaiter().GetResult();
		return GetResult<Plugin>(json)?.plugins;
	}

	public bool DownloadPlugins(string saveFolderPath, IEnumerable<PluginParamRoot> plugins)
	{
		using (HttpResponseMessage rsp = PostHttp(new { plugins }, "v1/siot/plugin/export"))
		{
			if (rsp.IsSuccessStatusCode)
			{
				if (!Directory.Exists(saveFolderPath))
				{
					Directory.CreateDirectory(saveFolderPath);
				}
				string startKeyword = rsp.Content.Headers.ContentType.Parameters.ToList().FirstOrDefault().Value;
				using Stream inputStream = rsp.Content.ReadAsStreamAsync().GetAwaiter().GetResult();
				SaveZipToFolder(inputStream, startKeyword, saveFolderPath);
			}
		}
		return true;
	}

	private void SaveZipToFolder(Stream inputStream, string delimiter, string saveFolderPath)
	{
		int fileCount = 1;
		bool isInsideKeywords = false;
		bool isGetFilename = false;
		int startBoundaryIndex = 0;
		string currentFileName = null;
		MemoryStream currentFileStream = null;
		byte[] buffer = new byte[inputStream.Length];
		string contentTypeKey = "Content-Type: application/zip";
		int bytesRead;
		while ((bytesRead = inputStream.Read(buffer, 0, buffer.Length)) > 0)
		{
			for (int i = 0; i < bytesRead; i++)
			{
				if (!isInsideKeywords && IsMatch(buffer, i, delimiter))
				{
					startBoundaryIndex = i + delimiter.ToArray().Length;
					isInsideKeywords = true;
					currentFileStream = new MemoryStream();
				}
				else if (isInsideKeywords && !isGetFilename && IsMatch(buffer, i, contentTypeKey))
				{
					string[] array = Encoding.UTF8.GetString(buffer, startBoundaryIndex, i - startBoundaryIndex).Split('=');
					string filename = array[array.Length - 1].TrimEnd('"', '\n', '\r').TrimStart('"');
					currentFileName = Path.Combine(saveFolderPath, filename);
					isGetFilename = true;
					i += contentTypeKey.Length - 1 + 4;
				}
				else if ((isInsideKeywords & isGetFilename) && IsMatch(buffer, i, delimiter + "--"))
				{
					isInsideKeywords = false;
					isGetFilename = false;
					currentFileStream.Position = 0L;
					SaveFileStream(currentFileStream, currentFileName);
					fileCount++;
				}
				else if (isInsideKeywords & isGetFilename)
				{
					currentFileStream.WriteByte(buffer[i]);
				}
			}
		}
	}

	private static void SaveFileStream(MemoryStream fileStream, string fileName)
	{
		using FileStream outputStream = File.Create(fileName);
		fileStream.WriteTo(outputStream);
	}

	private static bool IsMatch(byte[] buffer, int index, string keyword)
	{
		for (int i = 0; i < keyword.Length; i++)
		{
			if (buffer[index + i] != keyword[i])
			{
				return false;
			}
		}
		return true;
	}
}
