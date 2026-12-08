using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using Chart.Model.Attributes;
using Chart.Model.Identity.Filter;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Chart.Model.Identity;

[Serializable]
public abstract class ChartElement<TVariable, TId> : DesignElement, IVariablesProvider, IMultipleDataElement, IVariableRoundable, IVariableContainer<TVariable, TId>, IVariableContainer<TId> where TVariable : VariableInfoBase<TId>
{
	public static readonly Color DarkBackground = Color.FromArgb(byte.MaxValue, 16, 11, 43);

	public static readonly Color LightBackground = Colors.White;

	public static readonly Color LightTitleForegroundColor = Colors.Black;

	public static readonly Color DarkTitleForegroundColor = Colors.White;

	public static readonly Color LightAxisxColor = Color.FromArgb(byte.MaxValue, 51, 51, 51);

	public static readonly Color DarkAxisxColor = Colors.White;

	public static readonly string DefaultVariableName = "配置变量";

	private ColorThemeSchemeMap colorSchemeMap;

	private ColorSchemeCollection colorSchemes;

	private DataSourceTypes dataSource;

	private VariableCollection<TVariable, TId> variables;

	private ColorEntity backgroundColor;

	private GradientStopScheme selectedLinearScheme;

	private ColorScheme selectedColorScheme;

	private GradientStopThemeSchemeMap linearSchemeMap;

	private GradientStopSchemeCollection linearSchemes;

	[NonSerialized]
	private TVariable selectedVariable;

	private int selectedColorSechemeIndex = -1;

	private int selectedLinearSchemeIndex = -1;

	private ThemeTypes themeType;

	private bool showBackground;

	private bool schemeUseSolid;

	public bool ShowBackground
	{
		get
		{
			return showBackground;
		}
		set
		{
			RaisePropertyChanged(ref showBackground, value, "ShowBackground");
		}
	}

	public ThemeTypes ThemeType
	{
		get
		{
			return themeType;
		}
		set
		{
			ThemeTypes themeTypes = themeType;
			RaisePropertyChanged(ref themeType, value, "ThemeType");
			if (themeTypes != value)
			{
				UpdateSchemes();
				OnThemeTypeChanged();
			}
		}
	}

	public int SelectedLinearSchemeIndex
	{
		get
		{
			return selectedLinearSchemeIndex;
		}
		set
		{
			RaisePropertyChanged(ref selectedLinearSchemeIndex, value, "SelectedLinearSchemeIndex");
			if (value >= 0 && linearSchemes != null)
			{
				SelectedLinearScheme = LinearSchemes[value];
				schemeUseSolid = false;
			}
			else
			{
				OnSelectedLinearSchemeIndexFail(value);
			}
		}
	}

	[NotMonitor]
	public int SelectedColorSechemeIndex
	{
		get
		{
			return selectedColorSechemeIndex;
		}
		set
		{
			RaisePropertyChanged(ref selectedColorSechemeIndex, value, "SelectedColorSechemeIndex");
			if (value >= 0 && colorSchemes != null)
			{
				SelectedColorScheme = ColorSchemes[value];
				schemeUseSolid = true;
			}
			else
			{
				SelectedColorScheme = null;
			}
		}
	}

	[NotDeep]
	[NotMonitor]
	public TVariable SelectedVariable
	{
		get
		{
			return selectedVariable;
		}
		set
		{
			RaisePropertyChanged(ref selectedVariable, value, "SelectedVariable");
		}
	}

	[NotDeep]
	[NotMonitor]
	public virtual GradientStopScheme SelectedLinearScheme
	{
		get
		{
			return selectedLinearScheme;
		}
		set
		{
			if (value != selectedLinearScheme)
			{
				RaisePropertyChanged(ref selectedLinearScheme, value, "SelectedLinearScheme");
				CurrentLinearChanged?.Invoke(this);
			}
		}
	}

	[NotDeep]
	[NotMonitor]
	public virtual ColorScheme SelectedColorScheme
	{
		get
		{
			return selectedColorScheme;
		}
		protected set
		{
			if (value != selectedColorScheme)
			{
				RaisePropertyChanged(ref selectedColorScheme, value, "SelectedColorScheme");
				CurrentColorChanged?.Invoke(this);
			}
		}
	}

	[NotDeep]
	[NotMonitor]
	public FilterControlPickerCollection ControlPickers { get; }

