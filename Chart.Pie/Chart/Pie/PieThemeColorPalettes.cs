using System.Collections.Generic;
using System.Drawing;
using Chart.Model.Identity;

namespace Chart.Pie;

public static class PieThemeColorPalettes
{
	public static ColorScheme LightTheme1 { get; } = new ColorScheme(Color.FromArgb(-10834433), Color.FromArgb(-13012993), Color.FromArgb(-15209784), Color.FromArgb(-16722808), Color.FromArgb(-5266443), Color.FromArgb(-935092));

	public static ColorScheme LightTheme2 { get; } = new ColorScheme(Color.FromArgb(-6387713), Color.FromArgb(-10955265), Color.FromArgb(-150678), Color.FromArgb(-9196289), Color.FromArgb(-141974), Color.FromArgb(-162198));

	public static ColorScheme DarkTheme1 { get; } = new ColorScheme(Color.FromArgb(-6387713), Color.FromArgb(-10955265), Color.FromArgb(-150678), Color.FromArgb(-9196289), Color.FromArgb(-141974), Color.FromArgb(-162198));

	public static ColorScheme DarkTheme2 { get; } = new ColorScheme(Color.FromArgb(-10834433), Color.FromArgb(-13012993), Color.FromArgb(-15209784), Color.FromArgb(-16722808), Color.FromArgb(-5266443), Color.FromArgb(-935092));

	public static IReadOnlyList<ColorScheme> KnowLightThemes { get; } = new ColorScheme[2] { LightTheme1, LightTheme2 };

	public static IReadOnlyList<ColorScheme> KnowDarkThemes { get; } = new ColorScheme[2] { DarkTheme1, DarkTheme2 };

	public static GradientStopScheme LinearLightTheme1 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-9669164), 0.0), new GradientStopEntity(Color.FromArgb(-12951623), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-26277), 0.0), new GradientStopEntity(Color.FromArgb(-34193), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-9196289), 0.0), new GradientStopEntity(Color.FromArgb(-9196289), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-222174), 0.0), new GradientStopEntity(Color.FromArgb(-222174), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-5859636), 0.0), new GradientStopEntity(Color.FromArgb(-6909983), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-9193729), 0.0), new GradientStopEntity(Color.FromArgb(-9185793), 1.0)));

	public static GradientStopScheme LinearLightTheme2 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-12679949), 0.0), new GradientStopEntity(Color.FromArgb(-12084745), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-146567), 0.0), new GradientStopEntity(Color.FromArgb(-612008), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-14952023), 0.0), new GradientStopEntity(Color.FromArgb(-15874678), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-9196289), 0.0), new GradientStopEntity(Color.FromArgb(-9196289), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-5792270), 0.0), new GradientStopEntity(Color.FromArgb(-7829787), 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-8732931), 0.0), new GradientStopEntity(Color.FromArgb(-10902788), 1.0)));

	public static GradientStopScheme LinearDarkTheme1 { get; } = LinearLightTheme1;

	public static GradientStopScheme LinearDarkTheme2 { get; } = LinearLightTheme2;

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
