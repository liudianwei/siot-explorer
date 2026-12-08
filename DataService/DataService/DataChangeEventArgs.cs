using System;
using System.Collections.Generic;

namespace DataService;

public class DataChangeEventArgs : EventArgs
{
	public int TransactionID;

	public IList<OldData> Values;

	public DataChangeEventArgs(int transactionID, IList<OldData> pValues)
	{
		TransactionID = transactionID;
		Values = pValues;
	}
}
