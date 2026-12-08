using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSLoginRecord")]
public class SCMSLoginRecord
{
	[Key]
	public Guid ID { get; set; }

	[Required]
	public string UserName { get; set; }

	public DateTime Time { get; set; }

	[Required]
	public string Type { get; set; }
}
