using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Principal;
using CefSharp;
using CefSharp.Wpf;
using SYC.LogToFile;

namespace SCMSExplorer;

internal class Program
{
	[STAThread]
	private static void Main(string[] args)
	{
		bool isGetUacFailed = false;
		if (NeedsToRunAsAdmin() && !IsRunAsAdmin())
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.UseShellExecute = true;
			processStartInfo.WorkingDirectory = Environment.CurrentDirectory;
			processStartInfo.FileName = Assembly.GetEntryAssembly().CodeBase;
			foreach (string text in args)
			{
				processStartInfo.Arguments = processStartInfo.Arguments + "\"" + text + "\" ";
			}
			processStartInfo.Verb = "runas";
			try
			{
				Process.Start(processStartInfo);
				return;
			}
			catch (Exception exception)
			{
				SYCLog.Error("获取管理员权限失败", exception);
				isGetUacFailed = true;
			}
		}
		AppDomain.CurrentDomain.AssemblyResolve += Resolver;
		App app = new App();
		app.InitializeComponent();
		app.IsGetUacFailed = isGetUacFailed;
		app.Run();
	}

	private static bool IsRunAsAdmin()
	{
		try
		{
			return new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator);
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static bool NeedsToRunAsAdmin()
	{
		return Environment.SystemDirectory.Substring(0, 1).Equals(Environment.CurrentDirectory.Substring(0, 1));
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static void InitializeCefSharp()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		CefSettings val = new CefSettings();
		((CefSettingsBase)val).RegisterScheme(new CefCustomScheme
		{
			SchemeHandlerFactory = (ISchemeHandlerFactory)(object)new FileSchemeHandlerFactory(),
			SchemeName = "file"
		});
		((CefSettingsBase)val).MultiThreadedMessageLoop = true;
		((Dictionary<string, string>)(object)((CefSettingsBase)val).CefCommandLineArgs).Add("--disable-web-security", "");
		((CefSettingsBase)val).SetOffScreenRenderingBestPerformanceArgs();
		((CefSettingsBase)val).BrowserSubprocessPath = Path.Combine(AppDomain.CurrentDomain.SetupInformation.ApplicationBase, Environment.Is64BitProcess ? "x64" : "x86", "CefSharp.BrowserSubprocess.exe");
		Cef.Initialize((CefSettingsBase)val, false, (IBrowserProcessHandler)null);
	}

	private static Assembly Resolver(object sender, ResolveEventArgs args)
	{
		if (args.Name.StartsWith("CefSharp"))
		{
			string path = args.Name.Split(new char[1] { ',' }, 2)[0] + ".dll";
			string path2 = Path.Combine(AppDomain.CurrentDomain.SetupInformation.ApplicationBase, Environment.Is64BitProcess ? "x64" : "x86", path);
			if (!File.Exists(path2))
			{
				return null;
			}
			return Assembly.LoadFile(path2);
		}
		return null;
	}
}
