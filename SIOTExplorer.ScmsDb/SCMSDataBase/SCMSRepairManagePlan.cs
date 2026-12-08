using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSRepairManagePlan")]
public class SCMSRepairManagePlan
{
	[Key]
	public Guid PID { get; set; }

	[Required]
	public string PlanName { get; set; }

	[Required]
	public Guid AID { get; set; }

	public int PeriodValue { get; set; }

	public int PeriodUnit { get; set; }

	public int PeriodTotalMinute { get; set; }

	public DateTime MaturityTime { get; set; }

	public int ReminderTimeValue { get; set; }

	public int ReminderTimeUnit { get; set; }

	public int ReminderTimeTotalMinute { get; set; }

	public bool IsEnabled { get; set; }

	[Required]
	public string RepairPerson { get; set; }

	public string PlanContent { get; set; }

	public DateTime CurrentStartTime { get; set; }

	public DateTime CurrentEndTime { get; set; }

	public DateTime NextStartTime { get; set; }

	public DateTime NextEndTime { get; set; }

	public DateTime AddTime { get; set; }
}
