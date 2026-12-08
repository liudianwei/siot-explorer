using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSUnQualitiedReasonInt")]
public class SCMSUnQualitiedReasonInt
{
	[Key]
	public int RID { get; set; }

	[Required]
	public int SID { get; set; }

	public int Value { get; set; }

	[Required]
	public string Reason { get; set; }
}
