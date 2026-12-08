using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsScriptStart")]
public class scmsScriptStart
{
	[Key]
	public Guid sId { get; set; }

	[Required]
	public int SortNo { get; set; }

	[Required]
	public string Script { get; set; }
}
