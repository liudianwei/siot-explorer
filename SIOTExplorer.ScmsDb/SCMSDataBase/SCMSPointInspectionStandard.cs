using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSPointInspectionStandard")]
public class SCMSPointInspectionStandard
{
	[Key]
	public Guid SID { get; set; }

	[Required]
	public string StandardName { get; set; }

	public string StandardRequirement { get; set; }

	public DateTime AddTime { get; set; }
}
