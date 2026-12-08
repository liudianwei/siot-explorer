using System;

namespace SCMSExplorer;

public class PLCParas_MS : PLCParas
{
	public Guid Id { get; set; }

	public string Bak_ParamValue { get; set; }

	public bool IsDeleted { get; set; }

	public bool IsNew { get; set; }
}
