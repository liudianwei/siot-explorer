using System;

namespace SCMSExplorerData;

[Serializable]
public class QueryButtonItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public int ExecuteType { get; set; } = 1;

	public string TimedMinute { get; set; } = "*";

	public string TimedHour { get; set; } = "*";

	public string TimedDay { get; set; } = "*";

	public string TimedMonth { get; set; } = "*";

	public string TimedWeek { get; set; } = "?";

	public int ExpressionTriggerType { get; set; } = 1;

	public string Expression { get; set; }
}
