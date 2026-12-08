using System.Collections.Generic;
using SYC.Common;

namespace SCMSExplorer.Model;

public class ConditionalSetting
{
	public ConditionalTriggerType TriggerType { get; set; }

	public int? TriggerValue { get; set; }

	public string TriggerUnit { get; set; }

	public int? RangeValue { get; set; }

	public string RangeUnit { get; set; }

	public LogicalOperationEnum GroupRelation { get; set; }

	public List<ConditionalSettingGroup> Group { get; set; } = new List<ConditionalSettingGroup>();

	public bool IsChange { get; set; }
}
