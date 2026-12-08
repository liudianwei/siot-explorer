using System.Collections.Generic;
using System.Linq;

namespace ProtocalManagement;

public class ProtocalAddressConfigContext
{
	public List<UIElementFilter> Filters { get; } = new List<UIElementFilter>();

	public void UpdateFilter(string key, string value, bool addIfNotexist = false)
	{
		if (addIfNotexist)
		{
			if (!Filters.Any((UIElementFilter e) => e.Key == key))
			{
				Filters.Add(new UIElementFilter
				{
					Key = key,
					Value = value
				});
			}
			return;
		}
		UIElementFilter[] array = Filters.ToArray();
		foreach (UIElementFilter item in array)
		{
			if (item.Key == key)
			{
				int index = Filters.IndexOf(item);
				Filters.RemoveRange(index, Filters.Count - index);
				break;
			}
		}
		Filters.Add(new UIElementFilter
		{
			Key = key,
			Value = value
		});
	}
}
