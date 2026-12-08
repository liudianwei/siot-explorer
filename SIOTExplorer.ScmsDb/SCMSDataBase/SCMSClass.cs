using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSClass")]
public class SCMSClass
{
	[NotMapped]
	public int Index { get; set; }

	[Key]
	public Guid sId { get; set; }

	[Required]
	public string sName { get; set; }

	public string sRemark { get; set; }

	[DefaultValue(false)]
	public bool sIsDelete { get; set; }

	public DateTime sCreateDate { get; set; }

	[NotMapped]
	public bool IsSelectAll { get; set; }

	public override string ToString()
	{
		return sName;
	}
}
