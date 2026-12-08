using System.ComponentModel;

namespace SCMSExplorer.Model;

public enum ConditionalTimeUnit
{
	[Description("秒")]
	Second,
	[Description("分")]
	Minute,
	[Description("时")]
	Hour,
	[Description("天")]
	Day
}
