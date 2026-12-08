using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSPointInspectionStandardProject")]
public class SCMSPointInspectionStandardProject
{
	[Key]
	public Guid PID { get; set; }

	[Required]
	public Guid SID { get; set; }

	public string ProjectName { get; set; }

	public int Type { get; set; }

	public string Upper { get; set; }

	public string Lower { get; set; }

	public string Reference { get; set; }

	public string Right { get; set; }

	[Required]
	public string Remarks { get; set; }

	public DateTime AddTime { get; set; }
}
