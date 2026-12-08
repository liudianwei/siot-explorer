using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;

namespace SCMSExplorer;

public static class LibHelper
{
	private static string m_AssemblyDirectory;

	public static string AssemblyDirectory
	{
		get
		{
			if (m_AssemblyDirectory == null)
			{
				return m_AssemblyDirectory = Path.GetDirectoryName(Uri.UnescapeDataString(new UriBuilder(Assembly.GetExecutingAssembly().CodeBase).Path));
			}
			return m_AssemblyDirectory;
		}
	}

	public static PropertyInfo GetPropertyInfo<TSource>(this TSource source, Expression<Func<TSource, object>> propertyLambda) where TSource : class
	{
		MemberExpression memberExpression = null;
		if (propertyLambda.Body is UnaryExpression unaryExpression)
		{
			memberExpression = unaryExpression.Operand as MemberExpression;
		}
		else if (propertyLambda.Body is MemberExpression memberExpression2)
		{
			memberExpression = memberExpression2;
		}
		if (memberExpression == null)
		{
			throw new ArgumentException($"Expression '{propertyLambda.ToString()}' refers to a method, not a property.");
		}
		PropertyInfo propertyInfo = memberExpression.Member as PropertyInfo;
		if (propertyInfo == null)
		{
			throw new ArgumentException($"Expression '{propertyLambda.ToString()}' refers to a field, not a property.");
		}
		Type typeFromHandle = typeof(TSource);
		if (typeFromHandle != propertyInfo.ReflectedType && !typeFromHandle.IsSubclassOf(propertyInfo.ReflectedType))
		{
			throw new ArgumentException($"Expresion '{propertyLambda.ToString()}' refers to a property that is not from type {typeFromHandle}.");
		}
		return propertyInfo;
	}

	public static TAttribute GetCustomAttr<TSource, TAttribute>(this TSource source, Expression<Func<TSource, object>> propertyLambda, bool inherit = true) where TSource : class where TAttribute : Attribute
	{
		return source.GetPropertyInfo(propertyLambda).GetCustomAttribute<TAttribute>(inherit);
	}

	public static bool TryParseDateTime(string timeStr, out DateTime dateTime)
	{
		dateTime = DateTime.MinValue;
		try
		{
			if (string.IsNullOrWhiteSpace(timeStr))
			{
				return false;
			}
			dateTime = DateTime.ParseExact(timeStr, "yyyyMMddHHmmss", CultureInfo.InvariantCulture);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static string GetEnumDesc(this Enum val)
	{
		FieldInfo field = val.GetType().GetField(val.ToString());
		if (field == null)
		{
			return string.Empty;
		}
		object[] customAttributes = field.GetCustomAttributes(typeof(DescriptionAttribute), inherit: false);
		if (customAttributes == null)
		{
			return "";
		}
		_ = string.Empty;
		object[] array = customAttributes;
		int num = 0;
		if (num < array.Length)
		{
			return ((DescriptionAttribute)array[num]).Description;
		}
		return "";
	}

	public static bool GetIsDesingMode()
	{
		bool result = false;
		if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
		{
			result = true;
		}
		return result;
	}

	public static string GetFullPath(params string[] paths)
	{
		return Path.Combine(AssemblyDirectory, Path.Combine(paths));
	}

	public static bool IsPrivateNetwork(string ipv4Address)
	{
		if (IPAddress.TryParse(ipv4Address, out var _))
		{
			if (ipv4Address.StartsWith("192.168.") || ipv4Address.StartsWith("10."))
			{
				return true;
			}
			if (ipv4Address.StartsWith("172."))
			{
				string text = ipv4Address.Substring(4, 7);
				if (text.EndsWith(".") && string.Compare(text, "16.") >= 0 && string.Compare(text, "31.") <= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsSameLanNet(IPAddress ipA, IPAddress ipB)
	{
		long num = 16777216L;
		if (ipA.Address % num == ipB.Address % num)
		{
			return true;
		}
		return false;
	}

	public static IPAddress GetFirstLocalIpAddress()
	{
		List<IPAddress> localIpAddress = GetLocalIpAddress("InterNetwork");
		IPAddress iPAddress = localIpAddress.FirstOrDefault((IPAddress w) => w.ToString().StartsWith("192.168.1"));
		if (iPAddress == null)
		{
			iPAddress = localIpAddress.FirstOrDefault((IPAddress w) => w.ToString().StartsWith("192.168."));
		}
		return iPAddress;
	}

	public static List<IPAddress> GetLocalIpAddress(string netType)
	{
		try
		{
			IPAddress[] hostAddresses = Dns.GetHostAddresses(Dns.GetHostName());
			List<IPAddress> list = new List<IPAddress>();
			if (netType == string.Empty)
			{
				for (int i = 0; i < hostAddresses.Length; i++)
				{
					list.Add(hostAddresses[i]);
				}
			}
			else
			{
				for (int j = 0; j < hostAddresses.Length; j++)
				{
					if (hostAddresses[j].AddressFamily.ToString() == netType)
					{
						list.Add(hostAddresses[j]);
					}
				}
			}
			return list;
		}
		catch
		{
			return new List<IPAddress>(0);
		}
	}
}
