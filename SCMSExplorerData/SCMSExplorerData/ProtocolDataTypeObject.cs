using SIOTExplorer.NodeDb;

namespace SCMSExplorerData;

public class ProtocolDataTypeObject
{
	public static scmsInnerVariable InnerVariableObject(string dataType, int num)
	{
		scmsInnerVariable iv = new scmsInnerVariable();
		iv.vName = "Tag" + num;
		iv.vDesc = "Tag" + num;
		iv.vDataType = dataType;
		switch (dataType)
		{
		case "有符号8位整型":
			iv.vMax = sbyte.MaxValue.ToString();
			iv.vMin = sbyte.MinValue.ToString();
			break;
		case "无符号8位整型":
			iv.vMax = byte.MaxValue.ToString();
			iv.vMin = ((byte)0).ToString();
			break;
		case "有符号16位整型":
			iv.vMax = short.MaxValue.ToString();
			iv.vMin = short.MinValue.ToString();
			break;
		case "无符号16位整型":
			iv.vMax = ushort.MaxValue.ToString();
			iv.vMin = ((ushort)0).ToString();
			break;
		case "有符号32位整型":
			iv.vMax = int.MaxValue.ToString();
			iv.vMin = int.MinValue.ToString();
			break;
		case "无符号32位整型":
			iv.vMax = uint.MaxValue.ToString();
			iv.vMin = 0u.ToString();
			break;
		case "有符号64位整型":
			iv.vMax = long.MaxValue.ToString();
			iv.vMin = long.MinValue.ToString();
			break;
		case "无符号64位整型":
			iv.vMax = ulong.MaxValue.ToString();
			iv.vMin = 0uL.ToString();
			break;
		case "F32位浮点数IEEE754":
			iv.vMax = float.MaxValue.ToString();
			iv.vMin = float.MinValue.ToString();
			iv.vDigit = "2";
			break;
		case "F64位浮点数IEEE754":
			iv.vMax = "1.7976931348623157E+308";
			iv.vMin = "-1.7976931348623157E+308";
			iv.vDigit = "2";
			break;
		}
		return iv;
	}
}
