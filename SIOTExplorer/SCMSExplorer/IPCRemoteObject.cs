using System;
using System.Collections.Generic;

namespace SCMSExplorer;

public class IPCRemoteObject : MarshalByRefObject
{
	public static Queue<string> Message { get; set; }

	public IPCRemoteObject SendMessage(string message)
	{
		Message = Message ?? new Queue<string>();
		Message.Enqueue(message);
		return this;
	}
}
