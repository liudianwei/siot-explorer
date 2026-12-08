using System;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public abstract class DecorateAttribute : Attribute
{
	public abstract void Decorate(ref IChangedToken token);

	protected void ClearToken(ref ChangedToken token)
	{
		token = default;
	}
}
