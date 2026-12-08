using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSSparePartAccount")]
public class SCMSSparePartAccount
{
	[Key]
	public Guid AID { get; set; }

	public string DetailSparePartType { get; set; }

	public string DetailWarehouseLocation { get; set; }

	[Required]
	public string SparePartName { get; set; }

	[Required]
	public string SparePartNo { get; set; }

	[Required]
	public string SparePartType { get; set; }

	public string SparePartModel { get; set; }

	public string Manufactor { get; set; }

	[Required]
	public string WarehouseLocation { get; set; }

	public DateTime ServiceLife { get; set; }

	public string Unit { get; set; }

	public string UnitPrice { get; set; }

	public double StockUpper { get; set; }

	public double StockLower { get; set; }

	public double CurrentStock { get; set; }

	public string Remarks { get; set; }

	public DateTime AddTime { get; set; }
}
