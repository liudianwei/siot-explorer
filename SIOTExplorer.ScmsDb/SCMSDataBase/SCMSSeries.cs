using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSSeries")]
public class SCMSSeries
{
	[Key]
	public Guid SID { get; set; }

	[Required]
	public Guid GID { get; set; }

	[Required]
	public string Name { get; set; }

	[Required]
	public string Description { get; set; }

	[Required]
	public string Unit { get; set; }

	public double Max { get; set; }

	public double Min { get; set; }

	public long Type { get; set; }

	[Required]
	public string Stroke { get; set; }

	[Required]
	public string VName { get; set; }

	public long SIndex { get; set; }

	[Required]
	public bool IsConsultLine { get; set; }
}
