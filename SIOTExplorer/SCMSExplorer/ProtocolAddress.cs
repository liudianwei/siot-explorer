using System;
using System.Linq;
using System.Text.RegularExpressions;
using ProtocalManagement;
using SCMSExplorer.Pages.Puppages;

namespace SCMSExplorer;

public class ProtocolAddress
{
	public static bool ValidateAddress(string argProtocalName, string argDataType, string argDataAddress, int argDataLength, string argSupplier, string argModel)
	{
		return ProtocalManagementHelper.Instance.IsProtocalAddressValidate(argProtocalName, argDataAddress);
	}

	public static bool ValidateAddressOld(string argProtocalName, string argDataType, string argDataAddress, int argDataLength, string argSupplier, string argModel)
	{
		bool result = false;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		if (argProtocalName == "S7_TCP")
		{
			if (argModel != "S7-200Smart")
			{
				switch (argDataType)
				{
				case "二进制变量":
				{
					bool flag15 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBX\\d{1,5}\\.[0-7]{1}?$");
					flag = Regex.IsMatch(argDataAddress, "^M[0-9]{1}\\d{0,4}\\.[0-7]{1}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^I[0-9]{1}\\d{0,4}\\.[0-7]{1}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^Q[0-9]{1}\\d{0,4}\\.[0-7]{1}?$");
					result = flag15 | flag | flag2 | flag3;
					break;
				}
				case "有符号8位整型":
				case "无符号8位整型":
				{
					bool flag12 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBB\\d{1,5}?$");
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					result = flag12 | flag | flag2 | flag3;
					break;
				}
				case "有符号16位整型":
				case "无符号16位整型":
				{
					bool flag16 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBW\\d{1,5}?$");
					flag = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					result = flag16 | flag | flag2 | flag3;
					break;
				}
				case "有符号32位整型":
				case "无符号32位整型":
				case "定时器":
				case "F32位浮点数IEEE754":
				{
					bool flag21 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBD\\d{1,5}?$");
					flag = Regex.IsMatch(argDataAddress, "^MD[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^ID[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QD[0-9]{1}\\d{0,4}?$");
					result = flag21 | flag | flag2 | flag3;
					break;
				}
				case "有符号64位整型":
				case "无符号64位整型":
				case "F64位浮点数IEEE754":
				case "日期":
				case "时间":
				case "日期时间":
				{
					bool flag13 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBB\\d{1,5}?$");
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					bool flag5 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBW\\d{1,5}?$");
					bool flag6 = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					bool flag7 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					bool flag8 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					bool flag14 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBD\\d{1,5}?$");
					bool flag9 = Regex.IsMatch(argDataAddress, "^MD[0-9]{1}\\d{0,4}?$");
					bool flag10 = Regex.IsMatch(argDataAddress, "^ID[0-9]{1}\\d{0,4}?$");
					bool flag11 = Regex.IsMatch(argDataAddress, "^QD[0-9]{1}\\d{0,4}?$");
					result = flag13 | flag | flag2 | flag3 | flag5 | flag6 | flag7 | flag8 | flag14 | flag9 | flag10 | flag11;
					break;
				}
				case "文本变量8位字符集":
				{
					bool flag17 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBB\\d{1,5}?$");
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					bool flag18 = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					bool flag19 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					bool flag20 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					result = flag17 | flag | flag2 | flag3 | flag18 | flag19 | flag20;
					break;
				}
				default:
					result = false;
					break;
				case "文本变量16位字符集":
				{
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					bool flag5 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBW\\d{1,5}?$");
					bool flag6 = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					bool flag7 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					bool flag8 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					bool flag9 = Regex.IsMatch(argDataAddress, "^MD[0-9]{1}\\d{0,4}?$");
					bool flag10 = Regex.IsMatch(argDataAddress, "^ID[0-9]{1}\\d{0,4}?$");
					bool flag11 = Regex.IsMatch(argDataAddress, "^QD[0-9]{1}\\d{0,4}?$");
					result = flag | flag2 | flag3 | flag5 | flag6 | flag7 | flag8 | flag9 | flag10 | flag11;
					break;
				}
				case "字符串":
				case "宽字符串":
				{
					bool flag4 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBB\\d{1,5}?$");
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					bool flag5 = Regex.IsMatch(argDataAddress, "^DB[1-9]{1}\\d{0,4}\\.DBW\\d{1,5}?$");
					bool flag6 = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					bool flag7 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					bool flag8 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					bool flag9 = Regex.IsMatch(argDataAddress, "^MD[0-9]{1}\\d{0,4}?$");
					bool flag10 = Regex.IsMatch(argDataAddress, "^ID[0-9]{1}\\d{0,4}?$");
					bool flag11 = Regex.IsMatch(argDataAddress, "^QD[0-9]{1}\\d{0,4}?$");
					result = flag4 | flag | flag2 | flag3 | flag5 | flag6 | flag7 | flag8 | flag9 | flag10 | flag11;
					break;
				}
				}
			}
			else
			{
				switch (argDataType)
				{
				case "二进制变量":
				{
					bool flag33 = Regex.IsMatch(argDataAddress, "^V[0-9]{1}\\d{0,4}\\.[0-7]{1}?$");
					flag = Regex.IsMatch(argDataAddress, "^M[0-9]{1}\\d{0,4}\\.[0-7]{1}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^I[0-9]{1}\\d{0,4}\\.[0-7]{1}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^Q[0-9]{1}\\d{0,4}\\.[0-7]{1}?$");
					result = flag33 | flag | flag2 | flag3;
					break;
				}
				case "有符号8位整型":
				case "无符号8位整型":
				{
					bool flag30 = Regex.IsMatch(argDataAddress, "^VB[0-9]{1}\\d{0,4}?$");
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					result = flag30 | flag | flag2 | flag3;
					break;
				}
				case "有符号16位整型":
				case "无符号16位整型":
				{
					bool flag34 = Regex.IsMatch(argDataAddress, "^VW[0-9]{1}\\d{0,4}?$");
					flag = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					result = flag34 | flag | flag2 | flag3;
					break;
				}
				case "有符号32位整型":
				case "无符号32位整型":
				case "定时器":
				case "F32位浮点数IEEE754":
				{
					bool flag39 = Regex.IsMatch(argDataAddress, "^VD[0-9]{1}\\d{0,4}?$");
					flag = Regex.IsMatch(argDataAddress, "^MD[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^ID[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QD[0-9]{1}\\d{0,4}?$");
					result = flag39 | flag | flag2 | flag3;
					break;
				}
				case "有符号64位整型":
				case "无符号64位整型":
				case "F64位浮点数IEEE754":
				case "日期":
				case "时间":
				case "日期时间":
				{
					bool flag31 = Regex.IsMatch(argDataAddress, "^VB[0-9]{1}\\d{0,4}?$");
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					bool flag23 = Regex.IsMatch(argDataAddress, "^VW[0-9]{1}\\d{0,4}?$");
					bool flag24 = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					bool flag25 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					bool flag26 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					bool flag32 = Regex.IsMatch(argDataAddress, "^VD[0-9]{1}\\d{0,4}?$");
					bool flag27 = Regex.IsMatch(argDataAddress, "^MD[0-9]{1}\\d{0,4}?$");
					bool flag28 = Regex.IsMatch(argDataAddress, "^ID[0-9]{1}\\d{0,4}?$");
					bool flag29 = Regex.IsMatch(argDataAddress, "^QD[0-9]{1}\\d{0,4}?$");
					result = flag31 | flag | flag2 | flag3 | flag23 | flag24 | flag25 | flag26 | flag32 | flag27 | flag28 | flag29;
					break;
				}
				case "文本变量8位字符集":
				{
					bool flag35 = Regex.IsMatch(argDataAddress, "^VB[0-9]{1}\\d{0,4}?$");
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					bool flag36 = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					bool flag37 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					bool flag38 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					result = flag35 | flag | flag2 | flag3 | flag36 | flag37 | flag38;
					break;
				}
				default:
					result = false;
					break;
				case "文本变量16位字符集":
				{
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					bool flag23 = Regex.IsMatch(argDataAddress, "^VW[0-9]{1}\\d{0,4}?$");
					bool flag24 = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					bool flag25 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					bool flag26 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					bool flag27 = Regex.IsMatch(argDataAddress, "^MD[0-9]{1}\\d{0,4}?$");
					bool flag28 = Regex.IsMatch(argDataAddress, "^ID[0-9]{1}\\d{0,4}?$");
					bool flag29 = Regex.IsMatch(argDataAddress, "^QD[0-9]{1}\\d{0,4}?$");
					result = flag | flag2 | flag3 | flag23 | flag24 | flag25 | flag26 | flag27 | flag28 | flag29;
					break;
				}
				case "字符串":
				case "宽字符串":
				{
					bool flag22 = Regex.IsMatch(argDataAddress, "^VB[0-9]{1}\\d{0,4}?$");
					flag = Regex.IsMatch(argDataAddress, "^MB[0-9]{1}\\d{0,4}?$");
					flag2 = Regex.IsMatch(argDataAddress, "^IB[0-9]{1}\\d{0,4}?$");
					flag3 = Regex.IsMatch(argDataAddress, "^QB[0-9]{1}\\d{0,4}?$");
					bool flag23 = Regex.IsMatch(argDataAddress, "^VW[0-9]{1}\\d{0,4}?$");
					bool flag24 = Regex.IsMatch(argDataAddress, "^MW[0-9]{1}\\d{0,4}?$");
					bool flag25 = Regex.IsMatch(argDataAddress, "^IW[0-9]{1}\\d{0,4}?$");
					bool flag26 = Regex.IsMatch(argDataAddress, "^QW[0-9]{1}\\d{0,4}?$");
					bool flag27 = Regex.IsMatch(argDataAddress, "^MD[0-9]{1}\\d{0,4}?$");
					bool flag28 = Regex.IsMatch(argDataAddress, "^ID[0-9]{1}\\d{0,4}?$");
					bool flag29 = Regex.IsMatch(argDataAddress, "^QD[0-9]{1}\\d{0,4}?$");
					result = flag22 | flag | flag2 | flag3 | flag23 | flag24 | flag25 | flag26 | flag27 | flag28 | flag29;
					break;
				}
				}
			}
		}
		else if (argProtocalName == "Modbus_TCP" || argProtocalName == "Modbus_Serial")
		{
			if (Regex.IsMatch(argDataAddress, "^[0134][0-9.]{5,8}$"))
			{
				string text = argDataAddress.Substring(0, 1);
				string text2 = argDataAddress.Substring(1, argDataAddress.Length - 1);
				result = true;
				switch (text)
				{
				case "0":
				case "1":
				{
					if (argDataType != "二进制变量")
					{
						result = false;
					}
					if (text2.Length != 5)
					{
						result = false;
					}
					if (uint.TryParse(text2, out var result4))
					{
						if (result4 < 1 || result4 > 65536)
						{
							result = false;
						}
					}
					else
					{
						result = false;
					}
					break;
				}
				case "3":
				case "4":
					switch (argDataType)
					{
					case "二进制变量":
					{
						string[] array = text2.Split('.');
						if (array.Count() != 2)
						{
							return false;
						}
						if (array[0].Length != 5)
						{
							result = false;
						}
						int num = int.Parse(array[0]);
						if (num <= 0 || num >= 65536)
						{
							return false;
						}
						int num2 = int.Parse(array[1]);
						if (num2 < 0 || num2 > 15)
						{
							return false;
						}
						break;
					}
					case "字符串":
					case "宽字符串":
					case "文本变量8位字符集":
					case "文本变量16位字符集":
					{
						if (text2.Length != 5)
						{
							result = false;
						}
						if (uint.TryParse(text2, out var result3))
						{
							if (result3 < 1 || result3 > 65536)
							{
								return false;
							}
							switch (argDataType)
							{
							case "字符串":
							{
								int num7 = 1;
								int num8 = 248;
								if (argDataLength < num7 || argDataLength > num8)
								{
									return false;
								}
								break;
							}
							case "宽字符串":
							{
								int num5 = 1;
								int num6 = 123;
								if (argDataLength < num5 || argDataLength > num6)
								{
									return false;
								}
								break;
							}
							case "文本变量8位字符集":
							{
								int num9 = 1;
								int num10 = 250;
								if (argDataLength < num9 || argDataLength > num10)
								{
									return false;
								}
								break;
							}
							case "文本变量16位字符集":
							{
								int num3 = 1;
								int num4 = 125;
								if (argDataLength < num3 || argDataLength > num4)
								{
									return false;
								}
								break;
							}
							}
							if (argSupplier == "Schneider")
							{
								switch (argDataType)
								{
								case "字符串":
								{
									double num15 = Math.Ceiling((double)argDataLength / 2.0);
									double num16 = 65535.0 - num15 + 1.0;
									if ((double)result3 > num16)
									{
										return false;
									}
									break;
								}
								case "宽字符串":
								{
									int num12 = 65535 - argDataLength + 2;
									if (result3 > num12)
									{
										return false;
									}
									break;
								}
								case "文本变量8位字符集":
								{
									double num13 = Math.Ceiling((double)argDataLength / 2.0);
									double num14 = 65535.0 - num13;
									if ((double)result3 > num14)
									{
										return false;
									}
									break;
								}
								case "文本变量16位字符集":
								{
									int num11 = 65535 - argDataLength;
									if (result3 > num11)
									{
										return false;
									}
									break;
								}
								}
								break;
							}
							switch (argDataType)
							{
							case "字符串":
							case "文本变量8位字符集":
							{
								double num18 = Math.Ceiling((double)argDataLength / 2.0);
								double num19 = 65535.0 - num18;
								if ((double)result3 > num19)
								{
									return false;
								}
								break;
							}
							case "宽字符串":
							case "文本变量16位字符集":
							{
								int num17 = 65535 - argDataLength;
								if (result3 > num17)
								{
									return false;
								}
								break;
							}
							}
						}
						else
						{
							result = false;
						}
						break;
					}
					default:
					{
						if (text2.Length != 5)
						{
							result = false;
						}
						if (uint.TryParse(text2, out var result2))
						{
							if (result2 < 1 || result2 > 65536)
							{
								result = false;
							}
						}
						else
						{
							result = false;
						}
						break;
					}
					}
					break;
				default:
					result = false;
					break;
				}
			}
			else
			{
				result = false;
			}
		}
		else
		{
			if (argProtocalName == "OPC_DA" || argProtocalName == "OPC_UA" || argProtocalName == "EtherNet/IP_CIP")
			{
				return true;
			}
			switch (argProtocalName)
			{
			case "MC3E_Binary_Ethernet":
			{
				if (argDataAddress.Length < 2)
				{
					result = false;
					break;
				}
				bool flag40 = false;
				bool flag41 = false;
				bool flag42 = false;
				bool flag43 = false;
				bool flag44 = false;
				bool flag45 = false;
				bool flag46 = false;
				bool flag47 = false;
				bool flag48 = false;
				bool flag49 = false;
				bool flag50 = false;
				if (argDataType == "二进制变量")
				{
					flag40 = Regex.IsMatch(argDataAddress, "^X[0-9a-fA-F]+$");
					flag41 = Regex.IsMatch(argDataAddress, "^Y[0-9a-fA-F]+$");
					flag42 = Regex.IsMatch(argDataAddress, "^M[0-9]+$");
					flag43 = Regex.IsMatch(argDataAddress, "^TS[0-9]+$");
					flag44 = Regex.IsMatch(argDataAddress, "^TC[0-9]+$");
					flag45 = Regex.IsMatch(argDataAddress, "^CS[0-9]+$");
					flag46 = Regex.IsMatch(argDataAddress, "^CC[0-9]+$");
					flag47 = Regex.IsMatch(argDataAddress, "^D[0-9]+\\.[0-9a-fA-F]{1}$");
					flag48 = Regex.IsMatch(argDataAddress, "^TN[0-9]+\\.[0-9a-fA-F]{1}$");
					flag49 = Regex.IsMatch(argDataAddress, "^CN[0-9]+\\.[0-9a-fA-F]{1}$");
					flag50 = Regex.IsMatch(argDataAddress, "^W[0-9a-fA-F]+\\.[0-9a-fA-F]{1}$");
				}
				else
				{
					flag47 = Regex.IsMatch(argDataAddress, "^D[0-9]+$");
					flag48 = Regex.IsMatch(argDataAddress, "^TN[0-9]+$");
					flag49 = Regex.IsMatch(argDataAddress, "^CN[0-9]+$");
					flag50 = Regex.IsMatch(argDataAddress, "^W[0-9a-fA-F]+$");
				}
				if (flag40 || flag41 || flag42 || flag47 || flag50 || flag43 || flag44 || flag45 || flag46 || flag48 || flag49)
				{
					result = true;
				}
				break;
			}
			case "MCA1E_Binary_Ethernet":
			{
				if (argDataAddress.Length < 2)
				{
					result = false;
					break;
				}
				bool flag51 = false;
				bool flag52 = false;
				bool flag53 = false;
				bool flag54 = false;
				bool flag55 = false;
				bool flag56 = false;
				bool flag57 = false;
				bool flag58 = false;
				bool flag59 = false;
				bool flag60 = false;
				if (argDataType == "二进制变量")
				{
					flag51 = Regex.IsMatch(argDataAddress, "^X[0-7]+$");
					flag52 = Regex.IsMatch(argDataAddress, "^Y[0-7]+$");
					flag53 = Regex.IsMatch(argDataAddress, "^M[0-9]+$");
					flag54 = Regex.IsMatch(argDataAddress, "^S[0-9]+$");
					flag55 = Regex.IsMatch(argDataAddress, "^TS[0-9]+$");
					flag56 = Regex.IsMatch(argDataAddress, "^CS[0-9]+$");
					flag57 = Regex.IsMatch(argDataAddress, "^D[0-9]+\\.[0-9a-fA-F]{1}$");
					flag58 = Regex.IsMatch(argDataAddress, "^R[0-9]+\\.[0-9a-fA-F]{1}$");
					flag59 = Regex.IsMatch(argDataAddress, "^TN[0-9]+\\.[0-9a-fA-F]{1}$");
					flag60 = Regex.IsMatch(argDataAddress, "^CN[0-9]+\\.[0-9a-fA-F]{1}$");
				}
				else
				{
					flag57 = Regex.IsMatch(argDataAddress, "^D[0-9]+$");
					flag58 = Regex.IsMatch(argDataAddress, "^R[0-9]+$");
					flag59 = Regex.IsMatch(argDataAddress, "^TN[0-9]+$");
					flag60 = Regex.IsMatch(argDataAddress, "^CN[0-9]+$");
				}
				if (flag51 || flag52 || flag53 || flag54 || flag57 || flag58 || flag55 || flag56 || flag59 || flag60)
				{
					result = true;
				}
				break;
			}
			case "Fins_TCP":
			{
				if (argDataAddress.Length < 2)
				{
					result = false;
					break;
				}
				bool flag61 = false;
				bool flag62 = false;
				bool flag63 = false;
				bool flag64 = false;
				bool flag65 = false;
				bool flag66 = false;
				bool flag67 = false;
				bool flag68 = false;
				bool flag69 = false;
				bool flag70 = false;
				bool flag71 = false;
				bool flag72 = false;
				bool flag73 = false;
				bool flag74 = false;
				bool flag75 = false;
				bool flag76 = false;
				bool flag77 = false;
				bool flag78 = false;
				bool flag79 = false;
				bool flag80 = false;
				bool flag81 = false;
				bool flag82 = false;
				bool flag83 = false;
				bool flag84 = false;
				bool flag85 = false;
				bool flag86 = false;
				bool flag87 = false;
				bool flag88 = false;
				bool flag89 = false;
				bool flag90 = false;
				bool flag91 = false;
				bool flag92 = false;
				flag65 = Regex.IsMatch(argDataAddress, "^T[0-9]+$");
				if (argDataType == "二进制变量")
				{
					flag61 = Regex.IsMatch(argDataAddress, "^CIO[0-9]+\\.([0-9]|(1[0-5]))$");
					flag62 = Regex.IsMatch(argDataAddress, "^W[0-9]+\\.([0-9]|(1[0-5]))$");
					flag63 = Regex.IsMatch(argDataAddress, "^H[0-9]+\\.([0-9]|(1[0-5]))$");
					flag64 = Regex.IsMatch(argDataAddress, "^A[0-9]+\\.([0-9]|(1[0-5]))$");
					flag66 = Regex.IsMatch(argDataAddress, "^D[0-9]+\\.([0-9]|(1[0-5]))$");
					flag67 = Regex.IsMatch(argDataAddress, "^E[0-9]+\\.([0-9]|(1[0-5]))$");
					flag68 = Regex.IsMatch(argDataAddress, "^E00_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag69 = Regex.IsMatch(argDataAddress, "^E01_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag70 = Regex.IsMatch(argDataAddress, "^E02_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag71 = Regex.IsMatch(argDataAddress, "^E03_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag72 = Regex.IsMatch(argDataAddress, "^E04_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag73 = Regex.IsMatch(argDataAddress, "^E05_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag74 = Regex.IsMatch(argDataAddress, "^E06_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag75 = Regex.IsMatch(argDataAddress, "^E07_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag76 = Regex.IsMatch(argDataAddress, "^E08_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag77 = Regex.IsMatch(argDataAddress, "^E09_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag78 = Regex.IsMatch(argDataAddress, "^E0A_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag79 = Regex.IsMatch(argDataAddress, "^E0B_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag80 = Regex.IsMatch(argDataAddress, "^E0C_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag81 = Regex.IsMatch(argDataAddress, "^E0D_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag82 = Regex.IsMatch(argDataAddress, "^E0E_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag83 = Regex.IsMatch(argDataAddress, "^E0F_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag84 = Regex.IsMatch(argDataAddress, "^E10_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag85 = Regex.IsMatch(argDataAddress, "^E11_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag86 = Regex.IsMatch(argDataAddress, "^E12_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag87 = Regex.IsMatch(argDataAddress, "^E13_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag88 = Regex.IsMatch(argDataAddress, "^E14_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag89 = Regex.IsMatch(argDataAddress, "^E15_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag90 = Regex.IsMatch(argDataAddress, "^E16_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag91 = Regex.IsMatch(argDataAddress, "^E17_[0-9]+\\.([0-9]|(1[0-5]))$");
					flag92 = Regex.IsMatch(argDataAddress, "^E18_[0-9]+\\.([0-9]|(1[0-5]))$");
				}
				else
				{
					flag61 = Regex.IsMatch(argDataAddress, "^CIO[0-9]+$");
					flag62 = Regex.IsMatch(argDataAddress, "^W[0-9]+$");
					flag63 = Regex.IsMatch(argDataAddress, "^H[0-9]+$");
					flag64 = Regex.IsMatch(argDataAddress, "^A[0-9]+$");
					flag66 = Regex.IsMatch(argDataAddress, "^D[0-9]+$");
					flag67 = Regex.IsMatch(argDataAddress, "^E[0-9]+$");
					flag68 = Regex.IsMatch(argDataAddress, "^E00_[0-9]+$");
					flag69 = Regex.IsMatch(argDataAddress, "^E01_[0-9]+$");
					flag70 = Regex.IsMatch(argDataAddress, "^E02_[0-9]+$");
					flag71 = Regex.IsMatch(argDataAddress, "^E03_[0-9]+$");
					flag72 = Regex.IsMatch(argDataAddress, "^E04_[0-9]+$");
					flag73 = Regex.IsMatch(argDataAddress, "^E05_[0-9]+$");
					flag74 = Regex.IsMatch(argDataAddress, "^E06_[0-9]+$");
					flag75 = Regex.IsMatch(argDataAddress, "^E07_[0-9]+$");
					flag76 = Regex.IsMatch(argDataAddress, "^E08_[0-9]+$");
					flag77 = Regex.IsMatch(argDataAddress, "^E09_[0-9]+$");
					flag78 = Regex.IsMatch(argDataAddress, "^E0A_[0-9]+$");
					flag79 = Regex.IsMatch(argDataAddress, "^E0B_[0-9]+$");
					flag80 = Regex.IsMatch(argDataAddress, "^E0C_[0-9]+$");
					flag81 = Regex.IsMatch(argDataAddress, "^E0D_[0-9]+$");
					flag82 = Regex.IsMatch(argDataAddress, "^E0E_[0-9]+$");
					flag83 = Regex.IsMatch(argDataAddress, "^E0F_[0-9]+$");
					flag84 = Regex.IsMatch(argDataAddress, "^E10_[0-9]+$");
					flag85 = Regex.IsMatch(argDataAddress, "^E11_[0-9]+$");
					flag86 = Regex.IsMatch(argDataAddress, "^E12_[0-9]+$");
					flag87 = Regex.IsMatch(argDataAddress, "^E13_[0-9]+$");
					flag88 = Regex.IsMatch(argDataAddress, "^E14_[0-9]+$");
					flag89 = Regex.IsMatch(argDataAddress, "^E15_[0-9]+$");
					flag90 = Regex.IsMatch(argDataAddress, "^E16_[0-9]+$");
					flag91 = Regex.IsMatch(argDataAddress, "^E17_[0-9]+$");
					flag92 = Regex.IsMatch(argDataAddress, "^E18_[0-9]+$");
				}
				if (flag61 || flag62 || flag63 || flag64 || flag66 || flag65 || flag67 || flag68 || flag69 || flag70 || flag71 || flag72 || flag73 || flag74 || flag75 || flag76 || flag77 || flag78 || flag79 || flag80 || flag81 || flag82 || flag83 || flag84 || flag85 || flag86 || flag87 || flag88 || flag89 || flag90 || flag91 || flag92)
				{
					result = true;
				}
				break;
			}
			case "KV_HostLinkEth":
			{
				if (argDataAddress.Length < 2)
				{
					result = false;
					break;
				}
				bool flag93 = false;
				bool flag94 = false;
				if (argDataType == "二进制变量")
				{
					if (Regex.IsMatch(argDataAddress, "^CTH[0-1]+$") || Regex.IsMatch(argDataAddress, "^CR[0-9]+$") || Regex.IsMatch(argDataAddress, "^CTC[0-3]+$") || Regex.IsMatch(argDataAddress, "^T[0-9]+$") || Regex.IsMatch(argDataAddress, "^C[0-9]+$") || Regex.IsMatch(argDataAddress, "^MR[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^R[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^LR[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^B[0-9a-fA-F]+\\.[0-9a-fA-F]{1}$") || Regex.IsMatch(argDataAddress, "^VB[0-9a-fA-F]+\\.[0-9a-fA-F]{1}$") || Regex.IsMatch(argDataAddress, "^DM[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^EM[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^FM[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^ZF[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^W[0-9a-fA-F]+\\.[0-9a-fA-F]{1}$") || Regex.IsMatch(argDataAddress, "^TM[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^VM[0-9]+\\.[0-9]+$") || Regex.IsMatch(argDataAddress, "^CM[0-9]+\\.[0-9]+$"))
					{
						flag93 = ((!argDataAddress.Contains(".") || argDataAddress.StartsWith("VB") || argDataAddress.StartsWith("B") || argDataAddress.StartsWith("W") || int.Parse(argDataAddress.Split('.')[1]) <= 15) ? true : false);
					}
				}
				else if (Regex.IsMatch(argDataAddress, "^DM[0-9]+$") || Regex.IsMatch(argDataAddress, "^EM[0-9]+$") || Regex.IsMatch(argDataAddress, "^FM[0-9]+$") || Regex.IsMatch(argDataAddress, "^ZF[0-9]+$") || Regex.IsMatch(argDataAddress, "^W[0-9a-fA-F]+$") || Regex.IsMatch(argDataAddress, "^TM[0-9]+$") || Regex.IsMatch(argDataAddress, "^Z[0-9]+$") || Regex.IsMatch(argDataAddress, "^CM[0-9]+$") || Regex.IsMatch(argDataAddress, "^VM[0-9]+$") || Regex.IsMatch(argDataAddress, "^TRM[0-9]+$") || Regex.IsMatch(argDataAddress, "^TS[0-9]+$") || Regex.IsMatch(argDataAddress, "^TC[0-9]+$") || Regex.IsMatch(argDataAddress, "^CC[0-9]+$") || Regex.IsMatch(argDataAddress, "^CS[0-9]+$"))
				{
					flag94 = true;
				}
				if (flag94 | flag93)
				{
					result = true;
				}
				break;
			}
			case "EtherNet/IP_CIP":
			{
				string[] array2 = argDataAddress.Split(';');
				if (array2[array2.Length - 1] != "")
				{
					return false;
				}
				string[] array3 = array2;
				foreach (string text3 in array3)
				{
					if (text3 != array2[array2.Length - 1])
					{
						string[] array4 = text3.Split(':');
						if ((array4 == null || array4.Length < 2 || string.IsNullOrEmpty(array4[1])) && !(array4[0] == "标签名") && !(array4[0] == "数据类型") && !(array4[0] == "位偏移") && !(array4[0] == "字符长度"))
						{
							return false;
						}
					}
				}
				array2.SingleOrDefault((string it) => it.Contains("标签名")).Split(':');
				string text4 = array2.SingleOrDefault((string it) => it.Contains("数据类型"));
				if (text4 == null)
				{
					break;
				}
				if (text4.Split(':')[1] != argDataType)
				{
					return false;
				}
				switch (argDataType)
				{
				case "有符号16位整型":
				case "有符号32位整型":
				case "有符号8位整型":
				{
					string text5 = array2.SingleOrDefault((string it) => it.Contains("位偏移"));
					if (text5 == null)
					{
						return false;
					}
					string[] array5 = text5.Split(':');
					if (array5[1] != "不取位")
					{
						if (!int.TryParse(array5[1], out var result5) || result5 < 0)
						{
							return false;
						}
						if (argDataType == "有符号16位整型" && result5 >= 16)
						{
							return false;
						}
						if (argDataType == "有符号32位整型" && result5 >= 32)
						{
							return false;
						}
						if (argDataType == "有符号8位整型" && result5 >= 8)
						{
							return false;
						}
					}
					break;
				}
				case "字符串":
				{
					string text6 = array2.SingleOrDefault((string it) => it.Contains("字符长度"));
					if (text6 == null)
					{
						return false;
					}
					if (!int.TryParse(text6.Split(':')[1], out var result6) || result6 < 1 || result6 > 255)
					{
						return false;
					}
					break;
				}
				default:
					if (array2.Any((string it) => it.Contains("位偏移")) || array2.Any((string it) => it.Contains("字符长度")))
					{
						return false;
					}
					break;
				}
				return true;
			}
			case "AB_Micro_TCP":
			{
				if (!ABMicroTcpAddressHelper.IsAddressValidate(argDataType, argDataAddress, out var _))
				{
					return false;
				}
				return true;
			}
			case "CAN_BUS":
				return true;
			}
		}
		return result;
	}

	public static int GetAddressInterval(string argProtocalName, string argDataType)
	{
		int result = 0;
		switch (argProtocalName)
		{
		case "S7_TCP":
			switch (argDataType)
			{
			case "有符号8位整型":
			case "无符号8位整型":
			case "文本变量8位字符集":
				result = 1;
				break;
			case "有符号16位整型":
			case "无符号16位整型":
			case "文本变量16位字符集":
			case "日期":
				result = 2;
				break;
			case "有符号32位整型":
			case "无符号32位整型":
			case "F32位浮点数IEEE754":
			case "时间":
				result = 4;
				break;
			case "有符号64位整型":
			case "无符号64位整型":
			case "F64位浮点数IEEE754":
				result = 8;
				break;
			default:
				result = 1;
				break;
			}
			break;
		case "Modbus_TCP":
		case "Modbus_Serial":
			switch (argDataType)
			{
			case "有符号8位整型":
			case "无符号8位整型":
			case "有符号16位整型":
			case "无符号16位整型":
			case "日期":
				result = 1;
				break;
			case "有符号32位整型":
			case "无符号32位整型":
			case "F32位浮点数IEEE754":
			case "时间":
			case "日期时间":
				result = 2;
				break;
			case "有符号64位整型":
			case "无符号64位整型":
			case "F64位浮点数IEEE754":
				result = 4;
				break;
			default:
				result = 1;
				break;
			}
			break;
		}
		return result;
	}
}