	[ColorDecorator]
	[Redirect(true, new string[] { "backgroundColor" })]
	public virtual ColorEntity BackgroundColor
	{
		get
		{
			return backgroundColor;
		}
		set
		{
			RaisePropertyChanged(ref backgroundColor, value, "BackgroundColor");
		}
	}

	[CollectionDecorator]
	public virtual VariableCollection<TVariable, TId> Variables
	{
		get
		{
			return variables;
		}
		set
		{
			RaisePropertyChanged(ref variables, value, "Variables");
		}
	}

	[JsonConverter(typeof(StringEnumConverter))]
	public virtual DataSourceTypes DataSource
	{
		get
		{
			return dataSource;
		}
		set
		{
			RaisePropertyChanged(ref dataSource, value, "DataSource");
			DataSourceChanged?.Invoke(this, value);
		}
	}

	[JsonIgnore]
	public virtual GradientStopThemeSchemeMap LinearSchemeMap
	{
		get
		{
			if (linearSchemeMap == null)
			{
				linearSchemeMap = new GradientStopThemeSchemeMap();
			}
			return linearSchemeMap;
		}
	}

	[JsonIgnore]
	public virtual GradientStopSchemeCollection LinearSchemes
	{
		get
		{
			return linearSchemes;
		}
		private set
		{
			RaisePropertyChanged(ref linearSchemes, value, "LinearSchemes");
		}
	}

	[NotMonitor]
	[JsonIgnore]
	public virtual ColorThemeSchemeMap ColorSchemeMap
	{
		get
		{
			if (colorSchemeMap == null)
			{
				colorSchemeMap = new ColorThemeSchemeMap();
			}
			return colorSchemeMap;
		}
	}

	[NotMonitor]
	[JsonIgnore]
	public virtual ColorSchemeCollection ColorSchemes
	{
		get
		{
			return colorSchemes;
		}
		private set
		{
			RaisePropertyChanged(ref colorSchemes, value, "ColorSchemes");
		}
	}

	[field: NonSerialized]
	public event Action<ChartElement<TVariable, TId>> CurrentColorChanged;

	[field: NonSerialized]
	public event Action<ChartElement<TVariable, TId>> CurrentLinearChanged;

	[field: NonSerialized]
	public event Action<ChartElement<TVariable, TId>, DataSourceTypes> DataSourceChanged;

	public ChartElement()
	{
		Variables = new VariableCollection<TVariable, TId>();
		ControlPickers = new FilterControlPickerCollection();
		BackgroundColor = Colors.White;
		ShowBackground = true;
		schemeUseSolid = true;
	}

	protected virtual void OnThemeTypeChanged()
	{
		if (schemeUseSolid)
		{
			int origin = SelectedColorSechemeIndex;
			SelectedColorSechemeIndex = -1;
			SelectedColorSechemeIndex = origin;
		}
		else
		{
			int origin2 = SelectedLinearSchemeIndex;
			SelectedLinearSchemeIndex = -1;
			SelectedLinearSchemeIndex = origin2;
		}
	}

	protected virtual void OnSelectedLinearSchemeIndexFail(int index)
	{
		SelectedLinearScheme = null;
	}

	protected virtual void OnChartElementCurrentColorChanged(ChartElement<TVariable, TId> obj)
	{
		if (obj.Variables != null)
		{
			RoundSetColor(force: true);
		}
	}

	public virtual void RoundSetColor(bool force)
	{
		RoundSetColor(Variables, force);
	}

	protected virtual void RoundSetLinear(VariableCollection<TVariable, TId> variables)
	{
		if (LinearSchemes != null && variables != null && SelectedLinearScheme != null)
		{
			for (int i = 0; i < variables.Count; i++)
			{
				GradientBrushEntity scheme = SelectedLinearScheme.RoundGet(i);
				RoundSetVariableLinear(variables[i], scheme);
			}
		}
	}

	protected virtual void RoundSetVariableLinear(VariableInfoBase<TId> variable, GradientBrushEntity entity)
	{
		variable.BrushTypes = BrushTypes.Liner;
		variable.LinearBrush.GradientStops.Clear();
		foreach (GradientStopEntity item in entity.GradientStops)
		{
			variable.LinearBrush.GradientStops.Add(item);
		}
		variable.UpdateBrush();
	}

	protected void RoundSetColor(VariableCollection<TVariable, TId> variables, bool force)
	{
		if (ColorSchemes == null || variables == null || SelectedColorScheme == null)
		{
			return;
		}
		for (int i = 0; i < variables.Count; i++)
		{
			ColorEntity color = SelectedColorScheme.RoundGet(i);
			ColorEntity current = variables[i].Color;
			if (force || current == null || current == color)
			{
				RoundSetVariableColor(variables[i], color);
			}
		}
	}

