using System;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public abstract class ValueDecoratorAttribute : Attribute
{
	public int Order { get; set; }

	public abstract void Decorate(IValueDecoratorContext context);
}
