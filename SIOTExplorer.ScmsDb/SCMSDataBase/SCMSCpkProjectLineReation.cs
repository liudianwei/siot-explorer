using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSCpkProjectLineReation")]
public class SCMSCpkProjectLineReation
{
	[Key]
	public Guid PrLineId { get; set; }

	[Required]
	public string prLineName { get; set; }

	public string prLineDec { get; set; }
}
