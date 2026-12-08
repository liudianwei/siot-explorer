using System;
using System.Collections.Generic;

namespace SYC.AuthManager;

public class AuthorizationHelper
{
	public static readonly Dictionary<string, int> AuthorizationRequiredModelDic;

	public static readonly List<string> DefaultAuthorizationModels;

	public static ulong? AuthorizationValue;

	public static string AuthorizationValueBinaryString;

	public static ulong? AuthorizedPointCount;

	public const int TotalWidth = 64;

	static AuthorizationHelper()
	{
		DefaultAuthorizationModels = new List<string>();
		string[] names = Enum.GetNames(typeof(DefaultAuthorizationModelKey));
		foreach (string item in names)
		{
			DefaultAuthorizationModels.Add(item);
		}
		AuthorizationRequiredModelDic = new Dictionary<string, int>();
		names = Enum.GetNames(typeof(AuthorizationRequiredModelKey));
		foreach (string item2 in names)
		{
			AuthorizationRequiredModelDic.Add(item2, (int)Enum.Parse(typeof(AuthorizationRequiredModelKey), item2));
		}
		RefreshAuthorization();
	}

	public static void RefreshAuthorization()
	{
		if (Auth.HasAuthorizationValue)
		{
			AuthorizationValue = Auth.AuthorizationValue;
		}
		if (AuthorizationValue.HasValue)
		{
			AuthorizationValueBinaryString = Convert.ToString((long)AuthorizationValue.Value, 2).PadLeft(64, '0');
		}
		AuthorizedPointCount = GetAuthorizedPointCount();
	}

	private static ulong? GetAuthorizedPointCount()
	{
		if (!AuthorizationValue.HasValue)
		{
			return null;
		}
		ulong? res = 0uL;
		switch (AuthorizationValueBinaryString.Substring(AuthorizationValueBinaryString.Length - 3, 3))
		{
		case "000":
			res = 512uL;
			break;
		case "001":
			res = 1024uL;
			break;
		case "010":
			res = 3000uL;
			break;
		case "011":
			res = 8000uL;
			break;
		case "100":
			res = null;
			break;
		case "101":
		{
			if (ulong.TryParse(Auth.AuthorizationPoint, out var data))
			{
				res = data;
			}
			break;
		}
		default:
			res = 0uL;
			break;
		}
		return res;
	}

	public static bool CheckModuleAuthorization(string modelKey)
	{
		if (!AuthorizationValue.HasValue)
		{
			return true;
		}
		if (DefaultAuthorizationModels.Contains(modelKey))
		{
			return true;
		}
		bool isExist = AuthorizationRequiredModelDic.TryGetValue(modelKey, out var digit);
		if (!isExist)
		{
			isExist = AuthorizationRequiredModelDic.TryGetValue(AuthorizationRequiredModelKey.CSharpDevelopment.ToString(), out digit);
		}
		if (isExist)
		{
			string authorizationValueBinaryString = AuthorizationValueBinaryString;
			if (authorizationValueBinaryString[authorizationValueBinaryString.Length - digit - 1] == '1')
			{
				return true;
			}
			return false;
		}
		return false;
	}
}
