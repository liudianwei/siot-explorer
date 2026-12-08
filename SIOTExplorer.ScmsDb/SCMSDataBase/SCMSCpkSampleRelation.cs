using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSCpkSampleRelation")]
public class SCMSCpkSampleRelation
{
	[Key]
	public Guid SampleID { get; set; }

	public Guid HisId { get; set; }

	public string SampleValue { get; set; }
}
