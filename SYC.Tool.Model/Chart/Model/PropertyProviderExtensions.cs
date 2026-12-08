using System;
using System.Linq.Expressions;

namespace Chart.Model;

public static class PropertyProviderExtensions
{
	public static StringValue GetValue<TObject, TValue>(this IPropertyProvider provider, Expression<Func<TObject, TValue>> memberGetter)
	{
		if (memberGetter?.Body is MemberExpression mem)
		{
			string name = mem.Member.Name;
			return provider[name];
		}
		return StringValue.Empty;
	}
}
