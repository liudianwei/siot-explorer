using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StatisticsDataBase;

[Table("StatisticsHourData")]
public class StatisticsHourData
{
	[Key]
	public long Id { get; set; }

	[Required]
	[Index]
	[StringLength(255)]
	public string TagName { get; set; }

	[Index]
	public DateTime RecordDate { get; set; }

	[Index]
	public int Hour { get; set; }

	public double Value { get; set; }
}
