using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSPointInspectionPlanDeviceStandard")]
public class SCMSPointInspectionPlanDeviceStandard
{
	[Key]
	public Guid ASID { get; set; }

	[Required]
	public Guid PID { get; set; }

	public Guid AID { get; set; }

	public Guid SID { get; set; }

	public DateTime AddTime { get; set; }
}
