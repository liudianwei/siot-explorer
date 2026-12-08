using System.ComponentModel;

namespace SYC.Common;

public enum SelfAdaptionMode
{
	[Description("适应屏幕")]
	FitScreen,
	[Description("原始大小")]
	OriginalSize,
	[Description("适应宽")]
	SelfAdaptionWidth,
	[Description("适应高")]
	SelfAdaptionHeight
}
