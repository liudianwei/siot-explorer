using System;
using CefSharp;

namespace Chart;

public class CallbackObjectForJs
{
	public Action action;

	public string vals;

	public CallbackObjectForJs(Action argAction)
	{
		action = argAction;
	}

	public void getChartData(IJavascriptCallback success)
	{
		action?.Invoke();
	}
}
