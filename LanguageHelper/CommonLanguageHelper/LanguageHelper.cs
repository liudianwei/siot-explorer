using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using Newtonsoft.Json;
using SYC.LogToFile;

namespace CommonLanguageHelper;

public class LanguageHelper
{
	public static List<DataItemJson> MultiLanguageList { get; set; }

	public static string FindResource(string resource)
	{
		try
		{
			object item = Application.Current.FindResource(resource);
			if (item != null)
			{
				return item as string;
			}
		}
		catch (Exception ex)
		{
			if (ex is ResourceReferenceKeyNotFoundException)
			{
				SYCLog.Error($"多语言文本资源字典找不到键值<{resource}>，请补充完善");
			}
			else
			{
				SYCLog.Error($"获取<{resource}>文本资源出错", ex);
			}
		}
		return resource;
	}

	public static string GetLanguage(string argLanguage, string argModule, string argField, string argFieldType, string argOrigin)
	{
		string result = argOrigin;
		DataItemJson data = MultiLanguageList.FirstOrDefault((DataItemJson l) => l.Module == argModule && l.Field == argField && l.FieldType == argFieldType && l.Origin == argOrigin);
		if (data != null)
		{
			if (argLanguage == "Main_Language_EN")
			{
				if (!string.IsNullOrEmpty(data.MultiLanguage))
				{
					result = data.MultiLanguage;
				}
			}
			else if (!string.IsNullOrEmpty(data.Chinese))
			{
				result = data.Chinese;
			}
		}
		return result;
	}

	public static Dictionary<string, string> GetLanguageDictionary(string argLanguage, string argModule, string argField, string argFieldType, string argOrigin)
	{
		Dictionary<string, string> result = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(argOrigin))
		{
			string text = argOrigin;
			DataItemJson data = MultiLanguageList.FirstOrDefault((DataItemJson l) => l.Module == argModule && l.Field == argField && l.FieldType == argFieldType && l.Origin == argOrigin);
			if (data != null)
			{
				if (argLanguage == "Main_Language_EN")
				{
					if (!string.IsNullOrEmpty(data.MultiLanguage))
					{
						text = data.MultiLanguage;
					}
				}
				else if (!string.IsNullOrEmpty(data.Chinese))
				{
					text = data.Chinese;
				}
			}
			List<string> list1 = argOrigin.Split('|').ToList();
			List<string> list2 = text.Split('|').ToList();
			int index = 0;
			int count = list2.Count;
			foreach (string item in list1)
			{
				if (index < count)
				{
					result[item] = list2[index];
				}
				else
				{
					result[item] = item;
				}
				index++;
			}
		}
		return result;
	}

	public static List<DataItemJson> ReadJson(string argPath)
	{
		try
		{
			if (File.Exists(argPath))
			{
				FileStream fs = new FileStream(argPath, FileMode.OpenOrCreate, FileAccess.Read, FileShare.ReadWrite);
				string json = new StreamReader(fs, Encoding.GetEncoding("UTF-8")).ReadToEnd().ToString();
				if (!string.IsNullOrEmpty(json))
				{
					List<DataItemJson> result = JsonConvert.DeserializeObject<List<DataItemJson>>(json);
					fs.Close();
					return result;
				}
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("从json文件读取多语言出错", exception);
		}
		return new List<DataItemJson>();
	}

	public static bool WriteJson(List<DataItemJson> argList, string argPath)
	{
		try
		{
			if (argList != null && !string.IsNullOrEmpty(argPath))
			{
				string dir = Path.GetDirectoryName(argPath);
				if (!Directory.Exists(dir))
				{
					Directory.CreateDirectory(dir);
				}
				string jsonObj = JsonConvert.SerializeObject(argList);
				File.WriteAllText(argPath, jsonObj, Encoding.GetEncoding("UTF-8"));
				return true;
			}
		}
		catch (Exception exception)
		{
			SYCLog.Error("写入多语言到json文件出错", exception);
		}
		return false;
	}
}
