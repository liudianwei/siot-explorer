using System;

namespace SCMSExplorer.Development;

public class CanCombineEventArgs : EventArgs
{
	public int CanCombine;

	public CanCombineEventArgs(int argCanCombine)
	{
		CanCombine = argCanCombine;
	}
}
