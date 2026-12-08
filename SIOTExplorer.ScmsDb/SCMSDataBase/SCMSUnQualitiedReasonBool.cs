using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSUnQualitiedReasonBool")]
public class SCMSUnQualitiedReasonBool
{
	[Key]
	public int RID { get; set; }

	[Required]
	public int SID { get; set; }

	[Required]
	public string TagName { get; set; }

	[Required]
	public string Reason { get; set; }

	public bool IsReset { get; set; }
}
