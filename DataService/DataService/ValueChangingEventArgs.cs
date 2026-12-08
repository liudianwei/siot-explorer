using System;

namespace DataService;

public class ValueChangingEventArgs<T> : EventArgs
{
	public QUALITIES Quality;

	public T OldValue;

	public T NewValue;

	public DateTime OldTimeStamp;

	public DateTime NewTimeStamp;

	public ValueChangingEventArgs(QUALITIES quality, T oldValue, T newValue, DateTime oldTime, DateTime newTime)
	{
		Quality = quality;
		OldValue = oldValue;
		NewValue = newValue;
		OldTimeStamp = oldTime;
		NewTimeStamp = newTime;
	}
}
