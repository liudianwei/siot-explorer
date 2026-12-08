using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsAlarmType")]
public class scmsAlarmType
{
	[Key]
	public Guid tId { get; set; }

	public int tNO { get; set; }

	[Required]
	public string tName { get; set; }
}
