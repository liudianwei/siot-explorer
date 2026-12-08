using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSRole")]
public class SCMSRole
{
	[Key]
	public Guid SCMSRoleID { get; set; }

	[Required]
	public string SCMSRoleName { get; set; }

	[Required]
	public string SCMSRoleDescribe { get; set; }

	[Required]
	public Guid UpdateUserID { get; set; }

	[Required]
	public DateTime UpdateTime { get; set; }

	public DateTime? CancleTime { get; set; }
}
