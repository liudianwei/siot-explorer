using System;

namespace SYCUserControl;

public class AlarmInfo
{
	public Guid ID { get; set; }

	public int NO { get; set; }

	public DateTime DateTime { get; set; }

	public string Info { get; set; }

	public bool IsUnconfirmedAlarm { get; set; }
}
