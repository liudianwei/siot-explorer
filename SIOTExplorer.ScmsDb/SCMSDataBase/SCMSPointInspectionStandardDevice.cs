using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSPointInspectionStandardDevice")]
public class SCMSPointInspectionStandardDevice
{
	[Key]
	public Guid DID { get; set; }

	[Required]
	public Guid SID { get; set; }

	[Required]
	public Guid AID { get; set; }

	public DateTime AddTime { get; set; }
}
