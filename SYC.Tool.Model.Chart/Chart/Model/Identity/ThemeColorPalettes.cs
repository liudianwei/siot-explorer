using System.Collections.Generic;
using System.Drawing;

namespace Chart.Model.Identity;

public static class ThemeColorPalettes
{
	public static ColorScheme LightTheme1 { get; } = new ColorScheme(Color.FromArgb(-23645), Color.FromArgb(-8052), Color.FromArgb(-11158791), Color.FromArgb(-7216385), Color.FromArgb(-8260388), Color.FromArgb(-3866642));

	public static ColorScheme LightTheme2 { get; } = new ColorScheme(Color.FromArgb(-12366478), Color.FromArgb(-13144848), Color.FromArgb(-11811104), Color.FromArgb(-4403756), Color.FromArgb(-7740905), Color.FromArgb(-14968724));

	public static ColorScheme LightTheme3 { get; } = new ColorScheme(Color.FromArgb(-23645), Color.FromArgb(-8052), Color.FromArgb(-11158791), Color.FromArgb(-7216385), Color.FromArgb(-8260388), Color.FromArgb(-3866642));

	public static ColorScheme LightTheme4 { get; } = new ColorScheme(Color.FromArgb(-12366478), Color.FromArgb(-13144848), Color.FromArgb(-11811104), Color.FromArgb(-4403756), Color.FromArgb(-7740905), Color.FromArgb(-14968724));

	public static ColorScheme DarkTheme1 { get; } = new ColorScheme(Color.FromArgb(-3947063), Color.FromArgb(-13083421), Color.FromArgb(-10447106), Color.FromArgb(-10327916), Color.FromArgb(-1021567), Color.FromArgb(-284999));

	public static ColorScheme DarkTheme2 { get; } = new ColorScheme(Color.FromArgb(-11109387), Color.FromArgb(-10571525), Color.FromArgb(-15810), Color.FromArgb(-11314833), Color.FromArgb(-7744719), Color.FromArgb(-23727));

	public static ColorScheme DarkTheme3 { get; } = new ColorScheme(Color.FromArgb(-3947063), Color.FromArgb(-13083421), Color.FromArgb(-10447106), Color.FromArgb(-10327916), Color.FromArgb(-1021567), Color.FromArgb(-284999));

	public static ColorScheme DarkTheme4 { get; } = new ColorScheme(Color.FromArgb(-11109387), Color.FromArgb(-10571525), Color.FromArgb(-15810), Color.FromArgb(-11314833), Color.FromArgb(-7744719), Color.FromArgb(-23727));

	public static IReadOnlyList<ColorScheme> KnowLightThemes { get; } = new ColorScheme[4] { LightTheme1, LightTheme2, LightTheme3, LightTheme4 };

	public static IReadOnlyList<ColorScheme> KnowDarkThemes { get; } = new ColorScheme[4] { DarkTheme1, DarkTheme2, DarkTheme3, DarkTheme4 };

	public static GradientStopScheme LinearLightTheme1 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Red, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Blue, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Black, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.DarkGoldenrod, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.LightGoldenrodYellow, 1.0)));

	public static GradientStopScheme LinearLightTheme2 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.OliveDrab, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Gray, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Green, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Orange, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Yellow, 1.0)));

	public static GradientStopScheme LinearDarkTheme1 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.OliveDrab, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Gray, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Green, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Orange, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Yellow, 1.0)));

	public static GradientStopScheme LinearDarkTheme2 { get; } = new GradientStopScheme(new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Red, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Blue, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.Black, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.DarkGoldenrod, 1.0)), new LinearBrushEntity(new GradientStopEntity(Color.White, 0.0), new GradientStopEntity(Color.LightGoldenrodYellow, 1.0)));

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
