using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsVariableArray")]
public class scmsVariableArray
{
	[Key]
	public Guid vArrayId { get; set; }

	[Required]
	public string vArrayName { get; set; }

	[Required]
	[Index]
	public Guid pId { get; set; }

	public bool isUseRoundInterval { get; set; }

	public string pSite { get; set; }
}
