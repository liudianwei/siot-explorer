using System;

namespace DataService;

public class WriteCompleteEventArgs : EventArgs
{
	public int TransactionID;

	public short[] Values;

	public int[] Errors;

	public WriteCompleteEventArgs(int transactionID, short[] pIds, int[] errors)
	{
		TransactionID = transactionID;
		Values = pIds;
		Errors = errors;
	}
}
