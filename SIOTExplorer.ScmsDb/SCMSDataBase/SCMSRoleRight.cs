using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSRoleRight")]
public class SCMSRoleRight
{
	[Key]
	public Guid SCMSRoleRightID { get; set; }

	public Guid SCMSRoleID { get; set; }

	public Guid SCMSRightID { get; set; }
}
