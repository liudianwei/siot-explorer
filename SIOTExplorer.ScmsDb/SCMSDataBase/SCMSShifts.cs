using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSShifts")]
public class SCMSShifts
{
	[Key]
	public int sId { get; set; }

	public int sBaseId { get; set; }

	[Required]
	public string sName { get; set; }

	public int sStartHour { get; set; }

	public int sStartMinute { get; set; }

	public int sEndHour { get; set; }

	public int sEndMinute { get; set; }

	public string sColorHex { get; set; }

	public bool sIsDelete { get; set; }

	[NotMapped]
	public bool IsSelectAll { get; set; }

	public override string ToString()
	{
		return sName;
	}
}
