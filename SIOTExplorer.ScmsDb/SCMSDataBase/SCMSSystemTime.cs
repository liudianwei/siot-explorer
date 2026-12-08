using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

public class SCMSSystemTime
{
	[Key]
	[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
	public short Id { get; set; }

	public string Name { get; set; }
}
