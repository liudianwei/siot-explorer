using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsScriptDataChange")]
public class scmsScriptDataChange
{
	[Key]
	public Guid dId { get; set; }

	[Required]
	public int SortNo { get; set; }

	[Required]
	public string Script { get; set; }
}
