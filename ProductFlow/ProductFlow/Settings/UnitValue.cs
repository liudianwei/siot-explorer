using System;
using Chart.Model;

namespace ProductFlow.Settings;

[Serializable]
public class UnitValue<TValue, TUnit> : NotifyableObject
{
	protected TValue value;

	protected TUnit unit;

	public virtual TUnit Unit
	{
		get
		{
			return unit;
		}
		set
		{
			RaisePropertyChanged(ref unit, value, "Unit");
		}
	}

	public virtual TValue Value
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
}
