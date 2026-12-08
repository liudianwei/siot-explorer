using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSFormulaContent")]
public class SCMSFormulaContent
{
	[Key]
	public Guid CID { get; set; }

	[Required]
	public Guid FID { get; set; }

	[Required]
	public Guid PID { get; set; }

	[Required]
	public string Value { get; set; }
}
