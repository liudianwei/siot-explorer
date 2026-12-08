using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Chart.Model.Attributes;
using Newtonsoft.Json;

namespace Chart.Model;

public static class ChangeMonitorExtensions
{
	public static List<string[]> GetAllMonitorRoute(this IChangeMonitor monitor)
	{
		List<string[]> res = new List<string[]>();
		IChangeMonitor[] props = monitor.Properties.Values.ToArray();
		while (props.Length != 0)
		{
			IChangeMonitor[] array = props;
			foreach (IChangeMonitor item in array)
			{
				res.Add(item.Path);
			}
			props = props.SelectMany((IChangeMonitor p) => p.Properties.Values).ToArray();
		}
		return res;
	}

	public static MonitoryFinder<TValue> BeginFind<TValue>(this IChangeMonitor monitor)
	{
		return new MonitoryFinder<TValue>(monitor);
	}

	public static MonitoryFinder<TNext> Find<TValue, TNext>(this IChangeMonitor monitor, Expression<Func<TValue, TNext>> propertyMap)
	{
		return new MonitoryFinder<TValue>(monitor).Find(propertyMap);
	}

	public static CollectionFinder<TNext> FindCollection<TValue, TNext>(this IChangeMonitor monitor, Expression<Func<TValue, TNext>> propertyMap)
	{
		return new MonitoryFinder<TValue>(monitor).Find(propertyMap).AsCollectionFinder();
	}

	public static IChangeMonitor Find(this IChangeMonitor monitor, params string[] blocks)
	{
		IChangeMonitor m = monitor;
		for (int i = 0; i < blocks.Length; i++)
		{
			if (m == null)
			{
				break;
			}
			string block = blocks[i];
			m = m.Properties.Values.FirstOrDefault((IChangeMonitor x) => x.PropertyItem.ValueName == block);
		}
		return null;
	}

	public static IChangeMonitor Find<T>(this IChangeMonitor monitor, Expression<Func<T, dynamic>> propertyFinder)
	{
		if (monitor == null)
		{
			throw new ArgumentNullException("monitor");
		}
		string path = propertyFinder.Body.ToPropetyPath(ignoreThrow: false);
		if (string.IsNullOrWhiteSpace(path))
		{
			return null;
		}
		string[] parts = path.Split('.');
		IChangeMonitor current = monitor;
		for (int i = 1; i < parts.Length; i++)
		{
			string block = parts[i];
			if (!current.Properties.ContainsKey(block))
			{
				return null;
			}
			current = current.Properties[block];
		}
		return current;
	}

	public static IChangeMonitor Find(this IChangeMonitor monitor, string path)
	{
		string[] sps = path.Split('.');
		return monitor.Find(sps);
	}

	public static IChangeMonitor GetRoot(this IChangeMonitor monitor)
	{
		return monitor.GetWhen((IChangeMonitor m) => m.ParentMonitor == null);
	}

	public static IChangeMonitor GetWhenType(this IChangeMonitor monitor, Type t)
	{
		return monitor.GetWhen((IChangeMonitor x) => x.CurrentValue?.GetType().IsEquivalentTo(t) ?? false);
	}

	public static IChangeMonitor GetWhen(this IChangeMonitor monitor, Func<IChangeMonitor, bool> condition)
	{
		IChangeMonitor r = monitor;
		while (r != null && !condition(r))
		{
			r = r.ParentMonitor;
		}
		return r;
	}

	public static IChangedToken MakeChangedToken(this IChangeMonitor monitor)
	{
		if (monitor?.ParentMonitor == null)
		{
			return null;
		}
		return new ChangedToken(monitor.Path, monitor.SoucePath, monitor.CurrentValue, new PropertyChangedContext
		{
			ChangeMonitor = monitor,
			PropertyName = monitor.PropertyItem.ValueName,
			SourceMonitor = monitor
		});
	}

	public static IChangedToken[] MakeChangeAllTokens(this IChangeMonitor monitor, bool ignoreThrowupInnerChangedAttribute = false)
	{
		List<IChangedToken> res = new List<IChangedToken>();
		IChangeMonitor[] props = monitor.Properties.Values.ToArray();
		while (props.Length != 0)
		{
			List<IChangeMonitor> deeps = new List<IChangeMonitor>();
			IChangeMonitor[] array = props;
			foreach (IChangeMonitor item in array)
			{
				try
				{
					if (item.PropertyItem.GetCustomAttribute<NotMonitorAttribute>() != null || item.PropertyItem.GetCustomAttribute<JsonIgnoreAttribute>() != null)
					{
						continue;
					}
					if (item.PropertyItem.GetCustomAttribute<NotDeepAttribute>() == null && (ignoreThrowupInnerChangedAttribute || item.PropertyItem.GetCustomAttribute<ThrowupInnerChangedAttribute>() == null))
					{
						deeps.Add(item);
					}
					goto IL_0084;
				}
				catch
				{
					deeps.Add(item);
					goto IL_0084;
				}
				IL_0084:
				if (item.Properties.Count == 0 || ignoreThrowupInnerChangedAttribute || item.PropertyItem.GetCustomAttribute<ThrowupInnerChangedAttribute>() != null || item.PropertyItem.GetCustomAttribute<IncludeButNotDeepAttribute>() != null)
				{
					res.Add(item.MakeChangedToken());
				}
			}
			props = deeps.SelectMany((IChangeMonitor p) => p.Properties.Values).ToArray();
		}
		return res.ToArray();
	}
}
