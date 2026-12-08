using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsAlarmLock")]
public class ScmsAlarmLock
{
	[Key]
	public Guid Id { get; set; }

	[Required]
	public int Number { get; set; }

	[Required]
	public string HeartEvent { get; set; }

	[Required]
	public int IsEnable { get; set; }

	[Required]
	public string HeartBeatVar { get; set; }

	public int WriteType { get; set; }

	public string WriteValue { get; set; }

	public int HeartPeriod { get; set; }

	public string StopCondition { get; set; }

	public long AddTime { get; set; }
}
