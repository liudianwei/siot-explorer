using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSUser")]
public class SCMSUser
{
	[Key]
	public Guid SCMSUserID { get; set; }

	[Required]
	public Guid SCMSRoleID { get; set; }

	[Required]
	public string SCMSUserAccount { get; set; }

	[Required]
	public string SCMSUserName { get; set; }

	public string Phone { get; set; }

	public string Email { get; set; }

	[Required]
	public string Password { get; set; }

	public DateTime? CancleTime { get; set; }
}
