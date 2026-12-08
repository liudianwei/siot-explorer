using System;

namespace SYC.IOService;

public class SYCIO
{
	public static bool instanced = false;

	private static readonly Lazy<DAServerHttp> instanceDAServer = new Lazy<DAServerHttp>(() => new DAServerHttp());

	public static DAServerHttp DAServer
	{
		get
		{
			instanced = true;
			return instanceDAServer.Value;
		}
	}

	~SYCIO()
	{
		if (DAServer != null)
		{
			DAServer.Dispose();
		}
	}
}
