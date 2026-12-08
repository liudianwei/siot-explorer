namespace DataService;

public struct ItemData<T>(T value, long timeStamp, QUALITIES quality)
{
	public T Value = value;

	public long TimeStamp = timeStamp;

	public QUALITIES Quality = quality;
}
