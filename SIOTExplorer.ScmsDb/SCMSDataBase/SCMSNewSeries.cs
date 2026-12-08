using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSNewSeries")]
public class SCMSNewSeries
{
	[Key]
	public Guid SID { get; set; }

	[Required]
	public Guid GID { get; set; }

	public string TagName { get; set; }

	public int Type { get; set; }

	[Required]
	public string Stroke { get; set; }

	[Required]
	public string Name { get; set; }

	public string Unit { get; set; }

	public string Digit { get; set; }

	public double Max { get; set; }

	public double Min { get; set; }

	public string Description { get; set; }

	public int Order { get; set; }
}
