using System;
using Chart.Model.Identity.Filter;

namespace SCMSExplorer.Development.Windows;

public class ControlData : IEquatable<ControlData>
{
	public bool IsSpecial { get; }

	public string Name { get; }

	public ControlTypes Type { get; }

	public ControlData(string name, ControlTypes type, bool isSpecial = false)
	{
		Name = name;
		Type = type;
		IsSpecial = isSpecial;
	}

	public override int GetHashCode()
	{
		return Name?.GetHashCode() ?? (-1);
	}

	public override bool Equals(object obj)
	{
		return Equals(obj as ControlData);
	}

	public bool Equals(ControlData other)
	{
		if (other == null)
		{
			return false;
		}
		return other.Name == Name;
	}
}
