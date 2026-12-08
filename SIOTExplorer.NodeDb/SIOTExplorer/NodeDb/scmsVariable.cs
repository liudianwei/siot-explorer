using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsVariable")]
public class scmsVariable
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

	[Required]
	public string vAddress { get; set; }

	[Required]
	[Index]
	public Guid vArrayId { get; set; }

	public string vStringLength { get; set; }

	public string vZoom { get; set; }

	public string vDigit { get; set; }

	public int vRule { get; set; }

	[Index]
	public long vAddTime { get; set; }

	public int vMode { get; set; }

	public int vInterval { get; set; }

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
