using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSMaintenanceRecord")]
public class SCMSMaintenanceRecord
{
	[Key]
	public Guid TID { get; set; }

	[Required]
	public Guid PID { get; set; }

	[Required]
	public string PlanName { get; set; }

	[Required]
	public string MaintainPerson { get; set; }

	[Required]
	public string DeviceName { get; set; }

	[Required]
	public string DeviceType { get; set; }

	[Required]
	public DateTime TaskStartTime { get; set; }

	[Required]
	public DateTime TaskEndTime { get; set; }

	[Required]
	public int Cycle { get; set; }

	[Required]
	public int CycleType { get; set; }

	[Required]
	public DateTime ExpireDate { get; set; }

	[Required]
	public int AdvanceRemind { get; set; }

	[Required]
	public int AdvanceRemindType { get; set; }

	public string Remarks { get; set; }

	[Required]
	public bool IsActivate { get; set; }

	public string Description { get; set; }

	[Required]
	public bool IsSOP { get; set; }

	[Required]
	public int TaskStatus { get; set; }

	[Required]
	public DateTime CompleteDate { get; set; }
}
