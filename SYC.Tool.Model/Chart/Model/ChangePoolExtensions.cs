using System;
using System.Collections.Generic;
using System.Linq;
using Chart.Model.Attributes;
using Chart.Model.Datas;
using Newtonsoft.Json.Linq;

namespace Chart.Model;

public static class ChangePoolExtensions
{
	public static void BatchPutChangeds(this IControlableChangePool pool, IEnumerable<IChangedToken> tokens, bool raiseChangeOnLast)
	{
		if (pool == null)
		{
			throw new ArgumentNullException("pool");
		}
		if (tokens == null)
		{
			throw new ArgumentNullException("tokens");
		}
		if (!tokens.Any())
		{
			throw new ArgumentException("参数tokens没有任何元素");
		}
		int count = tokens.Count();
		pool.Unsubscribe();
		if (raiseChangeOnLast)
		{
			pool.PutChanged(tokens.Take(count - 1));
		}
		else
		{
			pool.PutChanged(tokens);
		}
		pool.Subscribe();
		if (raiseChangeOnLast)
		{
			pool.PutChanged(tokens.Skip(count - 1));
		}
	}

	public static JObject ChangesAsJObject(this IChangePool pool, IDataView datas, AsObjectSetting settings = null)
	{
		JObject jobj = new JObject();
		while (pool.PopAndWriteInJObject(jobj, datas, settings))
		{
		}
		return jobj;
	}

	public static bool WriteChangeInJObject(IChangedToken tk, JObject jobj, IDataView datas, AsObjectSetting settings = null)
	{
		if (jobj == null)
		{
			throw new ArgumentNullException("jobj");
		}
		settings = settings ?? AsObjectSetting.Default;
		if (tk != null && !tk.IsEmpty)
		{
			JObject jtk = jobj;
			string[] tkPath = (settings.IgnoreRedirect ? tk.SourcePath : tk.Path);
			tkPath = tkPath.Where((string t) => t != null).ToArray();
			for (int i = 0; i < tkPath.Length - 1; i++)
			{
				if (jtk == null)
				{
					break;
				}
				string path = tkPath[i];
				JToken nowTk = jtk[tkPath[i]];
				if (nowTk == null || !(nowTk is JObject))
				{
					nowTk = (jtk[path] = new JObject());
					jtk = (JObject)nowTk;
				}
				else
				{
					jtk = (JObject)nowTk;
				}
			}
			object value = tk.NewValue;
			bool ignore = false;
			string writeName = tkPath.LastOrDefault() ?? string.Empty;
			if (tk.Context.SourceMonitor.PropertyItem != null)
			{
				IEnumerable<ValueDecoratorAttribute> converters = Enumerable.Empty<ValueDecoratorAttribute>();
				if (!settings.IgnoreDecorator || settings.IncludeConveters != null)
				{
					try
					{
						converters = from v in tk.Context.SourceMonitor.PropertyItem.GetCustomAttributes<ValueDecoratorAttribute>()
							orderby v.Order
							select v;
						if (settings.IncludeConveters != null)
						{
							converters = converters.Where((ValueDecoratorAttribute x) => settings.IncludeConveters.Any((Type c) => x.GetType().IsEquivalentTo(c)));
						}
					}
					catch
					{
					}
				}
				ValueDecoratorContext ctx = new ValueDecoratorContext
				{
					Source = jobj,
					Target = jtk,
					Token = tk,
					WriteName = writeName,
					DataView = datas
				};
				foreach (ValueDecoratorAttribute item in converters)
				{
					item.Decorate(ctx);
				}
				ignore = ctx.DoNotWrite;
			}
			if (!ignore)
			{
				if (value == null)
				{
					jtk[writeName] = null;
				}
				else if (value.GetType().IsEnum && settings.EnumToString)
				{
					jtk[writeName] = JToken.FromObject(value.ToString());
				}
				else if (!settings.IgnoreObject || !value.GetType().IsClass)
				{
					jtk[writeName] = JToken.FromObject(value);
				}
			}
			return true;
		}
		return false;
	}

	public static bool PopAndWriteInJObject(this IChangePool pool, JObject jobj, IDataView datas, AsObjectSetting settings = null)
	{
		if (pool == null)
		{
			throw new ArgumentNullException("pool");
		}
		return WriteChangeInJObject(pool.GetOne(), jobj, datas, settings);
	}
}
