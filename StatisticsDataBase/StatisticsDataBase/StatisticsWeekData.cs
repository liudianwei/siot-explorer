using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StatisticsDataBase;

[Table("StatisticsWeekData")]
public class StatisticsWeekData
{
	[Key]
	public long Id { get; set; }

	[Required]
	[Index]
	[StringLength(255)]
	public string TagName { get; set; }

	[Index]
	public DateTime RecordDate { get; set; }

	public double Value { get; set; }

	public DateTime? UpdateTime { get; set; }

	public double Sum { get; set; }

	public double Avg { get; set; }

	public double Max { get; set; }

	public double Min { get; set; }

	public string Shift1 { get; set; }

	public string Shift2 { get; set; }

	public string Shift3 { get; set; }

	public string Shift4 { get; set; }

	public string Shift5 { get; set; }

	public string Shift6 { get; set; }
}
