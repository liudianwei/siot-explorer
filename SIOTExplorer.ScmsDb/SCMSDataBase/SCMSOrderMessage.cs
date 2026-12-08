using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSOrderMessage")]
public class SCMSOrderMessage
{
	[Key]
	public Guid ID { get; set; }

	[Required]
	public string OrderNumber { get; set; }

	[Required]
	public string ProductModel { get; set; }

	[Required]
	public string ProductName { get; set; }

	public long PlanNumber { get; set; }

	public double CraftBeat { get; set; }

	[Required]
	public string ProductLine { get; set; }

	[Required]
	public string Shift { get; set; }

	[Required]
	public string Device { get; set; }

	[Required]
	public string Supplier { get; set; }

	[Required]
	public string Customer { get; set; }

	[Required]
	public string Batch { get; set; }

	public DateTime PlanStartTime { get; set; }

	public DateTime PlanEndTime { get; set; }

	public DateTime? RealStartTime { get; set; }

	public DateTime? RealEndTime { get; set; }

	public long ProducedNumber { get; set; }

	public long ProducedTime { get; set; }

	public long OrderStatus { get; set; }
}
