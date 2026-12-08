using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsShifts")]
public class scmsShifts
{
	[Key]
	public int sId { get; set; }

	[Required]
	public string sName { get; set; }

	public int sStartHour { get; set; }

	public int sStartMinute { get; set; }

	public int sEndHour { get; set; }

	public int sEndMinute { get; set; }
}
