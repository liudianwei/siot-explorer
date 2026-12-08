using System;
using Chart.Model.Helpers;
using Chart.Model.Identity;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class ColorDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is ColorEntity)
		{
			string str = ColorHelper.ColorToString(((ColorEntity)context.Token.NewValue).MediaColor, ColorHelper.HtmlColorPattern);
			context.Target[context.WriteName] = str;
			context.DoNotWrite = true;
		}
	}
}
