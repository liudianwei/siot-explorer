using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSModel")]
public class SCMSModel
{
	[Key]
	public Guid SCMSModelID { get; set; }

	[Required]
	public Guid SCMSGroupID { get; set; }

	[Required]
	public string SCMSModelKey { get; set; }

	[Required]
	public string SCMSModelName { get; set; }

	[Required]
	public bool SCMSModelValid { get; set; }
}
