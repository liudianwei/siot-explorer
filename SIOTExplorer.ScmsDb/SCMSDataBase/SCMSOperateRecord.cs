using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSOperateRecord")]
public class SCMSOperateRecord
{
	[Key]
	public Guid ID { get; set; }

	[Required]
	public string OperatorName { get; set; }

	public DateTime Time { get; set; }

	[Required]
	public string Target { get; set; }

	[Required]
	public string Type { get; set; }

	[Required]
	public string Description { get; set; }
}
