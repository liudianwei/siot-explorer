using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSCpkProjectWorkshopReation")]
public class SCMSCpkProjectWorkshopReation
{
	[Key]
	public Guid PrWorkshopId { get; set; }

	[Required]
	public string PrWorkshopName { get; set; }

	public string PrWorkshopDec { get; set; }

	public Guid PrLineId { get; set; }
}
