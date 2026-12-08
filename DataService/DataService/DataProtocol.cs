namespace DataService;

public enum DataProtocol : byte
{
	NONE,
	S7_TCP,
	S7_TCP_200Smart,
	Modbus_TCP,
	MC3E_Binary以太网,
	OPC_DA
}
