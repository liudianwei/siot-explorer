using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsAlarmArray")]
public class scmsAlarmArray
{
	[Key]
	public Guid aArrayId { get; set; }

	[Required]
	public string aArrayName { get; set; }
}
