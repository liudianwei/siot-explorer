using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SYC.Common;

namespace SCMSDataBase.Entity;

[Table("SCMSAppFormGroup")]
public class SCMSAppFormGroup : EntityBase
{
	[Key]
	public Guid SCMSAppGroupID { get; set; }

	[Required]
	public string SCMSAppGroupName { get; set; }

	public int SCMSAppGroupRank { get; set; }

	[NotMapped]
	public IEnumerable<SCMSAppForm> SCMSAppForms { get; set; }
}
