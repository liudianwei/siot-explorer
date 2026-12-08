using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSUserRight")]
public class SCMSUserRight
{
	[Key]
	public Guid SCMSUserRightID { get; set; }

	[Required]
	public Guid SCMSUserID { get; set; }

	[Required]
	public Guid SCMSRightID { get; set; }
}
