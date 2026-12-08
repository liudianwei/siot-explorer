using System;

namespace SCMSExplorer.Development;

public class CanDoEventArgs : EventArgs
{
	public bool CanDo;

	public CanDoEventArgs(bool argCanDo)
	{
		CanDo = argCanDo;
	}
}
