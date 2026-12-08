using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSCpkHistory")]
public class SCMSCpkHistory
{
	[Key]
	public Guid HisId { get; set; }

	public Guid HisNumber { get; set; }

	[Required]
	public string PrName { get; set; }

	[Required]
	public string PrMethod { get; set; }

	[Required]
	public string PrType { get; set; }

	public string PrSampleNumber { get; set; }

	[Required]
	public string PrUpLimit { get; set; }

	[Required]
	public string PrgoalValue { get; set; }

	[Required]
	public string PrDownLimit { get; set; }

	[Required]
	public string PrRule { get; set; }

	[Required]
	public string GreateUser { get; set; }

	public DateTime GreateTime { get; set; }

	public DateTime SampleTime { get; set; }

	public Guid SampleListId { get; set; }

	public Guid? PrWorkshopId { get; set; }

	public Guid? PrLineId { get; set; }
}
