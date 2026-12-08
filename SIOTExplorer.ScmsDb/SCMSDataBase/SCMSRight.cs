using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSRight")]
public class SCMSRight
{
	[Key]
	public Guid SCMSRightID { get; set; }

	[Required]
	public Guid SCMSChildMenuID { get; set; }

	[Required]
	public Guid SCMSModelRightID { get; set; }

	[Required]
	public int SCMSModelRightNo { get; set; } = 1;

	[Required]
	public string SCMSModelRightName { get; set; }

	[Required]
	public string SCMSModelRightDescribe { get; set; }
}
