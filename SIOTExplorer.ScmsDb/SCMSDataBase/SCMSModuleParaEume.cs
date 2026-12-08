using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSModuleParaEume")]
public class SCMSModuleParaEume
{
	[Key]
	public Guid ParaEumeId { get; set; }

	public Guid ModuleParaId { get; set; }

	public Guid SCMSChildMenuID { get; set; }

	[Required]
	public string ParaEume { get; set; }
}
