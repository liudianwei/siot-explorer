using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSWorkSection1")]
public class SCMSWorkSection1
{
	[Key]
	public int WID { get; set; }

	[Required]
	public string WorkName { get; set; }

	public int Number { get; set; }
}
