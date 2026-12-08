using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using SCMSExplorerData;
using SYC.IOService;
using SYC.RedisService;

namespace SYC.DataService;

[ComVisible(true)]
public class DAService
{
	public static object lockObj = new object();

	public static bool IsInintMark = false;

	public static Dictionary<string, string> TagList = new Dictionary<string, string>();

	public static Dictionary<string, string> IOTags { get; set; }

	public static Dictionary<string, string> InnerTags { get; set; }

	public static event Action<string, string> Writed;

	public DAService()
	{
		if (IsInintMark)
		{
			return;
		}
		lock (lockObj)
		{
			if (!IsInintMark)
			{
				InitTag();
				IsInintMark = true;
			}
		}
	}

	public static string GetDataType(string tagName)
	{
		TagList.TryGetValue(tagName, out var dataType);
		return dataType;
	}

	public void Close()
	{
		if (SYCIO.instanced)
		{
			SYCIO.DAServer.Dispose();
		}
		if (SYCRedis.RedisClient != null)
		{
			SYCRedis.RedisClient.Dispose();
		}
	}

	private void InitTag()
	{
	}

	public string Read(string argName, ReadType type = ReadType.Redis)
	{
		if (!TagList.ContainsKey(argName))
		{
			return null;
		}
		string value = null;
		switch (type)
		{
		case ReadType.Redis:
			if (SYCRedis.RedisClient.IsConnected)
			{
				value = SYCRedis.RedisClient.StringGet(argName);
			}
			break;
		case ReadType.SIOT:
			value = ReadSIOTVariable(argName);
			break;
		}
		if (value != null)
		{
			TagList.TryGetValue(argName, out var dataType);
			return value.ToCMSTagValue(dataType);
		}
		return string.Empty;
	}

	public Dictionary<string, string> BatchRead(List<string> argList, ReadType type = ReadType.Redis)
	{
		if (argList == null)
		{
			return null;
		}
		Dictionary<string, string> datas = null;
		if (type == ReadType.Redis && SYCRedis.RedisClient.IsConnected)
		{
			List<string> keys = argList.Distinct().ToList();
			datas = SYCRedis.RedisClient.BatchGet(keys);
		}
		if (datas != null)
		{
			foreach (string key in datas.Keys.ToList())
			{
				TagList.TryGetValue(key, out var dataType);
				if (dataType != null && !string.IsNullOrEmpty(datas[key]))
				{
					string data = datas[key].ToCMSTagValue(dataType);
					datas[key] = data;
				}
			}
		}
		return datas;
	}

	private object WriteConvert(string argType, object argValue)
	{
		object obj = argValue;
		if (obj != null)
		{
			string str = argValue.ToString();
			string info = null;
			ProtocolDataType.DataConvert(argType, str, out obj, out info);
		}
		return obj;
	}

	public bool Write(string argName, object argValue)
	{
		if (argValue != null && TagList.ContainsKey(argName))
		{
			return WriteSIOTVarialble(argName, argValue);
		}
		return false;
	}

	public bool Write(string argName, string argValue)
	{
		if (TagList.ContainsKey(argName))
		{
			bool flag = WriteSIOTVarialble(argName, argValue);
			if (flag)
			{
				Action<string, string> writed = Writed;
				if (writed == null)
				{
					return flag;
				}
				writed(argName, argValue);
			}
			return flag;
		}
		return false;
	}

	public bool Exists(string argName)
	{
		return TagList.ContainsKey(argName);
	}

	private bool WriteSIOTVarialble(string argName, string argValue)
	{
		bool result = true;
		if (SYCIO.DAServer.Write(argName, argValue) != 0)
		{
			result = false;
		}
		return result;
	}

	private bool WriteSIOTVarialble(string argName, object argValue)
	{
		bool result = true;
		if (SYCIO.DAServer.Write(argName, argValue) != 0)
		{
			result = false;
		}
		return result;
	}

	private string ReadSIOTVariable(string tagName)
	{
		return SYCIO.DAServer.Read(tagName);
	}
}
