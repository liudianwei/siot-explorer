using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSWorkProject1")]
public class SCMSWorkProject1
{
	[Key]
	public int PID { get; set; }

	[Required]
	public int SID { get; set; }

	[Required]
	public string ProjectName { get; set; }

	public double Upper { get; set; }

	public double Lower { get; set; }

	[Required]
	public string ProjectValueTagName { get; set; }

	public string Unit { get; set; }

	public string Digit { get; set; }

	public int Number { get; set; }
}
