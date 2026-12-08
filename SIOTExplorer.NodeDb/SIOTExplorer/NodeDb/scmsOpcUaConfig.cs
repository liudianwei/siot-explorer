using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsopcuaserver")]
public class scmsOpcUaConfig
{
	[Key]
	public Guid oId { get; set; }

	[Required]
	public string Name { get; set; }

	[Required]
	public int Port { get; set; }

	[Required]
	public int IsEnable { get; set; }

	public int None { get; set; }

	public int Basic128Rsa15 { get; set; }

	public string Basic128Rsa15Mode { get; set; }

	public int Basic256 { get; set; }

	public string Basic256Mode { get; set; }

	public int Basic256Sha256 { get; set; }

	public string Basic256Sha256Mode { get; set; }

	public int AnonymousIsEnable { get; set; }
}
