using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSFormulaTemplateProject")]
public class SCMSFormulaTemplateProject
{
	[Key]
	public Guid PID { get; set; }

	[Required]
	public Guid TID { get; set; }

	[Required]
	public string VariableName { get; set; }

	[Required]
	public string ProjectContent { get; set; }

	public string Unit { get; set; }

	public string Digit { get; set; }

	public string ProjectDescription { get; set; }

	[Required]
	public string ContentGroup { get; set; }

	public long PIndex { get; set; }
}
