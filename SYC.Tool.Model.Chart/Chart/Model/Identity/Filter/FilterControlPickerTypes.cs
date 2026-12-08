namespace Chart.Model.Identity.Filter;

public enum FilterControlPickerTypes : long
{
	None = 0L,
	BeginTime = 1L,
	EndTime = 2L,
	TimeUnit = 4L,
	Shift = 8L,
	Query = 32L,
	BeginAndEndTimeAndQuery = 35L,
	All = long.MaxValue
}
