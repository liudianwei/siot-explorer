using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Xml;
using Newtonsoft.Json;
using SYC.CustomMessageBox;
using SYC.LogToFile;

namespace SCMSExplorer.Common;

public class WebPublicHelper
{
	private const string PortReleaseGuid = "8875BD8E-4D5B-11DE-B2F4-691756D89593";

	public static int FindNextAvailableTCPPort(int startPort)
	{
		int num = startPort;
		bool flag = true;
		Mutex mutex = new Mutex(initiallyOwned: false, "Global/" + "8875BD8E-4D5B-11DE-B2F4-691756D89593");
		mutex.WaitOne();
		try
		{
			IPEndPoint[] activeTcpListeners = IPGlobalProperties.GetIPGlobalProperties().GetActiveTcpListeners();
			do
			{
				if (!flag)
				{
					num++;
					flag = true;
				}
				IPEndPoint[] array = activeTcpListeners;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].Port == num)
					{
						flag = false;
						break;
					}
				}
			}
			while (!flag && num < 65535);
			if (!flag)
			{
				throw new ApplicationException("Not able to find a free TCP port.");
			}
			return num;
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}

	public static List<string> GetLocalIpAddress(string netType)
	{
		IPAddress[] hostAddresses = Dns.GetHostAddresses(Dns.GetHostName());
		List<string> list = new List<string>();
		if (netType == string.Empty)
		{
			for (int i = 0; i < hostAddresses.Length; i++)
			{
				list.Add(hostAddresses[i].ToString());
			}
		}
		else
		{
			for (int j = 0; j < hostAddresses.Length; j++)
			{
				if (hostAddresses[j].AddressFamily.ToString() == netType)
				{
					list.Add(hostAddresses[j].ToString());
				}
			}
		}
		return list;
	}

	public static void CopyFolder(string strFromPath, string strToPath)
	{
		if (!Directory.Exists(strFromPath))
		{
			Directory.CreateDirectory(strFromPath);
		}
		string text = strFromPath.Substring(strFromPath.LastIndexOf("\\") + 1, strFromPath.Length - strFromPath.LastIndexOf("\\") - 1);
		if (!Directory.Exists(strToPath + "\\" + text))
		{
			Directory.CreateDirectory(strToPath + "\\" + text);
		}
		string[] files = Directory.GetFiles(strFromPath);
		for (int i = 0; i < files.Length; i++)
		{
			string text2 = files[i].Substring(files[i].LastIndexOf("\\") + 1, files[i].Length - files[i].LastIndexOf("\\") - 1);
			File.Copy(files[i], strToPath + "\\" + text + "\\" + text2, overwrite: true);
		}
		DirectoryInfo[] directories = new DirectoryInfo(strFromPath).GetDirectories();
		for (int j = 0; j < directories.Length; j++)
		{
			CopyFolder(strFromPath + "\\" + directories[j].ToString(), strToPath + "\\" + text);
		}
	}

	public static bool EditFile(int curLine, string newLineValue, string patch)
	{
		try
		{
			FileStream fileStream = new FileStream(patch, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(fileStream, Encoding.GetEncoding("utf-8"));
			string text = streamReader.ReadLine();
			StringBuilder stringBuilder = new StringBuilder();
			int num = 1;
			while (text != null)
			{
				stringBuilder.Append(text + "\r\n");
				if (num != curLine - 1)
				{
					text = streamReader.ReadLine();
				}
				else
				{
					streamReader.ReadLine();
					text = newLineValue;
				}
				num++;
			}
			streamReader.Close();
			fileStream.Close();
			StreamWriter streamWriter = new StreamWriter(new FileStream(patch, FileMode.Open, FileAccess.Write));
			streamWriter.Write(stringBuilder.ToString());
			streamWriter.Close();
			fileStream.Close();
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("拷贝资源文件到服务器出错！");
			SYCLog.Error("拷贝资源文件到服务器出现异常(EditFile())", exception);
			return false;
		}
		return true;
	}

	public static bool EditConfig(string congigpath, string nodeName, string nodeValue)
	{
		bool result = false;
		try
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			XmlReader xmlReader = XmlReader.Create(congigpath, xmlReaderSettings);
			xmlDocument.Load(xmlReader);
			foreach (XmlElement childNode in xmlDocument.SelectSingleNode("configuration").SelectSingleNode("appSettings").ChildNodes)
			{
				if (childNode.GetAttribute("key") == nodeName)
				{
					childNode.SetAttribute("value", nodeValue);
					result = true;
					break;
				}
			}
			xmlReader.Close();
			xmlDocument.Save(congigpath);
			return result;
		}
		catch (Exception exception)
		{
			SYCMessageBox.Show("WebApi配置文件出错！");
			SYCLog.Error("设置当前项目为运行项目出现异常(SetRunningProject_SetXml())", exception);
			return result;
		}
	}

	public static string BrushToJson(Brush brush)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (brush == null)
		{
			dictionary.Add("ColorType", "SolidColor");
			dictionary.Add("Data", new Dictionary<string, string> { 
			{
				"Color",
				Brushes.Transparent.ToString()
			} });
		}
		else if (brush is SolidColorBrush)
		{
			dictionary.Add("ColorType", "SolidColor");
			dictionary.Add("Data", new Dictionary<string, string> { 
			{
				"Color",
				brush.ToString()
			} });
		}
		else if (brush is LinearGradientBrush)
		{
			LinearGradientBrush linearGradientBrush = brush as LinearGradientBrush;
			List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
			foreach (GradientStop item2 in linearGradientBrush.GradientStops.OrderBy((GradientStop p) => p.Offset))
			{
				Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
				dictionary2.Add("Color", $"#{item2.Color.R:X2}{item2.Color.G:X2}{item2.Color.B:X2}{item2.Color.A:X2}");
				dictionary2.Add("Offset", item2.Offset);
				Dictionary<string, object> item = dictionary2;
				list.Add(item);
			}
			dictionary.Add("ColorType", "LinearGradientColor");
			dictionary.Add("Data", new Dictionary<string, object>
			{
				{
					"Angel",
					(linearGradientBrush.RelativeTransform is RotateTransform) ? (360.0 - ((RotateTransform)linearGradientBrush.RelativeTransform).Angle) : 0.0
				},
				{ "GradientStops", list }
			});
		}
		else
		{
			dictionary.Add("ColorType", "OtherColor");
			dictionary.Add("Data", new Dictionary<string, string> { 
			{
				"Color",
				brush.ToString()
			} });
		}
		return JsonConvert.SerializeObject(dictionary, Newtonsoft.Json.Formatting.None);
	}

	public static string ShadowToJson(DropShadowEffect outerShadow, DropShadowEffect innerShadow, Thickness innerShadowThickness)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		if (outerShadow != null)
		{
			int num = (int)(Math.Cos(outerShadow.Direction * Math.PI / 180.0) * outerShadow.ShadowDepth);
			int num2 = -(int)(Math.Sin(outerShadow.Direction * Math.PI / 180.0) * outerShadow.ShadowDepth);
			string value = $"#{outerShadow.Color.R:X2}{outerShadow.Color.G:X2}{outerShadow.Color.B:X2}{(byte)(outerShadow.Opacity * 255.0):X2}";
			Dictionary<string, object> value2 = new Dictionary<string, object>
			{
				{ "OffsetX", num },
				{ "OffsetY", num2 },
				{
					"BlurRadius",
					outerShadow.BlurRadius * 0.625
				},
				{ "Color", value }
			};
			dictionary.Add("OuterShadow", value2);
		}
		if (innerShadow != null)
		{
			int num3 = (int)(innerShadowThickness.Left - innerShadowThickness.Right);
			int num4 = (int)(innerShadowThickness.Top - innerShadowThickness.Bottom);
			if (num3 != 0)
			{
				num3 = ((Math.Abs(num3 / 10) < 5) ? (num3 / Math.Abs(num3) * 5) : (num3 / 10));
			}
			if (num4 != 0)
			{
				num4 = ((Math.Abs(num4 / 10) < 5) ? (num4 / Math.Abs(num4) * 5) : (num4 / 10));
			}
			double num5 = innerShadow.BlurRadius / 3.0 * ((innerShadow.BlurRadius / 25.0 < 1.0) ? 1.0 : (innerShadow.BlurRadius / 25.0)) + 5.0;
			double num6 = ((Math.Abs(num3) > Math.Abs(num4)) ? ((double)Math.Abs(num3) / 10.0) : ((double)Math.Abs(num4))) / 10.0;
			double num7 = innerShadow.Opacity;
			if (num7 != 0.0)
			{
				num7 = (innerShadow.Opacity + num6) / 2.0 + num5 / 300.0;
				if (num7 > 1.0)
				{
					num7 = 1.0;
				}
				num7 *= (Math.Abs(2.0 - num7 / 0.5) - 1.0) / 2.0 + 1.0;
			}
			if ((num3 != 0 || num4 != 0) && num5 > 17.0)
			{
				double num8 = (num5 - 17.0) / 121.0;
				num5 = 17.0 + num8 * 9.0;
			}
			string value3 = $"#{innerShadow.Color.R:X2}{innerShadow.Color.G:X2}{innerShadow.Color.B:X2}{(byte)(num7 * 255.0):X2}";
			Dictionary<string, object> value4 = new Dictionary<string, object>
			{
				{ "OffsetX", num3 },
				{ "OffsetY", num4 },
				{ "BlurRadius", num5 },
				{ "Color", value3 }
			};
			dictionary.Add("InnerShadow", value4);
		}
		return JsonConvert.SerializeObject(dictionary, Newtonsoft.Json.Formatting.None);
	}

	public static string ReadNginxConf(int curLine, string patch)
	{
		try
		{
			FileStream fileStream = new FileStream(patch, FileMode.Open, FileAccess.Read);
			StreamReader streamReader = new StreamReader(fileStream, Encoding.GetEncoding("utf-8"));
			string text = streamReader.ReadLine();
			string result = string.Empty;
			new StringBuilder();
			int num = 1;
			while (text != null)
			{
				if (num != curLine - 1)
				{
					text = streamReader.ReadLine();
				}
				else
				{
					result = streamReader.ReadLine();
				}
				num++;
			}
			streamReader.Close();
			fileStream.Close();
			return result;
		}
		catch (Exception exception)
		{
			SYCLog.Error("读取nginx nginx.conf文件（ReadNginxConf）异常", exception);
			return "";
		}
	}

	public static string ReadWebapiConfig(string congigpath, string nodeName)
	{
		try
		{
			string result = string.Empty;
			XmlDocument xmlDocument = new XmlDocument();
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			XmlReader xmlReader = XmlReader.Create(congigpath, xmlReaderSettings);
			xmlDocument.Load(xmlReader);
			foreach (XmlElement childNode in xmlDocument.SelectSingleNode("configuration").SelectSingleNode("appSettings").ChildNodes)
			{
				if (childNode.GetAttribute("key") == nodeName)
				{
					result = childNode.GetAttribute("value");
					break;
				}
			}
			xmlReader.Close();
			xmlDocument.Save(congigpath);
			return result;
		}
		catch (Exception exception)
		{
			SYCLog.Error("读取webapi config文件（ReadWebapiConfig）异常", exception);
			return "";
		}
	}

	public static bool PortInUse(int port)
	{
		bool result = false;
		IPGlobalProperties iPGlobalProperties = IPGlobalProperties.GetIPGlobalProperties();
		IPEndPoint[] activeTcpListeners = iPGlobalProperties.GetActiveTcpListeners();
		for (int i = 0; i < activeTcpListeners.Length; i++)
		{
			if (activeTcpListeners[i].Port == port)
			{
				return true;
			}
		}
		activeTcpListeners = iPGlobalProperties.GetActiveUdpListeners();
		for (int i = 0; i < activeTcpListeners.Length; i++)
		{
			if (activeTcpListeners[i].Port == port)
			{
				return true;
			}
		}
		return result;
	}
}
