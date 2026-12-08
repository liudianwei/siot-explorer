using System;
using Chart.Model;

namespace SCMSExplorerData;

[Serializable]
public class AssociateDateTimePickerItem : NotifyableObject
{
	private string initialTime = "当前时刻";

	private string beforeTimeSecond = "00";

	private string beforeTimeMinute = "00";

	private string beforeTimeHour = "00";

	private string beforeTimeDay = "00";

	private string beforeTimeMonth = "00";

	private string beforeTimeYear = "00";

	[NonSerialized]
	private int dayMaximum = 30;

	public string ID { get; set; }

	public string ElementName { get; set; }

	public string InitialTime
	{
		get
		{
			return initialTime;
		}
		set
		{
			RaisePropertyChanged(ref initialTime, value, "InitialTime");
		}
	}

	public int DayMaximum
	{
		get
		{
			return dayMaximum;
		}
		set
		{
			RaisePropertyChanged(ref dayMaximum, value, "DayMaximum");
		}
	}

	public string BeforeTimeYear
	{
		get
		{
			return beforeTimeYear;
		}
		set
		{
			RaisePropertyChanged(ref beforeTimeYear, value, "BeforeTimeYear");
		}
	}

	public string BeforeTimeMonth
	{
		get
		{
			return beforeTimeMonth;
		}
		set
		{
			RaisePropertyChanged(ref beforeTimeMonth, value, "BeforeTimeMonth");
		}
	}

	public string BeforeTimeDay
	{
		get
		{
			return beforeTimeDay;
		}
		set
		{
			value = GetDate(value);
			RaisePropertyChanged(ref beforeTimeDay, value, "BeforeTimeDay");
		}
	}

	public string BeforeTimeHour
	{
		get
		{
			return beforeTimeHour;
		}
		set
		{
			RaisePropertyChanged(ref beforeTimeHour, value, "BeforeTimeHour");
		}
	}

	public string BeforeTimeMinute
	{
		get
		{
			return beforeTimeMinute;
		}
		set
		{
			RaisePropertyChanged(ref beforeTimeMinute, value, "BeforeTimeMinute");
		}
	}

	public string BeforeTimeSecond
	{
		get
		{
			return beforeTimeSecond;
		}
		set
		{
			RaisePropertyChanged(ref beforeTimeSecond, value, "BeforeTimeSecond");
		}
	}

	public void FlushDate()
	{
		BeforeTimeDay = BeforeTimeDay;
	}

	private string GetDate(string value)
	{
		int month = 0;
		int year = 0;
		if (int.TryParse(BeforeTimeMonth, out month) && int.TryParse(BeforeTimeYear, out year))
		{
			DayMaximum = DateTime.DaysInMonth(2000 + year, month + 1) - 1;
			int day = int.Parse(value);
			return $"{Math.Min(day, DayMaximum):#00}";
		}
		DayMaximum = 0;
		return "00";
	}
}
