using System;

namespace ProductFlow.Floating;

public static class FloatingMoveContextExtensions
{
	public static string GetValue(this IFloatingMoveContext context, string key)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("message", "key");
		}
		if (!string.IsNullOrWhiteSpace(key) && context.Datas.ContainsKey(key))
		{
			return context.Datas[key];
		}
		return null;
	}

	public static T GetValueAs<T>(this IFloatingMoveContext context, string key)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (string.IsNullOrEmpty(key))
		{
			throw new ArgumentException("message", "key");
		}
		string value = context.GetValue(key);
		if (string.IsNullOrEmpty(value))
		{
			return default;
		}
		try
		{
			return (T)Convert.ChangeType(value, typeof(T));
		}
		catch (Exception)
		{
			return default;
		}
	}

	public static bool IsOutOfContainer(this IFloatingMoveContext context, double targetSideValue, bool fullOut)
	{
		return context.GetOutSize(targetSideValue, fullOut).HasValue;
	}

	public static double? GetOutSize(this IFloatingMoveContext context, double targetSideValue, bool fullOut)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		return context.GetOutSize(context.FloatingControl.Element.Direction, targetSideValue, fullOut);
	}

	public static double? GetOutSize(this IFloatingMoveContext context, ProductFlowDirections direction, double targetSideValue, bool fullOut)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		double val = 0.0;
		switch (direction)
		{
		case ProductFlowDirections.Left:
		case ProductFlowDirections.Right:
			val = context.FloatingControl.Container.ActualWidth - targetSideValue;
			if (!fullOut)
			{
				val -= context.FloatingControl.Target.ActualWidth;
			}
			break;
		case ProductFlowDirections.Top:
		case ProductFlowDirections.Bottom:
			val = context.FloatingControl.Container.ActualHeight - targetSideValue;
			if (!fullOut)
			{
				val -= context.FloatingControl.Target.ActualHeight;
			}
			break;
		default:
			throw new NotSupportedException(direction.ToString());
		}
		if (!double.IsNaN(val) && Math.Sign(val) != -1)
		{
			return null;
		}
		return Math.Abs(val);
	}
}
