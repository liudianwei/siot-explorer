using System;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class TitlePositionDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		context.Target[context.WriteName] = context.Token.NewValue.ToString().ToLower();
		context.DoNotWrite = true;
	}
}
