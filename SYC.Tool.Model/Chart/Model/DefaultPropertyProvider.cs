using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Ao;

namespace Chart.Model;

public class DefaultPropertyProvider : IReadOnlyDictionary<string, StringValue>, IReadOnlyCollection<KeyValuePair<string, StringValue>>, IEnumerable<KeyValuePair<string, StringValue>>, IEnumerable, IPropertyProvider
{
	private class Enumerater : IEnumerator<KeyValuePair<string, StringValue>>, IDisposable, IEnumerator
	{
		private readonly DefaultPropertyProvider provider;

		private readonly string[] keys;

		private int index = -1;

		public KeyValuePair<string, StringValue> Current => new KeyValuePair<string, StringValue>(keys[index], provider[keys[index]]);

		object IEnumerator.Current => Current;

		public Enumerater(DefaultPropertyProvider provider)
		{
			this.provider = provider;
			keys = provider.properties.Keys.ToArray();
		}

		public void Dispose()
		{
		}

		public bool MoveNext()
		{
			if (keys.Length != provider.Count)
			{
				throw new InvalidOperationException("在枚举状态时，集合不能被更改");
			}
			if (index < keys.Length - 1)
			{
				index++;
				return true;
			}
			return false;
		}

		public void Reset()
		{
			index = -1;
		}
	}

	private readonly IDictionary<string, AoAnalizedPropertyItemBase> properties;

	public object Source { get; }

	public StringValue this[string key]
	{
		get
		{
			TryGetValue(key, out var res);
			return res;
		}
	}

	public int Count => properties.Count;

	public IEnumerable<string> Keys => properties.Keys;

	IEnumerable<StringValue> IReadOnlyDictionary<string, StringValue>.Values
	{
		get
		{
			throw new NotImplementedException();
		}
	}

	public DefaultPropertyProvider(object source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		Source = source;
		AoAnalizedResual res = AoAnalizer.Default.Analize(source, deep: false);
		properties = res.MemberItems.ToDictionary((AoAnalizedPropertyItemBase x) => x.ValueName, (AoAnalizedPropertyItemBase x) => x);
	}

	public bool ContainsKey(string key)
	{
		return properties.ContainsKey(key);
	}

	public IEnumerator<KeyValuePair<string, StringValue>> GetEnumerator()
	{
		return new Enumerater(this);
	}

	public StringValue GetValue(string propertyName)
	{
		if (!properties.ContainsKey(propertyName))
		{
			throw new KeyNotFoundException(propertyName);
		}
		AoAnalizedPropertyItemBase prop = properties[propertyName];
		if (!prop.CanGet)
		{
			throw new InvalidOperationException("属性" + prop.ValueName + "不可读");
		}
		object value = prop.Getter();
		if (value == null)
		{
			return StringValue.Empty;
		}
		if (value is StringValue)
		{
			return (StringValue)value;
		}
		return new StringValue(value?.ToString());
	}

	public bool TryGetValue(string key, out StringValue value)
	{
		if (properties.ContainsKey(key))
		{
			value = GetValue(key);
			return true;
		}
		value = StringValue.Empty;
		return false;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
