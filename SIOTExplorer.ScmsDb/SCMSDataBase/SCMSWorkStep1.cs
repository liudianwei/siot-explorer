using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSWorkStep1")]
public class SCMSWorkStep1
{
	[Key]
	public int SID { get; set; }

	[Required]
	public int WID { get; set; }

	[Required]
	public string StepName { get; set; }

	[Required]
	public string ProductIDTagName { get; set; }

	public int FinishType { get; set; }

	[Required]
	public string FinishTagName1 { get; set; }

	public string FinishTagName2 { get; set; }

	public int QualitiedType { get; set; }

	public string IsQualitiedTagName { get; set; }

	public int ReasonType { get; set; }

	public string IntTypeTagName { get; set; }

	public int Number { get; set; }
}
