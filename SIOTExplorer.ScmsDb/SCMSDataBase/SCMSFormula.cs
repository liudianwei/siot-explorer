using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSFormula")]
public class SCMSFormula
{
	[Key]
	public Guid FID { get; set; }

	[Required]
	public Guid TID { get; set; }

	[Required]
	public string Name { get; set; }

	public string Number { get; set; }

	public string FormulaDescription { get; set; }

	public DateTime CreateTime { get; set; }

	public DateTime AppTime { get; set; }

	public bool IsApp { get; set; }
}
