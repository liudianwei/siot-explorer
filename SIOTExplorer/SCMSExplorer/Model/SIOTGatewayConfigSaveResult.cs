using System;

namespace SCMSExplorer.Model;

public class SIOTGatewayConfigSaveResult
{
	public Guid GatewayId { get; set; }

	public bool IsOK { get; set; }

	public int Code { get; set; }

	public string Message { get; set; }
}
