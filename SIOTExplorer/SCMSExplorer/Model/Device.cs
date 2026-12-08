using System;

namespace SCMSExplorer.Model;

public class Device
{
	public Guid pId { get; set; }

	public string pName { get; set; }

	public string pDesc { get; set; }

	public Guid protocalId { get; set; }

	public Guid protocalNamechildrenId { get; set; }

	public string protocalparam { get; set; }

	public string pDescprotocalparamvalue { get; set; }

	public string pDescPLCType { get; set; }
}
