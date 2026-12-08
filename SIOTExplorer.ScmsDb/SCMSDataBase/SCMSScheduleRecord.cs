using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSScheduleRecord")]
public class SCMSScheduleRecord
{
	[Key]
	public Guid sId { get; set; }

	public DateTime sRecorDate { get; set; }

	public Guid sClassId { get; set; }

	public int sShiftId { get; set; }
}
