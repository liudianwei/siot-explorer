using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsTimeStatistics")]
public class scmsTimeStatistics
{
	[Key]
	public Guid sId { get; set; }

	[Required]
	public Guid vId { get; set; }

	[Required]
	public string sTriggerSignal { get; set; }

	public bool sTriggerCondition { get; set; }

	public string sStatisticType { get; set; }

	public string sRecordType { get; set; }

	public long sAddTime { get; set; }
}
