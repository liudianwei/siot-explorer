using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSHistoryAlarm")]
public class SCMSHistoryAlarm
{
	[Key]
	public Guid ID { get; set; }

	[Required]
	public string AlarmTagName { get; set; }

	[Required]
	public string AlarmTagAddress { get; set; }

	[Required]
	public string AlarmType { get; set; }

	[Required]
	public string AlarmGroup { get; set; }

	[Required]
	public string AlarmMsg { get; set; }

	[Required]
	public string AlarmValue { get; set; }

	[Required]
	public string AlarmLevel { get; set; }

	[Index]
	public DateTime AlarmTime { get; set; }

	public DateTime? RecoverTime { get; set; }

	public DateTime? AckTime { get; set; }

	public string OperatorName { get; set; }

	public int AlarmState { get; set; }

	[Required]
	public string AlarmDevice { get; set; }
}
