using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSMaintainRecord")]
public class SCMSMaintainRecord
{
	[Key]
	public Guid ID { get; set; }

	public long AlarmID { get; set; }

	[Required]
	public string AlarmTableName { get; set; }

	[Required]
	public string AlarmSource { get; set; }

	[Required]
	public string AlarmType { get; set; }

	[Required]
	public string AlarmMsg { get; set; }

	public DateTime AlarmTime { get; set; }

	public DateTime RecoverTime { get; set; }

	public DateTime AddTime { get; set; }

	[Required]
	public string AddPerson { get; set; }

	public string Reason { get; set; }

	public string KeyWord { get; set; }

	public string FaultTreatment { get; set; }

	public string DealPerson { get; set; }
}
