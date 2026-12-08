using System;

namespace DataService;

public interface IPLCDriver : IDriver, IDisposable, IReaderWriter
{
	int PDU { get; }

	DeviceAddress GetDeviceAddress(string address, DataType dataType);

	string GetAddress(DeviceAddress address);

	byte[] GetReadBytesCommand(DeviceAddress address, ushort size);
}
