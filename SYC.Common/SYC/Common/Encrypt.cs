using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SYC.Common;

public static class Encrypt
{
	private const string m_desKey = "SYCheng";

	private static byte[] m_keys = new byte[8] { 18, 52, 86, 120, 144, 171, 205, 239 };

	public static string MD5Encrypt16(string password)
	{
		return BitConverter.ToString(new MD5CryptoServiceProvider().ComputeHash(Encoding.Default.GetBytes(password)), 4, 8).Replace("-", "");
	}

	public static string MD5Encrypt32(string password)
	{
		string pwd = "";
		byte[] s = MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(password));
		for (int i = 0; i < s.Length; i++)
		{
			pwd += s[i].ToString("X");
		}
		return pwd;
	}

	public static string MD5Encrypt64(string password)
	{
		return Convert.ToBase64String(MD5.Create().ComputeHash(Encoding.UTF8.GetBytes(password)));
	}

	private static byte[] GetDesKey()
	{
		string result = string.Empty;
		if (string.IsNullOrEmpty("SYCheng"))
		{
			result = result.PadRight(8, '0');
		}
		else
		{
			result = (("SYCheng".Length < 0) ? "SYCheng".PadRight(8, '0') : "SYCheng".Substring(0, 8));
		}
		return Encoding.UTF8.GetBytes(result);
	}

	public static string DESCryptoEncrypt(string targetValue, string key)
	{
		if (string.IsNullOrEmpty(targetValue))
		{
			return string.Empty;
		}
		StringBuilder returnValue = new StringBuilder();
		DESCryptoServiceProvider des = new DESCryptoServiceProvider();
		byte[] inputByteArray = Encoding.Default.GetBytes(targetValue);
		des.Key = GetDesKey();
		des.IV = m_keys;
		MemoryStream memoryStream = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(memoryStream, des.CreateEncryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(inputByteArray, 0, inputByteArray.Length);
		cryptoStream.FlushFinalBlock();
		byte[] array = memoryStream.ToArray();
		foreach (byte b in array)
		{
			returnValue.AppendFormat("{0:X2}", b);
		}
		return returnValue.ToString();
	}

	public static string DESCryptoDecrypt(string targetValue, string key)
	{
		if (string.IsNullOrEmpty(targetValue))
		{
			return string.Empty;
		}
		DESCryptoServiceProvider des = new DESCryptoServiceProvider();
		int len = targetValue.Length / 2;
		byte[] inputByteArray = new byte[len];
		for (int x = 0; x < len; x++)
		{
			int i = Convert.ToInt32(targetValue.Substring(x * 2, 2), 16);
			inputByteArray[x] = (byte)i;
		}
		des.Key = GetDesKey();
		des.IV = m_keys;
		MemoryStream ms = new MemoryStream();
		CryptoStream cryptoStream = new CryptoStream(ms, des.CreateDecryptor(), CryptoStreamMode.Write);
		cryptoStream.Write(inputByteArray, 0, inputByteArray.Length);
		cryptoStream.FlushFinalBlock();
		return Encoding.Default.GetString(ms.ToArray());
	}
}
