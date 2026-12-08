namespace Chart.Model.Identity;

public static class KnowConstCollections
{
	public static int[] TitleFontSizes { get; } = new int[15]
	{
		6, 8, 10, 12, 14, 16, 18, 20, 22, 24,
		26, 28, 36, 48, 72
	};

	public static string[] PieRadius { get; } = new string[8] { "30%", "40%", "50%", "55%", "60%", "70%", "80%", "90%" };

	public static DescribableValue<LegendPositions>[] KnowLegendPositions { get; } = new DescribableValue<LegendPositions>[3]
	{
		new DescribableValue<LegendPositions>("右侧", LegendPositions.Right),
		new DescribableValue<LegendPositions>("底部", LegendPositions.Bottom),
		new DescribableValue<LegendPositions>("顶部", LegendPositions.Top)
	};

	public static DescribableValue<AuxiliaryLineTypes>[] KnowAuxiliaryLineTypes { get; } = new DescribableValue<AuxiliaryLineTypes>[2]
	{
		new DescribableValue<AuxiliaryLineTypes>("固定值", AuxiliaryLineTypes.Const),
		new DescribableValue<AuxiliaryLineTypes>("计算值", AuxiliaryLineTypes.FromVariable)
	};

	public static DescribableValue<DataTypes>[] KnowDataTypes { get; } = new DescribableValue<DataTypes>[3]
	{
		new DescribableValue<DataTypes>("柱形", DataTypes.Bar),
		new DescribableValue<DataTypes>("折线", DataTypes.Line),
		new DescribableValue<DataTypes>("仪表盘", DataTypes.Gauge)
	};
}
