using System;
using System.Collections.Generic;

namespace SYC.EncryptedSoftHelper;

public class SerialNumberUtils
{
	private const string m_txt = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

	public static string MakeSericeNumber(string argData, string argRandomNumber)
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty(argData))
		{
			return result;
		}
		if (string.IsNullOrEmpty(argRandomNumber))
		{
			return result;
		}
		if (argData.Length != argRandomNumber.Length)
		{
			return result;
		}
		int length = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".Length;
		Dictionary<char, int> dic = new Dictionary<char, int>();
		if (dic.Count == 0)
		{
			for (int i = 0; i < length; i++)
			{
				dic.Add("0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"[i], i);
			}
		}
		string[] array = argData.Split('-');
		foreach (string item in array)
		{
			string part = string.Empty;
			for (int k = 0; k < item.Length; k++)
			{
				int index = dic[item[k]] + Convert.ToInt32(argRandomNumber[k]);
				if (index >= length)
				{
					index -= length;
				}
				foreach (KeyValuePair<char, int> item2 in dic)
				{
					if (item2.Value.Equals(index))
					{
						part += item2.Key;
					}
				}
			}
			result = ((!string.IsNullOrEmpty(result)) ? $"{result}-{part}" : part);
		}
		return result;
	}

	public static string MakeRandomNumber(int argLength)
	{
		string result = "";
		Random random = new Random();
		for (int i = 0; i < argLength; i++)
		{
			result += random.Next(9);
		}
		return result;
	}

	public static string GetSericeNumberData(string argSericeNumber, string argRandomNumber)
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty(argSericeNumber))
		{
			return result;
		}
		if (string.IsNullOrEmpty(argRandomNumber))
		{
			return result;
		}
		if (argSericeNumber.Length != argRandomNumber.Length)
		{
			return result;
		}
		int length = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".Length;
		Dictionary<char, int> dic = new Dictionary<char, int>();
		if (dic.Count == 0)
		{
			for (int i = 0; i < length; i++)
			{
				dic.Add("0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ"[i], i);
			}
		}
		string[] array = argSericeNumber.Split('-');
		foreach (string item in array)
		{
			string part = string.Empty;
			for (int k = 0; k < item.Length; k++)
			{
				int index = dic[item[k]] - Convert.ToInt32(argRandomNumber[k]);
				if (index < 0)
				{
					index += length;
				}
				foreach (KeyValuePair<char, int> item2 in dic)
				{
					if (item2.Value.Equals(index))
					{
						part += item2.Key;
					}
				}
			}
			result = ((!string.IsNullOrEmpty(result)) ? $"{result}-{part}" : part);
		}
		return result;
	}
}
