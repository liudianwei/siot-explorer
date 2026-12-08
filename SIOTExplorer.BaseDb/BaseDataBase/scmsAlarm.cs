using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsAlarm")]
public class scmsAlarm
{
	[Key]
	public Guid aId { get; set; }

	[Required]
	public string vName { get; set; }

	[Required]
	public Guid aArrayId { get; set; }

	[Required]
	public string aType { get; set; }

	[Required]
	public string aLimit { get; set; }

	[Required]
	public string aCondition { get; set; }

	[Required]
	public string aText { get; set; }

	[Required]
	public string aLevel { get; set; }

	[Required]
	public string aDevice { get; set; }

	public string vCompareName { get; set; }

	[Required]
	public int aCompareType { get; set; }

	public long aAddTime { get; set; }
}
