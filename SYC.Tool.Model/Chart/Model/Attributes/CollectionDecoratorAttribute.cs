using System;
using System.Collections;
using Newtonsoft.Json.Linq;

namespace Chart.Model.Attributes;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
public class CollectionDecoratorAttribute : ValueDecoratorAttribute
{
	public override void Decorate(IValueDecoratorContext context)
	{
		if (context.Token.NewValue is IEnumerable)
		{
			JArray arr = JArray.FromObject(context.Token.NewValue);
			context.Target[context.WriteName] = arr;
		}
		else
		{
			context.Target[context.WriteName] = null;
		}
		context.DoNotWrite = true;
	}
}
