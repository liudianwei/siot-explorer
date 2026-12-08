using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSFormulaTemplate")]
public class SCMSFormulaTemplate
{
	[Key]
	public Guid TID { get; set; }

	[Required]
	public string Name { get; set; }

	public DateTime CreateTime { get; set; }
}
