using System;

namespace Chart;

public class JsInvoker
{
	public Action LoadedAction { get; set; }

	public event Action<JsInvokePackage> Received;

	public void Send(JsInvokePackage package)
	{
		Received?.Invoke(package);
	}
}
