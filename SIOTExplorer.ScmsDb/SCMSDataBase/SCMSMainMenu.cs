using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSMainMenu")]
public class SCMSMainMenu
{
	[Key]
	public Guid SCMSMainMenuID { get; set; }

	[Required]
	public string SCMSMainMenuKey { get; set; }

	[Required]
	public string SCMSMainMenuName { get; set; }

	[Required]
	public bool SCMSIsActivate { get; set; }

	public int SCMSMainMenuRank { get; set; }

	public SCMSTargetFors TargetFor { get; set; }
}
