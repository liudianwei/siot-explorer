using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsInnerVariableArray")]
public class scmsInnerVariableArray
{
	[Key]
	public Guid vArrayId { get; set; }

	[Required]
	public string vArrayName { get; set; }

	public Guid SiotArrayId { get; set; }

	public Guid? BelongDeviceId { get; set; }
}
