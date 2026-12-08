using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

namespace SCMSExplorer.Pages.Puppages;

public class CanBusHelper
{
	private const string PATTERN = "([^A-Fa-f0-9]|\\s+?)+";

	public static List<string> BitNos = new List<string> { "0", "1", "2", "3", "4", "5", "6", "7" };

	public const string NORMAL_FRAME = "标准帧";

	public const string EXTEND_FRAME = "扩展帧";

	public const int MAX_NORMAL_ID = 2047;

	public const int MAX_EXTEND_ID = 536870911;

	public static bool IsHexadecimal(string str)
	{
		return !Regex.IsMatch(str, "([^A-Fa-f0-9]|\\s+?)+");
	}

	public static bool AddressSeparator(string address, out string nodeID, out string byteNo, out string bitNo)
	{
		nodeID = null;
		byteNo = null;
		bitNo = null;
		string[] array = address.Split(';');
		if (array.Length >= 2)
		{
			string[] array2 = array[0].Split(':');
			if (array2.Length >= 2)
			{
				nodeID = array2[1];
				string[] array3 = array[1].Split(':');
				if (array3.Length >= 2)
				{
					string[] array4 = array3[1].Split('.');
					byteNo = array4[0];
					if (array4.Length >= 2)
					{
						bitNo = array4[1];
					}
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	public static bool ValidateNodeID(string frameType, string nodeId, out int value)
	{
		value = 0;
		if (!IsHexadecimal(nodeId))
		{
			return false;
		}
		if (!int.TryParse(nodeId, NumberStyles.AllowHexSpecifier, null, out value))
		{
			return false;
		}
		int num = int.MaxValue;
		if (!(frameType == "标准帧"))
		{
			if (frameType == "扩展帧")
			{
				num = 536870911;
			}
		}
		else
		{
			num = 2047;
		}
		if (value < 0 || value > num)
		{
			return false;
		}
		return true;
	}

	public static bool ValidateAddress(string dataType, string address, string frameType)
	{
		if (address == null)
		{
			return false;
		}
		if (!AddressSeparator(address, out var nodeID, out var byteNo, out var bitNo))
		{
			return false;
		}
		if (string.IsNullOrEmpty(nodeID) || !IsHexadecimal(nodeID) || string.IsNullOrEmpty(byteNo))
		{
			return false;
		}
		if (!ValidateNodeID(frameType, nodeID, out var _))
		{
			return false;
		}
		int num = 0;
		int num2 = 4;
		switch (dataType)
		{
		case "二进制变量":
			num2 = 7;
			if (string.IsNullOrEmpty(bitNo) || !BitNos.Contains(bitNo))
			{
				return false;
			}
			break;
		case "有符号8位整型":
		case "无符号8位整型":
			num2 = 7;
			break;
		case "有符号16位整型":
		case "无符号16位整型":
			num2 = 6;
			break;
		}
		if (int.TryParse(byteNo, out var result))
		{
			if (result < num || result > num2)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public static string IncreasingAddress(string address, string frameType, int length = 1)
	{
		if (address == null)
		{
			return address;
		}
		if (!AddressSeparator(address, out var nodeID, out var byteNo, out var bitNo) || string.IsNullOrEmpty(nodeID) || string.IsNullOrEmpty(byteNo))
		{
			return address;
		}
		if (!ValidateNodeID(frameType, nodeID, out var value))
		{
			return address;
		}
		nodeID = (++value).ToString("X");
		string text = (string.IsNullOrEmpty(bitNo) ? null : ("." + bitNo));
		return "节点ID:" + nodeID + ";数据字节:" + byteNo + text + ";";
	}
}
