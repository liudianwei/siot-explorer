using System;

namespace SCMSExplorer.Pages.Puppages;

public class WebPublishProgressChangedEventArgs : EventArgs
{
	public string Msg { get; }

	public double Progress { get; }

	public WebPublishProgressChangedEventArgs(string msg, double progress)
	{
		Msg = msg;
		Progress = progress;
	}
}
