namespace DataService;

public interface IMultiReadWrite
{
	int Limit { get; }

	ItemData<Storage>[] ReadMultiple(DeviceAddress[] addrsArr);

	int WriteMultiple(DeviceAddress[] addrArr, object[] buffer);
}
