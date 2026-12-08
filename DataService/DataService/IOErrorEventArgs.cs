using System;

namespace DataService;

public class IOErrorEventArgs : EventArgs
{
	public string Reason;

	public IOErrorEventArgs(string reson)
	{
		Reason = reson;
	}
}
