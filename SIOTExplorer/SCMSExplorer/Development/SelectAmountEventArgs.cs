using System;

namespace SCMSExplorer.Development;

public class SelectAmountEventArgs : EventArgs
{
	public int SelectAmount;

	public SelectAmountEventArgs(int argSelectAmount)
	{
		SelectAmount = argSelectAmount;
	}
}
