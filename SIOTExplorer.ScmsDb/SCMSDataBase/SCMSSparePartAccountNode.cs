using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSSparePartAccountNode")]
public class SCMSSparePartAccountNode
{
	[Key]
	public Guid NID { get; set; }

	[Required]
	public Guid FatherID { get; set; }

	[Required]
	public string NodeName { get; set; }

	public string NodeDesc { get; set; }

	public int NodeDepth { get; set; }

	public int NodeType { get; set; }

	public DateTime AddTime { get; set; }
}
