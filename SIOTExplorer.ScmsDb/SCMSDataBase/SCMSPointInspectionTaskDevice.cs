using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSPointInspectionTaskDevice")]
public class SCMSPointInspectionTaskDevice
{
	[Key]
	public Guid DID { get; set; }

	[Required]
	public Guid TID { get; set; }

	[Required]
	public Guid AID { get; set; }

	[Required]
	public string StandardName { get; set; }

	public int Number { get; set; }
}
