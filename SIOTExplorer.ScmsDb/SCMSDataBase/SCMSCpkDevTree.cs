using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSCpkDevTree")]
public class SCMSCpkDevTree
{
	[Key]
	public Guid NodeId { get; set; }

	[Required]
	public string RName { get; set; }

	public string RuleParam { get; set; }

	public Guid? NodeFatheId { get; set; }

	public string NodeType { get; set; }
}
