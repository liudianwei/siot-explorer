using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsScriptEnd")]
public class scmsScriptEnd
{
	[Key]
	public Guid eId { get; set; }

	[Required]
	public int SortNo { get; set; }

	[Required]
	public string Script { get; set; }
}
