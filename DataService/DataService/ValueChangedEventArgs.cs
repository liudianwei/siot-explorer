using System;

namespace DataService;

public class ValueChangedEventArgs : EventArgs
{
	public Storage Value;

	public ValueChangedEventArgs(Storage value)
	{
		Value = value;
	}
}
