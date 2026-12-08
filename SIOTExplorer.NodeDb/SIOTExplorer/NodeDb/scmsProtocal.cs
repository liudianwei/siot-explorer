using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsProtocal")]
public class scmsProtocal
{
	[Key]
	public Guid proId { get; set; }

	[Required]
	public short proNameSort { get; set; }

	[Required]
	public string proName { get; set; }

	[Required]
	public string proClassName { get; set; }
}
