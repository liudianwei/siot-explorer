using System.Collections.Generic;
using System.Drawing;
using Chart.Model.Identity;

namespace Chart.Dashboard;

public static class DashboardThemeColorPalettes
{
	public static ColorScheme LightTheme1 { get; } = new ColorScheme(Color.FromArgb(-14837249), Color.FromArgb(-6975518), Color.FromArgb(-40607));

	public static ColorScheme LightTheme2 { get; } = new ColorScheme(Color.FromArgb(-14569358), Color.FromArgb(-13999105), Color.FromArgb(-544432));

	public static ColorScheme LightTheme3 { get; } = new ColorScheme(Color.FromArgb(-23645), Color.FromArgb(-8052), Color.FromArgb(-11158791), Color.FromArgb(-7216385));

	public static ColorScheme LightTheme4 { get; } = new ColorScheme(Color.FromArgb(-12366478), Color.FromArgb(-13144848), Color.FromArgb(-11811104), Color.FromArgb(-4403756));

	public static ColorScheme DarkTheme1 { get; } = LightTheme1;

	public static ColorScheme DarkTheme2 { get; } = LightTheme2;

	public static ColorScheme DarkTheme3 { get; } = LightTheme3;

	public static ColorScheme DarkTheme4 { get; } = LightTheme4;

	public static IReadOnlyList<ColorScheme> KnowLightThemes { get; } = new ColorScheme[4] { LightTheme1, LightTheme2, LightTheme3, LightTheme4 };

	public static IReadOnlyList<ColorScheme> KnowDarkThemes { get; } = new ColorScheme[4] { DarkTheme1, DarkTheme2, DarkTheme3, DarkTheme4 };

	public static GradientStopScheme LinearLightTheme1 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-16402725), 0.0), new GradientStopEntity(Color.FromArgb(-15102234), 1.0)));

	public static GradientStopScheme LinearLightTheme2 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.FromArgb(-6385450), 0.0), new GradientStopEntity(Color.FromArgb(-944786), 1.0)));

	public static GradientStopScheme LinearLightTheme3 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.LightBlue, 1.0)));

	public static GradientStopScheme LinearLightTheme4 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.DarkOrange, 1.0)));

	public static GradientStopScheme LinearDarkTheme1 { get; } = LinearLightTheme1;

	public static GradientStopScheme LinearDarkTheme2 { get; } = LinearLightTheme2;

	public static GradientStopScheme LinearDarkTheme3 { get; } = LinearLightTheme3;

	public static GradientStopScheme LinearDarkTheme4 { get; } = LinearLightTheme4;

	public static IReadOnlyList<GradientStopScheme> KnowLinearLightThemes { get; } = new GradientStopScheme[4] { LinearLightTheme1, LinearLightTheme2, LinearLightTheme3, LinearLightTheme4 };

	public static IReadOnlyList<GradientStopScheme> KnowLinearDarkThemes { get; } = new GradientStopScheme[4] { LinearDarkTheme1, LinearDarkTheme2, LinearDarkTheme3, LinearDarkTheme4 };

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
