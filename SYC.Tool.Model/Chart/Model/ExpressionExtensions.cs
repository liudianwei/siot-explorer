using System;
using System.Linq.Expressions;

namespace Chart.Model;

public static class ExpressionExtensions
{
	public static string ToPropetyPath(this Expression exp, bool ignoreThrow)
	{
		if (exp is MemberExpression)
		{
			return exp.ToString();
		}
		if (exp is UnaryExpression)
		{
			return (exp as UnaryExpression).Operand.ToString();
		}
		if (exp is ParameterExpression)
		{
			return exp.ToString();
		}
		if (!ignoreThrow)
		{
			throw new InvalidOperationException();
		}
		return null;
	}
}
