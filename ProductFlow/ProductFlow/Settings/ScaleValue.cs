using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ProductFlow.Settings;

[Serializable]
public class ScaleValue : UnitValue<RangeValue<int>, ScaleUnits>
{
	[JsonConverter(typeof(StringEnumConverter))]
	public override ScaleUnits Unit
	{
		get
		{
			return base.Unit;
		}
		set
		{
			base.Unit = value;
		}
	}

	public new RangeValue<int> Value
	{
		get
		{
			return base.Value;
		}
		private set
		{
			base.Value = value;
		}
	}

	public ScaleValue()
	{
		Value = new RangeValue<int>();
	}
}
