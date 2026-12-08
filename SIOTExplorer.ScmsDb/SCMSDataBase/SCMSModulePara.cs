using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSModulePara")]
public class SCMSModulePara
{
	[Key]
	public Guid ModuleParaId { get; set; }

	public Guid SCMSModelID { get; set; }

	[Required]
	public string ParaType { get; set; }

	[Required]
	public string ParaName { get; set; }

	public string DefaultValue { get; set; }
}
