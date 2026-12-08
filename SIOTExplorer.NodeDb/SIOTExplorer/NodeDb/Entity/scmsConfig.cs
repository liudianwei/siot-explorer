using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb.Entity;

[Table("scmsConfig")]
public class scmsConfig
{
	[Key]
	public Guid Id { get; set; }

	[Required]
	[Index]
	[MaxLength(255)]
	public string Key { get; set; }

	public string Value { get; set; }

	[Required]
	public DateTime RecordTime { get; set; }
}
