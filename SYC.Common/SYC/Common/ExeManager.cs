using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace SYC.Common;

public class ExeManager
{
	private static List<string> exeList = new List<string> { "redis-server", "influxd", "SYC.IoT.MqttServer", "SYC.IoT.MqttClient" };

	public static void StartProcess(string path, string processName, string arguments = null)
	{
		ProcessStartInfo startInfo = new ProcessStartInfo("\"" + path + "\"");
		startInfo.WindowStyle = ProcessWindowStyle.Hidden;
		if (!string.IsNullOrEmpty(arguments))
		{
			startInfo.Arguments = arguments;
		}
		if (Process.Start(startInfo) == null)
		{
			throw new Exception("初始化应用出错" + path);
		}
	}

	public static void KillProcess()
	{
		List<string> closeList = new List<string>();
		for (int i = exeList.Count - 1; i >= 0; i--)
		{
			closeList.Add(exeList[i]);
		}
		KillProcess(closeList);
	}

	public static void KillProcess(List<string> list)
	{
		try
		{
			Process[] processes = Process.GetProcesses();
			foreach (Process pr in processes)
			{
				if (list.Contains(pr.ProcessName))
				{
					try
					{
						pr.Kill();
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}
}
