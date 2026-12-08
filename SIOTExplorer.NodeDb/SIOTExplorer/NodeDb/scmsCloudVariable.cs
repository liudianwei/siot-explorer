using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsCloudVariable")]
public class scmsCloudVariable
{
	[Key]
	public Guid vId { get; set; }

	[Required]
	public Guid dId { get; set; }

	[Required]
	public string CloudVariableName { get; set; }

	[Required]
	public string VariableName { get; set; }

	public long AddTime { get; set; }
}
