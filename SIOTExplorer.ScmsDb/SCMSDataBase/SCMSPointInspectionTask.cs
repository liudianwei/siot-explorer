using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSPointInspectionTask")]
public class SCMSPointInspectionTask
{
	[Key]
	public Guid TID { get; set; }

	[Required]
	public Guid PID { get; set; }

	[Required]
	public string PlanName { get; set; }

	[Required]
	public string Executor { get; set; }

	public string Remarks { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public DateTime RemindTime { get; set; }

	public int Status { get; set; }

	public DateTime FinishTime { get; set; }

	public string CloseRemarks { get; set; }
}
