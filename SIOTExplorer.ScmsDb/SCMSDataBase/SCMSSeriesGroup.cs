using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSSeriesGroup")]
public class SCMSSeriesGroup
{
	[Key]
	public Guid GID { get; set; }

	[Required]
	public string Name { get; set; }

	public DateTime CreateTime { get; set; }
}
