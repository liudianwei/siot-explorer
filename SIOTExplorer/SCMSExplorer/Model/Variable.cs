using System;

namespace SCMSExplorer.Model;

public class Variable
{
	public Guid vId { get; set; }

	public string vName { get; set; }

	public string vDesc { get; set; }

	public string vType { get; set; }

	public string vDataType { get; set; }

	public string vAddress { get; set; }

	public string vMethod { get; set; }

	public string vMax { get; set; }

	public string vMin { get; set; }

	public Guid vArrayId { get; set; }

	public string vArrayName { get; set; }

	public Guid pId { get; set; }

	public string pName { get; set; }

	public Guid protocalId { get; set; }

	public string protocalName { get; set; }

	public string dataStyle { get; set; }

	public string dataPram { get; set; }
}
