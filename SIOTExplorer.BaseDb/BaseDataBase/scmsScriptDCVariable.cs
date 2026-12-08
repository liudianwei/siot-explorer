using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsScriptDCVariable")]
public class scmsScriptDCVariable
{
	[Key]
	public Guid Id { get; set; }

	[Required]
	public Guid dId { get; set; }

	[Required]
	public string VariableName { get; set; }
}
