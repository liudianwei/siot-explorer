using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsInnerVariable")]
public class scmsInnerVariable
{
	[Key]
	public Guid vId { get; set; }

	[Required]
	[StringLength(255)]
	[Index]
	public string vName { get; set; }

	public string vDesc { get; set; }

	[Required]
	public string vDataType { get; set; }

	public string vMax { get; set; }

	public string vMin { get; set; }

	public string vExpression { get; set; }

	public string vExpressionDesc { get; set; }

	[Required]
	[Index]
	public Guid vArrayId { get; set; }

	public string vDigit { get; set; }

	[Index]
	public long vAddTime { get; set; }

	public string vInitType { get; set; }

	public string vSettingValue { get; set; }

	public bool aIsHistory { get; set; }

	public int aHistoryFrequency { get; set; }

	public bool aIsStatistics { get; set; }

	public int aType { get; set; }

	public string aLowRang { get; set; }

	public string aHighRang { get; set; }

	public int aDataSpreadType { get; set; }

	public int aTimeRange { get; set; }

	public string aNormalLowRang { get; set; }

	public string aNormalHighRang { get; set; }

	public int aDataRepresent { get; set; }

	public bool aHourSystemVariable { get; set; }

	public bool aDaySystemVariable { get; set; }

	public bool aWeekSystemVariable { get; set; }

	public bool aMonthSystemVariable { get; set; }

	public bool aQuarterSystemVariable { get; set; }

	public bool aYearSystemVariable { get; set; }
}
