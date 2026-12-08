using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsopcuaserveruser")]
public class ScmsOpcuaServerUser
{
	[Key]
	public Guid uId { get; set; }

	public string UserName { get; set; }

	public string Password { get; set; }

	public string Note { get; set; }
}
