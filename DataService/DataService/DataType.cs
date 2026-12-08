namespace DataService;

public enum DataType : byte
{
	NONE = 0,
	BOOL = 1,
	SBYTE = 15,
	BYTE = 3,
	INT16 = 4,
	UINT16 = 5,
	INT32 = 7,
	UINT32 = 6,
	INT64 = 19,
	UINT64 = 20,
	FLOAT = 8,
	DOUBLE = 13,
	STR = 11,
	WSTR = 12,
	CHARAS = 18,
	WCHARAS = 21,
	DATE = 16,
	TIME = 22,
	DATETIME = 17,
	TIMER = 23,
	SYS = 9
}
