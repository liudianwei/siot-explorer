using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SYC.Common;

namespace SCMSDataBase.Entity;

[Table("SCMSAppFormDesignData")]
public class SCMSAppFormDesignData : EntityBase
{
	[Key]
	public Guid FormID { get; set; }

	[Required]
	public string Data { get; set; }
}