	protected virtual void RoundSetVariableColor(VariableInfoBase<TId> variable, Color color)
	{
		variable.Color = color;
		variable.BrushTypes = BrushTypes.Solid;
	}

	public virtual GradientBrushEntity RoundGetLinear(int index)
	{
		if (index < 0)
		{
			throw new RankException("引索不能小于0");
		}
		if (SelectedLinearScheme == null)
		{
			return null;
		}
		return SelectedLinearScheme.RoundGet(index);
	}

	public virtual ColorEntity RoundGetColor(int index)
	{
		if (index < 0)
		{
			throw new RankException("引索不能小于0");
		}
		if (SelectedColorScheme == null || SelectedColorScheme.Colors.Length == 0)
		{
			return null;
		}
		return SelectedColorScheme.Colors[index % SelectedColorScheme.Colors.Length];
	}

	public void FlushColorSchemeNotNotify()
	{
		if (SelectedColorSechemeIndex != -1)
		{
			selectedColorScheme = ColorSchemes[SelectedColorSechemeIndex];
		}
		if (SelectedLinearSchemeIndex != -1)
		{
			selectedLinearScheme = LinearSchemes[SelectedLinearSchemeIndex];
		}
	}

	public virtual string[] GetVariables()
	{
		return Variables.Select((TVariable v) => v.VariableName).ToArray();
	}

	public virtual void Subject()
	{
		if (colorSchemeMap != null)
		{
			foreach (ColorSchemeCollection value in colorSchemeMap.Values)
			{
				value.Subject();
			}
		}
		if (linearSchemeMap != null)
		{
			foreach (GradientStopSchemeCollection value2 in linearSchemeMap.Values)
			{
				value2.Subject();
			}
		}
		Variables.Subject();
		CurrentColorChanged += OnChartElementCurrentColorChanged;
		CurrentLinearChanged += OnChartElementCurrentLinearChanged;
	}

	protected void UpdateSchemes()
	{
		if (colorSchemeMap != null)
		{
			colorSchemeMap.TryGetValue(themeType, out var themes);
			ColorSchemes = themes;
		}
		if (linearSchemeMap != null)
		{
			linearSchemeMap.TryGetValue(ThemeType, out var themes2);
			LinearSchemes = themes2;
		}
		if (ThemeType == ThemeTypes.Light)
		{
			BackgroundColor = GetLightBackground();
			return;
		}
		if (ThemeType == ThemeTypes.Dark)
		{
			BackgroundColor = GetDarkBackground();
			return;
		}
		throw new NotSupportedException(themeType.ToString());
	}

	protected virtual ColorEntity GetLightBackground()
	{
		return LightBackground;
	}

	protected virtual ColorEntity GetDarkBackground()
	{
		return DarkBackground;
	}

	public virtual void Close()
	{
		if (colorSchemeMap != null)
		{
			foreach (ColorSchemeCollection value in colorSchemeMap.Values)
			{
				value.Dispose();
			}
		}
		if (linearSchemeMap != null)
		{
			foreach (GradientStopSchemeCollection value2 in linearSchemeMap.Values)
			{
				value2.Dispose();
			}
		}
		Variables.Dispose();
		CurrentColorChanged -= OnChartElementCurrentColorChanged;
		CurrentLinearChanged -= OnChartElementCurrentLinearChanged;
	}

	protected virtual void OnChartElementCurrentLinearChanged(ChartElement<TVariable, TId> obj)
	{
		if (obj.Variables != null)
		{
			RoundSetLinear(obj.variables);
		}
	}

	public uint? GetRountDigit(string variableName)
	{
		return Variables.FirstOrDefault((TVariable v) => v.VariableName == variableName)?.ValueDigit;
	}

	public virtual VariableCollection<TVariable, TId> GetVariableCollection()
	{
		return Variables;
	}

	VariableCollection<TId> IVariableContainer<TId>.GetVariableCollection()
	{
		IEnumerable<VariableInfoBase<TId>> enumerable = GetVariableCollection().OfType<VariableInfoBase<TId>>();
		VariableCollection<TId> coll = new VariableCollection<TId>();
		foreach (VariableInfoBase<TId> item in enumerable)
		{
			coll.Add(item);
		}
		return coll;
	}
}
[Serializable]
public abstract class ChartElement<TId> : ChartElement<VariableInfoBase<TId>, TId>
{
}
