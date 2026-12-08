using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSEquipmentAccountRecord")]
public class SCMSEquipmentAccountRecord
{
	[Key]
	public Guid RID { get; set; }

	[Required]
	public string DeviceName { get; set; }

	[Required]
	public string DeviceNo { get; set; }

	public int OperateDesc { get; set; }

	[Required]
	public string Operator { get; set; }

	public DateTime OperateTime { get; set; }
}
