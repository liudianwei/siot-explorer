using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsPLCMonitor")]
public class scmsPLCMonitor
{
	[Key]
	public Guid Id { get; set; }

	[Required]
	public Guid PLCId { get; set; }

	public bool Enable { get; set; }

	public int HeartbeatPeriod { get; set; }

	public string HeartbeatTag { get; set; }
}
