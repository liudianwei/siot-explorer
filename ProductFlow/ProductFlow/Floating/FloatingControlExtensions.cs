using System;
using System.Collections.Generic;
using System.Windows;

namespace ProductFlow.Floating;

public static class FloatingControlExtensions
{
	public static void Ready(this IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		control.Ready(control);
	}

	public static void Reset(this IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		control.Reset(control);
	}

	public static void Strip(this IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		control.Strip(control);
	}

	public static void Move(this IFloatingControl control, IFloatingMoveContext context)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		control.Move(context);
	}

	public static void MoveWithoutData(this IFloatingControl control)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		control.Move(new Dictionary<string, string>());
	}

	public static void Move(this IFloatingControl control, IReadOnlyDictionary<string, string> datas)
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		control.Move(new FloatingMoveContext
		{
			Datas = datas,
			FloatingControl = control
		});
	}

	public static StoryboardDirectionFloatingAdapter FloatingAdapterAsStoryboardAdapter(this IFloatingControl control)
	{
		return control.FloatingAdapterAs<StoryboardDirectionFloatingAdapter>();
	}

	public static T EnsureFloatingAdapterAs<T>(this IFloatingControl control) where T : IFloatingAdapter
	{
		T res = control.FloatingAdapterAs<T>();
		if (res.Equals(default(T)))
		{
			throw new InvalidCastException("无法将类型" + control.FloatingAdapter?.GetType().FullName + "转换为" + typeof(T).FullName);
		}
		return res;
	}

	public static T FloatingAdapterAs<T>(this IFloatingControl control) where T : IFloatingAdapter
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (control.FloatingAdapter is T)
		{
			return (T)control.FloatingAdapter;
		}
		return default;
	}

	public static T TargetAs<T>(this IFloatingControl control) where T : FrameworkElement
	{
		if (control == null)
		{
			throw new ArgumentNullException("control");
		}
		if (control.Target is T)
		{
			return (T)control.Target;
		}
		return null;
	}

	public static T RequiredTargetAs<T>(this IFloatingControl control) where T : FrameworkElement
	{
		T val = control.TargetAs<T>();
		if (val.Equals(null))
		{
			throw new InvalidCastException("无法将类型" + control.Target?.GetType().FullName + "转换为" + typeof(T).FullName);
		}
		return val;
	}

	public static ProductFlowView TargetAsProductFlowView(this IFloatingControl control)
	{
		return control.TargetAs<ProductFlowView>();
	}
}
