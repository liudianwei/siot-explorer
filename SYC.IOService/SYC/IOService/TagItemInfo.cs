using System;

namespace SYC.IOService;

public class TagItemInfo
{
	public string vZoom;

	public Guid protocalId { get; set; }

	public string protocalName { get; set; }

	public string PLCType { get; set; }

	public Guid pId { get; set; }

	public string pName { get; set; }

	public string pDesc { get; set; }

	public Guid vArrayId { get; set; }

	public string vArrayName { get; set; }

	public Guid vId { get; set; }

	public string vName { get; set; }

	public string vDesc { get; set; }

	public string vType { get; set; }

	public string vDataType { get; set; }

	public string vAddress { get; set; }

	public string vMethod { get; set; }

	public string vMax { get; set; }

	public string vMin { get; set; }

	public string vDataSize { get; set; }

	public bool isSaveToDB { get; set; }

	public string stringLength { get; set; }
}
