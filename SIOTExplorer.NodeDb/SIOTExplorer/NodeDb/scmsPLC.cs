using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsPLC")]
public class scmsPLC
{
	[Key]
	public Guid pId { get; set; }

	[Required]
	public string pName { get; set; }

	public string pDesc { get; set; }

	public string pSupplier { get; set; }

	public string pModel { get; set; }

	public string pModelName { get; set; }

	[Required]
	public string pProtocal { get; set; }

	public Guid remoteProId { get; set; }
}
