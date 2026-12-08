using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSCpkRule")]
public class SCMSCpkRule
{
	[Key]
	public Guid RuleId { get; set; }

	[Required]
	public string RName { get; set; }

	[Required]
	public string RuleParam { get; set; }

	[Required]
	public string RuleParamValue { get; set; }
}
