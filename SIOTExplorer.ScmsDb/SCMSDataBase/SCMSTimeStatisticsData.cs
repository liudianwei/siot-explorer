using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSTimeStatisticsData")]
public class SCMSTimeStatisticsData
{
	[Key]
	public Guid SID { get; set; }

	[Required]
	public Guid VID { get; set; }

	public long Value { get; set; }

	public long TimeStamp { get; set; }
}
