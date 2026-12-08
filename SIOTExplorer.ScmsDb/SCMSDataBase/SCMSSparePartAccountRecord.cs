using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSSparePartAccountRecord")]
public class SCMSSparePartAccountRecord
{
	[Key]
	public Guid RID { get; set; }

	[Required]
	public string SparePartName { get; set; }

	[Required]
	public string SparePartNo { get; set; }

	public int OperateDesc { get; set; }

	[Required]
	public string Operator { get; set; }

	public DateTime OperateTime { get; set; }
}
