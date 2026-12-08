using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSMaintenanceTask")]
public class SCMSMaintenanceTask
{
	[Key]
	public Guid TID { get; set; }

	[Required]
	public Guid PID { get; set; }

	[Required]
	public string PlanName { get; set; }

	[Required]
	public string MaintenancePerson { get; set; }

	public Guid AID { get; set; }

	public DateTime StartTime { get; set; }

	public DateTime EndTime { get; set; }

	public int PeriodValue { get; set; }

	public int PeriodUnit { get; set; }

	public DateTime MaturityTime { get; set; }

	public int ReminderTimeValue { get; set; }

	public int ReminderTimeUnit { get; set; }

	public string Remarks { get; set; }

	public string CloseRemarks { get; set; }

	public DateTime RemindTime { get; set; }

	public DateTime FinishTime { get; set; }

	public int Status { get; set; }

	public bool SynchronizeToSOP { get; set; }
}
