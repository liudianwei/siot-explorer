using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSEquipmentAccount")]
public class SCMSEquipmentAccount
{
	[Key]
	public Guid AID { get; set; }

	public string DevicePath { get; set; }

	public string InstallPath { get; set; }

	[Required]
	public string DeviceName { get; set; }

	[Required]
	public string DeviceNo { get; set; }

	[Required]
	public string DeviceType { get; set; }

	public string DeviceModel { get; set; }

	[Required]
	public string AssetsNo { get; set; }

	[Required]
	public string InstallationLocation { get; set; }

	public string Department { get; set; }

	[Required]
	public string PersonInCharge { get; set; }

	public string Manufactor { get; set; }

	public string DepreciationLife { get; set; }

	public DateTime PurchaseTime { get; set; }

	public string PurchaseAmount { get; set; }

	public string Salesman { get; set; }

	public string Contact { get; set; }

	public DateTime CheckTime { get; set; }

	public DateTime EnableTime { get; set; }

	public int DeviceStatus { get; set; }

	public int QualityStatus { get; set; }

	public string Remarks { get; set; }

	public DateTime AddTime { get; set; }
}
