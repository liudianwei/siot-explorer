using System;
using System.IO;
using SYC.Common;
using log4net;
using log4net.Config;

namespace SYC.LogToFile;

public class SYCLog
{
	private static object obj;

	public static bool IsLogAll;

	private static ILog log;

	static SYCLog()
	{
		obj = new object();
		IsLogAll = false;
		string LogAll = ConfigurationManagerHelper.Read("LogAll");
		if (!string.IsNullOrEmpty(LogAll) && LogAll == "1")
		{
			IsLogAll = true;
		}
		XmlConfigurator.Configure(new FileInfo(AppDomain.CurrentDomain.BaseDirectory + "./Log4Net.Config"));
		log = LogManager.GetLogger("SYCLog");
	}

	public static void Debug(object message)
	{
		lock (obj)
		{
			log.Debug(message);
		}
	}

	public static void DebugFormatted(string format, params object[] args)
	{
		lock (obj)
		{
			log.DebugFormat(format, args);
		}
	}

	public static void Info(object message)
	{
		lock (obj)
		{
			log.Info(message);
		}
	}

	public static void InfoFormatted(string format, params object[] args)
	{
		lock (obj)
		{
			log.InfoFormat(format, args);
		}
	}

	public static void Warn(object message)
	{
		lock (obj)
		{
			log.Warn(message);
		}
	}

	public static void Warn(object message, Exception exception)
	{
		lock (obj)
		{
			log.Warn(message, exception);
		}
	}

	public static void WarnFormatted(string format, params object[] args)
	{
		lock (obj)
		{
			log.WarnFormat(format, args);
		}
	}

	public static void Error(object message)
	{
		lock (obj)
		{
			log.Error(message);
		}
	}

	public static void Error(object message, Exception exception)
	{
		lock (obj)
		{
			log.Error(message, exception);
		}
	}

	public static void ErrorFormatted(string format, params object[] args)
	{
		lock (obj)
		{
			log.ErrorFormat(format, args);
		}
	}

	public static void Fatal(object message)
	{
		lock (obj)
		{
			log.Fatal(message);
		}
	}

	public static void Fatal(object message, Exception exception)
	{
		lock (obj)
		{
			log.Fatal(message, exception);
		}
	}

	public static void FatalFormatted(string format, params object[] args)
	{
		lock (obj)
		{
			log.FatalFormat(format, args);
		}
	}
}
