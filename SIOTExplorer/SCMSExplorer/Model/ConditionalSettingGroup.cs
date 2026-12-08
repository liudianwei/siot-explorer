using System.Collections.Generic;
using SYC.Common;

namespace SCMSExplorer.Model;

public class ConditionalSettingGroup
{
	public LogicalOperationEnum Relation { get; set; }

	public List<ConditionalSettingItem> Item { get; set; } = new List<ConditionalSettingItem>();

	public int Sort { get; set; }
}
