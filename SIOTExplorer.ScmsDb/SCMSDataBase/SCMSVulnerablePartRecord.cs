using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSVulnerablePartRecord")]
public class SCMSVulnerablePartRecord
{
	[Key]
	public Guid RID { get; set; }

	[Required]
	public string VulnerablePartName { get; set; }

	[Required]
	public string VulnerablePartNo { get; set; }

	[Required]
	public Guid AID { get; set; }

	public int OperateDesc { get; set; }

	public string DescParas1 { get; set; }

	public string DescParas2 { get; set; }

	public int ParaUnit1 { get; set; }

	public int ParaUnit2 { get; set; }

	[Required]
	public string Operator { get; set; }

	public DateTime OperateTime { get; set; }

	public string Remarks { get; set; }
}
