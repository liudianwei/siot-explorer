using System;
using System.Windows.Controls;

namespace ProductFlow.Flushing;

public class RandomProductContentAdapter : IndexProductContentAdapter
{
	private static readonly Random random = new Random();

	public int Min { get; set; }

	public int Max { get; set; } = int.MaxValue;

	protected override void SetContent(IProductContentMakeContext context, Border container, TextBlock textBlock)
	{
		textBlock.Text = random.Next(Min, Max).ToString();
	}

	public static RandomProductContentAdapter FromRange(int min, int max)
	{
		return new RandomProductContentAdapter
		{
			Min = min,
			Max = max
		};
	}

	public static RandomProductContentAdapter FromFullInt()
	{
		return new RandomProductContentAdapter
		{
			Min = int.MinValue,
			Max = int.MaxValue
		};
	}
}
