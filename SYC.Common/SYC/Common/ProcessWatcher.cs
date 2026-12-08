using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Timers;

namespace SYC.Common;

public class ProcessWatcher
{
	private object obj = new object();

	private string m_processName = string.Empty;

	private Process m_process;

	private ProcessStartInfo m_psi;

	private Timer m_timer;

	public ProcessWatcher(string argProcessName, string argProcessPath = null, bool argIsHidden = true, int argInterval = 5000)
	{
		m_processName = argProcessName;
		string path = string.Empty;
		path = ((!string.IsNullOrEmpty(argProcessPath)) ? (argProcessPath + "/" + argProcessName + ".exe") : (AppDomain.CurrentDomain.BaseDirectory + "/" + argProcessName + ".exe"));
		if (!File.Exists(path))
		{
			Console.WriteLine("{0}, is not exist.", m_processName);
			return;
		}
		m_psi = new ProcessStartInfo(path);
		if (argIsHidden)
		{
			m_psi.WindowStyle = ProcessWindowStyle.Hidden;
		}
		if (!IsAlive())
		{
			Start();
		}
		m_timer = new Timer();
		m_timer.Interval = argInterval;
		m_timer.Elapsed += Timer_Elapsed;
		m_timer.Start();
	}

	~ProcessWatcher()
	{
		Kill();
	}

	public bool IsAlive()
	{
		bool result = false;
		Process[] processes = Process.GetProcessesByName(m_processName);
		if (processes.Count() > 0)
		{
			result = true;
			m_process = processes.First();
		}
		return result;
	}

	private void Timer_Elapsed(object sender, ElapsedEventArgs e)
	{
		lock (obj)
		{
			if (!IsAlive())
			{
				Console.WriteLine("Start to restart {0}.", m_processName);
				ReStart();
			}
		}
	}

	public bool ReStart()
	{
		Console.WriteLine("Restart {0}.", m_processName);
		bool result = false;
		if (m_process != null)
		{
			m_process.Close();
		}
		if (m_psi != null)
		{
			m_process.StartInfo = m_psi;
			if (m_process.Start())
			{
				result = true;
			}
		}
		return result;
	}

	public bool Start()
	{
		Console.WriteLine("Start {0}.", m_processName);
		bool result = false;
		if (m_process == null)
		{
			m_process = new Process();
			if (m_psi != null)
			{
				m_process.StartInfo = m_psi;
				if (m_process.Start())
				{
					result = true;
				}
			}
		}
		else
		{
			result = true;
		}
		return result;
	}

	public void Kill()
	{
		lock (obj)
		{
			if (m_process != null)
			{
				Console.WriteLine("Kill {0}.", m_processName);
				m_timer.Stop();
				m_timer.Close();
				m_process.Kill();
				m_process.Close();
				m_process = null;
			}
		}
	}
}
