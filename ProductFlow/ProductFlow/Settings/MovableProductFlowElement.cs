using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ProductFlow.Settings;

[Serializable]
public class MovableProductFlowElement : ProductFlowElement
{
	private string speedVariable;

	private string entryVariable;

	private ProductFlowDirections direction;

	private int productCount;

	[JsonIgnore]
	public int ProductCount
	{
		get
		{
			return productCount;
		}
		set
		{
			RaisePropertyChanged(ref productCount, value, "ProductCount");
			UpdateLayout();
		}
	}

	[JsonConverter(typeof(StringEnumConverter))]
	public ProductFlowDirections Direction
	{
		get
		{
			return direction;
		}
		set
		{
			RaisePropertyChanged(ref direction, value, "Direction");
			UpdateLayout();
		}
	}

	public string EntryVariable
	{
		get
		{
			return entryVariable;
		}
		set
		{
			RaisePropertyChanged(ref entryVariable, value, "EntryVariable");
		}
	}

	public string SpeedVariable
	{
		get
		{
			return speedVariable;
		}
		set
		{
			RaisePropertyChanged(ref speedVariable, value, "SpeedVariable");
		}
	}

	public MovableProductFlowElement()
	{
		IsDynamic = true;
	}

	protected virtual void UpdateLayout()
	{
		switch (Direction)
		{
		case ProductFlowDirections.Left:
		case ProductFlowDirections.Right:
			Layout.Row.Value = ProductCount;
			Layout.Column.Value = 1;
			break;
		case ProductFlowDirections.Top:
		case ProductFlowDirections.Bottom:
			Layout.Row.Value = 1;
			Layout.Column.Value = ProductCount;
			break;
		}
	}

	public static MovableProductFlowElement FromDefault()
	{
		return new MovableProductFlowElement();
	}
}
