using System;

namespace SCMSExplorerData;

[Serializable]
public class AlarmGroupItem
{
	public string GroupID { get; set; }

	public string ElementName { get; set; }

	public bool IsAlarmDataGridHeadersVisibility { get; set; }

	public bool IsAlarmAmountVisibility { get; set; }

	public bool IsOrderByAsc { get; set; }

	public string AlarmFormat { get; set; }
}
