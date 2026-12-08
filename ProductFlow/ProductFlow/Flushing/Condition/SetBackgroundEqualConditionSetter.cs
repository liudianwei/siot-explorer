using System;
using System.Windows.Controls;
using System.Windows.Media;
using Chart.Model;
using Chart.Model.Identity;

namespace ProductFlow.Flushing.Condition;

[Serializable]
public class SetBackgroundEqualConditionSetter : EqualConditionSetter
{
	private ColorEntity equalColor;

	private ColorEntity notEqualColor;

	public ColorEntity NotEqualColor
	{
		get
		{
			return notEqualColor;
		}
		set
		{
			RaisePropertyChanged(ref notEqualColor, value, "NotEqualColor");
		}
	}

	public ColorEntity EqualColor
	{
		get
		{
			return equalColor;
		}
		set
		{
			RaisePropertyChanged(ref equalColor, value, "EqualColor");
		}
	}

	protected override void OnEqual(IProductContentMakeContext context, StringValue value)
	{
		if (EqualColor != null && context.SourceElement != null)
		{
			if (context.SourceElement is Control)
			{
				((Control)context.SourceElement).Background = new SolidColorBrush(EqualColor);
			}
			else if (context.SourceElement is TextBlock)
			{
				((TextBlock)context.SourceElement).Background = new SolidColorBrush(EqualColor);
			}
		}
	}

	protected override void OnNotEqual(IProductContentMakeContext context, StringValue value)
	{
		if (NotEqualColor != null && context.SourceElement != null)
		{
			if (context.SourceElement is Control)
			{
				((Control)context.SourceElement).Background = new SolidColorBrush(NotEqualColor);
			}
			else if (context.SourceElement is TextBlock)
			{
				((TextBlock)context.SourceElement).Background = new SolidColorBrush(NotEqualColor);
			}
		}
	}
}
