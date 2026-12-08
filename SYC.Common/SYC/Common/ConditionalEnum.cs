using System.ComponentModel;

namespace SYC.Common;

public enum ConditionalEnum
{
	[Description("数据变化时")]
	DataChange,
	[Description("==")]
	Equals,
	[Description(">=")]
	GreaterThanOrEquals,
	[Description("<=")]
	LessThanOrEquals,
	[Description("!=")]
	NotEquals,
	[Description(">")]
	GreaterThan,
	[Description("<")]
	LessThan
}
