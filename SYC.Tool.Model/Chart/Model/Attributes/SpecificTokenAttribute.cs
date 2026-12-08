using System;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = true, Inherited = false)]
public class SpecificTokenAttribute : Attribute
{
	public string Token { get; }

	public SpecificTokenAttribute(string token)
	{
		Token = token;
	}
}
