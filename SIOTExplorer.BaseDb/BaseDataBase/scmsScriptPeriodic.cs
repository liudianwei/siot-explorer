using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsScriptPeriodic")]
public class scmsScriptPeriodic
{
	[Key]
	public Guid pId { get; set; }

	[Required]
	public int SortNo { get; set; }

	[Required]
	public string Script { get; set; }

	[Required]
	public long pPeriod { get; set; }
}
