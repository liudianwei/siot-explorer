using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace SYC.Common;

public static class ExpressionHelper
{
	public static string GetPropertyName<TA, TB>(Expression<Func<TA, TB>> expr)
	{
		string rtn = string.Empty;
		if (expr.Body is UnaryExpression ue)
		{
			rtn = ((MemberExpression)ue.Operand).Member.Name;
		}
		else if (expr.Body is MemberExpression me)
		{
			rtn = me.Member.Name;
		}
		else if (expr.Body is ParameterExpression pe)
		{
			rtn = pe.Type.Name;
		}
		return rtn;
	}

	public static Expression<Func<T, bool>> Contains<T, TC>(IEnumerable<TC> ids, string filterField)
	{
		List<TC> list = ids.ToList();
		ParameterExpression eParam = Expression.Parameter(typeof(T), "e");
		return Expression.Lambda<Func<T, bool>>(Expression.Call(method: list.GetType().GetMethod("Contains"), instance: Expression.Constant(list), arguments: new Expression[1] { Expression.Property(eParam, filterField) }), new ParameterExpression[1] { eParam });
	}

	public static Expression Not(Expression expression)
	{
		return Expression.Not(expression);
	}

	public static Expression And(Expression left, Expression right)
	{
		return Expression.And(left, right);
	}

	public static Expression<Func<T, bool>> Func<T>(ParameterExpression param, Expression expression)
	{
		return Expression.Lambda<Func<T, bool>>(expression, new ParameterExpression[1] { param });
	}

	public static ParameterExpression GetParameter<T>()
	{
		return Expression.Parameter(typeof(T), "e");
	}

	public static Expression IsNotNullOrWhiteSpace<T>(ParameterExpression param, string fieldName)
	{
		return Not(IsNullOrWhiteSpace<T>(param, fieldName));
	}

	public static Expression IsNullOrWhiteSpace<T>(ParameterExpression param, string fieldName)
	{
		MemberExpression instance = Expression.Property(param, fieldName);
		MethodInfo trimMethod = typeof(string).GetMethod("Trim", Type.EmptyTypes);
		Expression call = Expression.Call(instance, trimMethod);
		return Expression.Call(typeof(string).GetMethod("IsNullOrEmpty"), call);
	}

	public static Expression Equal<T>(ParameterExpression param, string fieldName, object value, ExpressionType expressionType = ExpressionType.Equal)
	{
		MemberExpression property = Expression.Property(param, fieldName);
		return Expression.MakeBinary(expressionType, property, Expression.Constant(value));
	}

	public static Expression<Func<T, TS>> Selector<T, TS>(string fieldName)
	{
		ParameterExpression param = Expression.Parameter(typeof(T), "e");
		return Expression.Lambda<Func<T, TS>>(Expression.Property(param, fieldName), new ParameterExpression[1] { param });
	}
}
