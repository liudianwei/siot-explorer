using System;
using System.Collections.Generic;

namespace SCMSExplorer.Pages.TabPages;

[Serializable]
public class AlarmDataItem
{
	public Guid ID { get; set; }

	public int Number { get; set; }

	public Guid vId { get; set; }

	public string Name { get; set; }

	public string Address { get; set; }

	public string DataType { get; set; }

	public string Desc { get; set; }

	public string AlarmType { get; set; }

	public string Limit { get; set; }

	public List<string> ConditionList { get; set; }

	public string Condition { get; set; }

	public string Text { get; set; }

	public string Device { get; set; }

	public level1Opt Level { get; set; }

	public long AddTime { get; set; }
}
