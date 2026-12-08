using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSChildMenu")]
public class SCMSChildMenu
{
	[Key]
	public Guid SCMSChildMenuID { get; set; }

	[Required]
	public Guid SCMSMainMenuID { get; set; }

	[Required]
	public Guid SCMSModelID { get; set; }

	[Required]
	public string SCMSChildMenuKey { get; set; }

	[Required]
	public string SCMSChildMenuName { get; set; }

	[Required]
	public string SCMSMenuType { get; set; }

	[Required]
	public bool SCMSIsActivate { get; set; }

	public int SCMSChildMenuRank { get; set; }

	public SCMSTargetFors TargetFor { get; set; }
}
