using System.Collections.Generic;
using System.Drawing;
using Chart.Model.Identity;

namespace Chart.Line;

public static class LineThemeColorPalettes
{
	public static ColorScheme LightTheme1 { get; } = new ColorScheme(Color.FromArgb(-6387713), Color.FromArgb(-10955265), Color.FromArgb(-150678), Color.FromArgb(-9196289), Color.FromArgb(-141974), Color.FromArgb(-162198));

	public static ColorScheme LightTheme2 { get; } = new ColorScheme(Color.FromArgb(-10834433), Color.FromArgb(-13012993), Color.FromArgb(-15209784), Color.FromArgb(-935092), Color.FromArgb(-5266443), Color.FromArgb(-16722808));

	public static ColorScheme LightTheme3 { get; } = new ColorScheme(Color.FromArgb(-12496680), Color.FromArgb(-13059955), Color.FromArgb(-1551999), Color.FromArgb(-6450435), Color.FromArgb(-15239713), Color.FromArgb(-609409));

	public static ColorScheme LightTheme4 { get; } = new ColorScheme(Color.FromArgb(-12028171), Color.FromArgb(-215205), Color.FromArgb(-13777196), Color.FromArgb(-10659637), Color.FromArgb(-14569358), Color.FromArgb(-13999105));

	public static ColorScheme DarkTheme1 { get; } = LightTheme1;

	public static ColorScheme DarkTheme2 { get; } = LightTheme2;

	public static ColorScheme DarkTheme3 { get; } = LightTheme3;

	public static ColorScheme DarkTheme4 { get; } = LightTheme4;

	public static IReadOnlyList<ColorScheme> KnowLightThemes { get; } = new ColorScheme[4] { LightTheme1, LightTheme2, LightTheme3, LightTheme4 };

	public static IReadOnlyList<ColorScheme> KnowDarkThemes { get; } = new ColorScheme[4] { DarkTheme1, DarkTheme2, DarkTheme3, DarkTheme4 };

	public static GradientStopScheme LinearLightTheme1 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-13417800), 0.0), new GradientStopEntity(Color.FromArgb(-11444280), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-15154258), 0.0), new GradientStopEntity(Color.FromArgb(-16480391), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-9810264), 0.0), new GradientStopEntity(Color.FromArgb(-6918670), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-3571162), 0.0), new GradientStopEntity(Color.FromArgb(-279712), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-12952861), 0.0), new GradientStopEntity(Color.FromArgb(-10380815), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-16663335), 0.0), new GradientStopEntity(Color.FromArgb(-15104280), 1.0)));

	public static GradientStopScheme LinearLightTheme2 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-16663335), 0.0), new GradientStopEntity(Color.FromArgb(-14907417), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-9089370), 0.0), new GradientStopEntity(Color.FromArgb(-10445837), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-223700), 0.0), new GradientStopEntity(Color.FromArgb(-672160), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-15098525), 0.0), new GradientStopEntity(Color.FromArgb(-12797294), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-9667585), 0.0), new GradientStopEntity(Color.FromArgb(-14659590), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-408320), 0.0), new GradientStopEntity(Color.FromArgb(-469760), 1.0)));

	public static GradientStopScheme LinearLightTheme3 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.LightBlue, 1.0)));

	public static GradientStopScheme LinearLightTheme4 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.DarkOrange, 1.0)));

	public static GradientStopScheme LinearDarkTheme1 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.DarkGreen, 1.0)));

	public static GradientStopScheme LinearDarkTheme2 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Red, 1.0)));

	public static GradientStopScheme LinearDarkTheme3 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.DarkGoldenrod, 1.0)));

	public static GradientStopScheme LinearDarkTheme4 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.DarkBlue, 1.0)));

	public static IReadOnlyList<GradientStopScheme> KnowLinearLightThemes { get; } = new GradientStopScheme[2] { LinearLightTheme1, LinearLightTheme2 };

	public static IReadOnlyList<GradientStopScheme> KnowLinearDarkThemes { get; } = new GradientStopScheme[2] { LinearDarkTheme1, LinearDarkTheme2 };

	public static ColorSchemeCollection CreateLightColorSchemeCollection()
	{
		return new ColorSchemeCollection(KnowLightThemes);
	}

	public static ColorSchemeCollection CreateDarkColorSchemeCollection()
	{
		return new ColorSchemeCollection(KnowDarkThemes);
	}

	public static GradientStopSchemeCollection CreateLinearLightSchemeCollection()
	{
		return new GradientStopSchemeCollection(KnowLinearLightThemes);
	}

	public static GradientStopSchemeCollection CreateLinearDarkSchemeCollection()
	{
		return new GradientStopSchemeCollection(KnowLinearDarkThemes);
	}
}
