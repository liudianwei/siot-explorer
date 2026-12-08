using System.ComponentModel;

namespace SCMSExplorer.Model;

public enum ConditionalTriggerType
{
	[Description("瞬时")]
	Instant,
	[Description("持续")]
	Continuance,
	[Description("累计上升沿")]
	CumulativeRise,
	[Description("累计下降沿")]
	CumulativeDecline
}
