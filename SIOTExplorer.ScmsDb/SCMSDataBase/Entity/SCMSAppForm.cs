using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SYC.Common;

namespace SCMSDataBase.Entity;

[Table("SCMSAppForm")]
public class SCMSAppForm : EntityBase
{
	[Required]
	public Guid SCMSAppGroupID { get; set; }

	[Required]
	public Guid SCMSAppFormID { get; set; }

	[Required]
	public string SCMSAppFormName { get; set; }

	public int SCMSAppFormRank { get; set; }

	[NotMapped]
	public int SCMSAppFormDataCount { get; set; }
}
