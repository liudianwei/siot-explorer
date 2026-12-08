using System;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class UnitValueAttribute : ValueDecoratorAttribute
{
	public Type ChangeType { get; set; }

	public string Unit { get; set; }

	public override void Decorate(IValueDecoratorContext context)
	{
		object value = Convert.ChangeType(context.Token.NewValue, ChangeType);
		context.Target.Add(context.WriteName, value?.ToString() + Unit);
		context.DoNotWrite = true;
	}
}
