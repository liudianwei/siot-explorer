namespace SIOTGatewayAPI.Model;

public class GatewayAuthConfig : CmdResultBase
{
	public string license { get; set; }

	public GatewayAuthConfig(string license)
	{
		cmd = "auth";
		this.license = license;
	}
}
