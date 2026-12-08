using System;
using Chart.Model.Attributes;

namespace Chart.Model.Identity;

[Serializable]
public class DesignElement : NotifyableObject, IIdentityElement, IPositionable
{
	private string elementName;

	private string elementId;

	private double left;

	private double top;

	private double width;

	private double height;

	[NotMonitor]
	[UnitValue(ChangeType = typeof(double), Unit = "px")]
	public double Height
	{
		get
		{
			return height;
		}
		set
		{
			RaisePropertyChanged(ref height, value, "Height");
		}
	}

	[NotMonitor]
	[UnitValue(ChangeType = typeof(double), Unit = "px")]
	public double Width
	{
		get
		{
			return width;
		}
		set
		{
			RaisePropertyChanged(ref width, value, "Width");
		}
	}

	[NotMonitor]
	public double Top
	{
		get
		{
			return top;
		}
		set
		{
			RaisePropertyChanged(ref top, value, "Top");
		}
	}

	[NotMonitor]
	public double Left
	{
		get
		{
			return left;
		}
		set
		{
			RaisePropertyChanged(ref left, value, "Left");
		}
	}

	[NotMonitor]
	public virtual string ElementId
	{
		get
		{
			return elementId;
		}
		set
		{
			RaisePropertyChanged(ref elementId, value, "ElementId");
		}
	}

	[NotMonitor]
	public virtual string ElementName
	{
		get
		{
			return elementName;
		}
		set
		{
			RaisePropertyChanged(ref elementName, value, "ElementName");
		}
	}

	public DesignElement()
	{
		ElementId = Guid.NewGuid().ToString();
	}
}
