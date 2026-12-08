using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSVulnerablePart")]
public class SCMSVulnerablePart
{
	[Key]
	public Guid PID { get; set; }

	[Required]
	public string VulnerablePartName { get; set; }

	[Required]
	public string VulnerablePartNo { get; set; }

	[Required]
	public Guid AID { get; set; }

	public string VulnerablePartModel { get; set; }

	public string RunningSignal { get; set; }

	public DateTime EnableTime { get; set; }

	public int LifeCycleValue { get; set; }

	public int LifeCycleUnit { get; set; }

	public int LifeCycleTotalMinute { get; set; }

	public DateTime? MaturityTime { get; set; }

	public int ReminderTimeValue { get; set; }

	public int ReminderTimeUnit { get; set; }

	[Required]
	public string Executor { get; set; }

	public string UseNumber { get; set; }

	public string Price { get; set; }

	public string Manufactor { get; set; }

	public string Remarks { get; set; }

	public DateTime AddTime { get; set; }

	public int Status { get; set; }

	public DateTime? AlarmTime { get; set; }

	public int AlarmMinute { get; set; }

	public int RunMinute { get; set; }
}
