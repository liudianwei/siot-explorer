using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSCpkSample")]
public class SCMSCpkSample
{
	[Key]
	public Guid SampleID { get; set; }

	[Required]
	public Guid ItemID { get; set; }

	[Required]
	public DateTime RecordTime { get; set; }

	[Required]
	public string SampleValue { get; set; }
}
