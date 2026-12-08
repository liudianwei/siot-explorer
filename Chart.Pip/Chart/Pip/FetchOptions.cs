namespace Chart.Pip;

public class FetchOptions
{
	public bool StatisticsAllShifts { get; set; }

	public bool SkipStatisticRowToColumn { get; set; }

	public bool SkipExternalDataCombine { get; set; }

	public bool SkipExternalRowToColumn { get; set; }

	public bool ExternalFieldGroup { get; set; }

	public bool SkipFormatterTime { get; set; }

	public int? Limit { get; set; }

	public bool IntervalFetch { get; set; }
}
