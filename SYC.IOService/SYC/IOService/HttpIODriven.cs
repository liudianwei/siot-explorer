using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using Newtonsoft.Json;
using SYC.IOService.Models;
using SYC.IOService.Utils;

namespace SYC.IOService;

public class HttpIODriven : IIODriven, IDisposable
{
	private HttpClient _httpClient;

	private bool disposed;

	private readonly string _ip;

	private readonly int _port;

	private readonly string _version;

	private readonly IDictionary<string, string> _config;

	public string IP => _ip;

	public int Port => _port;

	public string Version => _version;

	public IDictionary<string, string> Config => _config;

	public HttpIODriven(string ip, int port, string version, IDictionary<string, string> config)
	{
		if (config == null)
		{
			throw new ArgumentException("config is null or empty");
		}
		_httpClient = new HttpClient();
		_ip = ip;
		_port = port;
		_version = version;
		_config = config;
	}

	public int SingleWrite(string tagName, object value)
	{
		string stringValue = value.ToTagValue();
		return SingleWrite(tagName, stringValue);
	}

	public int SingleWrite(string tagName, string value)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary[tagName] = value;
		IDictionary<string, int> result = MultipleWrite(dictionary);
		if (result.ContainsKey(tagName))
		{
			return result[tagName];
		}
		return 4;
	}

	public IDictionary<string, int> MultipleWrite(IDictionary<string, object> tagValues)
	{
		Dictionary<string, string> changeTagValues = new Dictionary<string, string>();
		foreach (KeyValuePair<string, object> item in tagValues)
		{
			changeTagValues[item.Key] = item.Value.ToTagValue();
		}
		return MultipleWrite(changeTagValues);
	}

	public IDictionary<string, int> MultipleWrite(IDictionary<string, string> tagValues)
	{
		Dictionary<string, int> result = new Dictionary<string, int>();
		Dictionary<string, string> writeDictionary = new Dictionary<string, string>();
		foreach (string key in tagValues.Keys)
		{
			if (!_config.ContainsKey(key))
			{
				result[key] = 1;
				continue;
			}
			Tuple<bool, object> tuple = TagValueUtils.ValidateValue(tagValues[key], _config[key]);
			if (!tuple.Item1)
			{
				result[key] = 2;
				continue;
			}
			result[key] = 4;
			writeDictionary[key] = tuple.Item2.ToString();
		}
		if (writeDictionary.Count > 0)
		{
			string url = $"http://{IP}:{Port}/{Version}/cms/io/write";
			string json = JsonConvert.SerializeObject(new WriteRequest
			{
				tagDatas = writeDictionary
			});
			WriteResponse response = JsonConvert.DeserializeObject<WriteResponse>(HttpPost(url, json));
			if (response.tagResults != null)
			{
				foreach (string key2 in response.tagResults.Keys)
				{
					result[key2] = response.tagResults[key2];
				}
			}
		}
		return result;
	}

	public ResponseData SingleRead(string tagName)
	{
		IDictionary<string, ResponseData> result = MultipleRead(new List<string> { tagName });
		if (result.ContainsKey(tagName))
		{
			return result[tagName];
		}
		return new ResponseData
		{
			quality = 4
		};
	}

	public IDictionary<string, ResponseData> MultipleRead(IList<string> tagNames)
	{
		Dictionary<string, ResponseData> result = new Dictionary<string, ResponseData>();
		List<string> readList = new List<string>();
		foreach (string tagName in tagNames)
		{
			if (!Config.ContainsKey(tagName))
			{
				result[tagName] = new ResponseData
				{
					quality = 1
				};
			}
			else
			{
				readList.Add(tagName);
				result[tagName] = new ResponseData
				{
					quality = 4
				};
			}
		}
		if (readList.Count > 0)
		{
			string url = $"http://{IP}:{Port}/{Version}/cms/io/read";
			string json = JsonConvert.SerializeObject(new ReadRequest
			{
				tagNames = readList
			});
			ReadResponse response = JsonConvert.DeserializeObject<ReadResponse>(HttpPost(url, json));
			if (response.tagDatas != null)
			{
				foreach (string key in response.tagDatas.Keys)
				{
					result[key] = response.tagDatas[key];
				}
			}
		}
		return result;
	}

	public int Exit()
	{
		string url = $"http://{IP}:{Port}/{Version}/cms/control/exit";
		return JsonConvert.DeserializeObject<ReadResponse>(HttpPost(url)).code;
	}

	public void Dispose()
	{
		if (_httpClient != null)
		{
			_httpClient.Dispose();
			_httpClient = null;
		}
		disposed = true;
	}

	private void ThrowDisposedException()
	{
		if (disposed)
		{
			throw new ObjectDisposedException("_httpClient");
		}
	}

	private string HttpPost(string url, string content = null)
	{
		ThrowDisposedException();
		HttpResponseMessage response;
		if (content != null)
		{
			HttpContent httpContent = new StringContent(content);
			httpContent.Headers.ContentType = new MediaTypeHeaderValue("application/json");
			httpContent.Headers.ContentType.CharSet = "UTF-8";
			response = _httpClient.PostAsync(url, httpContent).Result;
		}
		else
		{
			response = _httpClient.PostAsync(url, null).Result;
		}
		return response.Content.ReadAsStringAsync().Result;
	}
}
