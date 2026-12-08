using System;
using System.Collections.Generic;

namespace SIOTGatewayAPI.Model;

public class Scmsopcuaserver
{
	public string Name { get; set; }

	public int Port { get; set; }

	public int IsEnable { get; set; }

	public int None { get; set; }

	public int Basic128Rsa15 { get; set; }

	public string Basic128Rsa15Mode { get; set; }

	public int Basic256 { get; set; }

	public string Basic256Mode { get; set; }

	public int Basic256Sha256 { get; set; }

	public string Basic256Sha256Mode { get; set; }

	public int AnonymousIsEnable { get; set; }

	public Guid oId { get; set; }

	public List<User> users { get; set; }

	public List<Variable> variables { get; set; }
}
