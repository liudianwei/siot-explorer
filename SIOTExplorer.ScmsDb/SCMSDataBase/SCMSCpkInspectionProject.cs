using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSCpkInspectionProject")]
public class SCMSCpkInspectionProject
{
	[Key]
	public Guid PrId { get; set; }

	[Required]
	public string PrNumber { get; set; }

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

	public string UpdateUser { get; set; }

	public DateTime? UpdateTime { get; set; }

	public long PrVariableId { get; set; }

	public string PrVariableName { get; set; }

	public Guid? PrWorkshopId { get; set; }

	public Guid? PrLineId { get; set; }
}
