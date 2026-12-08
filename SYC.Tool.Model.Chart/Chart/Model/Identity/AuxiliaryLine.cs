using System;
using System.Windows.Media;
using Chart.Model.Attributes;
using Chart.Model.Identity.Filter;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Chart.Model.Identity;

[Serializable]
public class AuxiliaryLine : NotifyableObject, ICountable<int>, IColorable
{
	private int no;

	private ColorEntity color;

	private ContrastAxis targetAxis;

	[NonSerialized]
	private VariableInfoBase targetVariable;

	private string targetVariableName;

	private AuxiliaryLineTypes type;

	private ValueMethods valueMethod;

	private ContrastAxis axis;

	private float value;

	public float Value
	{
		get
		{
			return value;
		}
		set
		{
			RaisePropertyChanged(ref this.value, value, "Value");
		}
	}

	public ContrastAxis Axis
	{
		get
		{
			return axis;
		}
		set
		{
			RaisePropertyChanged(ref axis, value, "Axis");
		}
	}

	[JsonConverter(typeof(StringEnumConverter))]
	public ValueMethods ValueMethod
	{
		get
		{
			return valueMethod;
		}
		set
		{
			RaisePropertyChanged(ref valueMethod, value, "ValueMethod");
		}
	}

	[JsonConverter(typeof(StringEnumConverter))]
	public AuxiliaryLineTypes Type
	{
		get
		{
			return type;
		}
		set
		{
			RaisePropertyChanged(ref type, value, "Type");
		}
	}

	[NotMonitor]
	public string TargetVariableName
	{
		get
		{
			return targetVariableName;
		}
		private set
		{
			RaisePropertyChanged(ref targetVariableName, value, "TargetVariableName");
		}
	}

	[NotDeep]
	[NotMonitor]
	[JsonIgnore]
	public VariableInfoBase TargetVariable
	{
		get
		{
			return targetVariable;
		}
		set
		{
			RaisePropertyChanged(ref targetVariable, value, "TargetVariable");
			TargetVariableName = value?.VariableName;
		}
	}

	[JsonIgnore]
	public ContrastAxis TargetAxis
	{
		get
		{
			return targetAxis;
		}
		set
		{
			RaisePropertyChanged(ref targetAxis, value, "TargetAxis");
		}
	}

	public virtual ColorEntity Color
	{
		get
		{
			return color;
		}
		set
		{
			RaisePropertyChanged(ref color, value, "Color");
		}
	}

	[JsonIgnore]
	public int No
	{
		get
		{
			return no;
		}
		set
		{
			RaisePropertyChanged(ref no, value, "No");
		}
	}

	public AuxiliaryLine()
	{
		ValueMethod = ValueMethods.Max;
		Value = 50f;
		Color = Colors.Black;
	}
}
