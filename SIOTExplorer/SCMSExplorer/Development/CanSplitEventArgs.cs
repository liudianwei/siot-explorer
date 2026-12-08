using System;

namespace SCMSExplorer.Development;

public class CanSplitEventArgs : EventArgs
{
	public int CanSplit;

	public CanSplitEventArgs(int argCanSplit)
	{
		CanSplit = argCanSplit;
	}
}
