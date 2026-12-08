using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ProtocalManagement;

public class ProtocalAddressConfig
{
	private ProtocalAddressConfigContext _protocalAddressConfigContext = new ProtocalAddressConfigContext();

	public List<Element> elements { get; set; }

	public List<BatchAddConfig> batchAddConfigs { get; set; }

	public List<JObject> designer { get; set; }

	public IEnumerable<string> GenerateAddresses(string model, string dataType, string address, string strLength, int count)
	{
		List<BatchAddConfig> configs = new List<BatchAddConfig>();
		DesignerUIElements elements = Generate(model, dataType, address, null, out var matchItem, out var filters);
		if (matchItem != null && matchItem.TryGetValue("BatchAddConfig", out JToken value))
		{
			do
			{
				JProperty exist = value.Children().OfType<JProperty>().FirstOrDefault((JProperty e) => filters.Any((UIElementFilter f) => f.Key == e.Name));
				if (exist == null)
				{
					break;
				}
				BatchAddConfig config = JsonConvert.DeserializeObject<BatchAddConfig>(exist.Value.ToString());
				config.Key = exist.Name;
				config.step = config.step ?? "1";
				config.format = config.format ?? "10";
				configs.Add(config);
				value = value[config.Key];
			}
			while (value != null);
		}
		configs.Reverse();
		for (int c = 0; c < count; c++)
		{
			if (configs.Any())
			{
				bool increaseNext = false;
				for (int i = 0; i < configs.Count; i++)
				{
					BatchAddConfig config2 = configs[i];
					DesignerUIElement element = elements.FirstOrDefault((DesignerUIElement e) => e.key == config2.Key);
					if (element == null)
					{
						break;
					}
					if (element.IsSelect)
					{
						List<Element_SelectValue> selectValues = element.selectValues;
						if (matchItem.TryGetValue(element.key, out JToken value2) && value2.Type == JTokenType.Array && value2.Any())
						{
							selectValues = selectValues.Where((Element_SelectValue e) => value2.Children().Contains(e.Key)).ToList();
						}
						int nextIndex = selectValues.IndexOf(element.selectValue) + 1;
						if (nextIndex > selectValues.Count - 1)
						{
							nextIndex = 0;
							increaseNext = true;
						}
						element.selectValue = selectValues[nextIndex];
					}
					else if (element.IsValue && (increaseNext || i == 0))
					{
						increaseNext = config2.Increase(strLength, config2, element);
					}
				}
				yield return elements.GetDisplayAddress(dataType);
			}
			else
			{
				yield return address;
			}
		}
	}

	public DesignerUIElements Generate(string model, string dataType, string address, string strLength, out JObject matchItem, out List<UIElementFilter> filters)
	{
		UpdateFixedFilter(model, dataType);
		DesignerUIElements old = Refresh();
		UpdateFixedFilter(model, dataType);
		filters = new List<UIElementFilter>();
		matchItem = null;
		if (!string.IsNullOrWhiteSpace(address) && elements != null && designer != null)
		{
			foreach (JObject dynamicItem in GetFitItem(designer))
			{
				if (!dynamicItem.TryGetValue("displayAddress", out JToken value))
				{
					continue;
				}
				filters.Clear();
				string displayAddress = value.ToString();
				displayAddress = displayAddress.Replace(".", "\\u002E");
				List<string> keywords = (from Match p in Regex.Matches(displayAddress, "{[^{}]*}")
					select p.Value).ToList();
				foreach (KeyValuePair<string, JToken> item in dynamicItem)
				{
					Element element = elements.FirstOrDefault((Element e) => e.key == item.Key);
					if (element == null)
					{
						continue;
					}
					element = element.CopySth();
					element.Overwrite(dynamicItem);
					string replace = null;
					if (element.IsSelect)
					{
						string[] array = (from e in item.Value.Children()
							select e?.ToString()).ToArray();
						if (!array.Any())
						{
							array = element?.SelectValues_Real?.Select((Element_SelectValue e) => e.Key).ToArray();
						}
						if (array != null)
						{
							replace = string.Join("|", array);
						}
					}
					else if (element.IsValue)
					{
						replace = element.valueRule?.rule ?? string.Empty;
						replace = replace.Replace("^", "");
						replace = replace.Replace("$", "");
					}
					if (!string.IsNullOrEmpty(replace))
					{
						replace = "(" + replace + ")";
						displayAddress = displayAddress.Replace("{" + item.Key + "}", replace ?? "");
						if (!element.IsVirtual)
						{
							filters.Add(new UIElementFilter
							{
								Key = item.Key
							});
						}
					}
				}
				displayAddress = "^" + displayAddress + "$";
				Match mc = Regex.Match(address, displayAddress);
				if (!mc.Success)
				{
					continue;
				}
				for (int i = 0; i < filters.Count; i++)
				{
					int groupIndex = keywords.IndexOf("{" + filters[i].Key + "}");
					if (groupIndex != -1)
					{
						filters[i].Value = mc.Groups[groupIndex + 1].Value;
					}
				}
				foreach (UIElementFilter filter in filters)
				{
					UpdateFilter(filter.Key, filter.Value);
				}
				matchItem = dynamicItem;
				break;
			}
		}
		DesignerUIElements result = Refresh();
		DesignerUIElement selectItem = result.FirstOrDefault((DesignerUIElement e) => e.IsSelect);
		if (selectItem != null)
		{
			selectItem.selectValues = old.First((DesignerUIElement e) => e.key == selectItem.key).selectValues;
		}
		if (!string.IsNullOrWhiteSpace(strLength))
		{
			ValueRule exist = result.FirstOrDefault((DesignerUIElement e) => e.IsStrLength)?.valueRule;
			if (exist != null)
			{
				exist.defaultValue = strLength;
			}
		}
		return result;
	}

	private IEnumerable<JObject> GetFitItem(IEnumerable<JObject> designer)
	{
		List<JObject> result = new List<JObject>();
		foreach (JObject dynamicItem in designer)
		{
			bool isBreak = false;
			foreach (UIElementFilter filter in _protocalAddressConfigContext.Filters)
			{
				if (dynamicItem.TryGetValue(filter.Key, out JToken token))
				{
					List<string> array = token.ToObject<List<string>>();
					if (token.Type == JTokenType.Array && token.Any() && !array.Contains(filter.Value))
					{
						isBreak = true;
						break;
					}
				}
			}
			if (!isBreak)
			{
				result.Add(dynamicItem);
			}
		}
		foreach (UIElementFilter item in _protocalAddressConfigContext.Filters)
		{
			if (result.Any((JObject e) => e.TryGetValue(item.Key, out JToken value) && value.Any()))
			{
				result = result.Where((JObject e) => e.TryGetValue(item.Key, out JToken value) && value.Any()).ToList();
			}
		}
		return result;
	}

	private DesignerUIElements Convert(UIElementFilter foreFilter)
	{
		DesignerUIElements result = new DesignerUIElements();
		if (elements != null && designer != null)
		{
			foreach (JObject dynamicItem in GetFitItem(designer))
			{
				foreach (KeyValuePair<string, JToken> item in dynamicItem)
				{
					Element element = elements.FirstOrDefault((Element e) => e.key == item.Key && !e.IsVirtual);
					if (element == null)
					{
						continue;
					}
					DesignerUIElement uiElement = result.FirstOrDefault((DesignerUIElement e) => e.key == element.key) ?? new DesignerUIElement(element, dynamicItem);
					foreFilter = _protocalAddressConfigContext.Filters.FirstOrDefault((UIElementFilter e) => e.Key == element.key);
					if (element.IsSelect)
					{
						uiElement.selectValues = uiElement.selectValues ?? new List<Element_SelectValue>();
						foreach (Element_SelectValue selectedValue in element.SelectValues_Real.Where((Element_SelectValue e) => !item.Value.Any() || item.Value.Any((JToken f) => f.ToString() == e.Key)))
						{
							if (!uiElement.selectValues.Any((Element_SelectValue e) => e.Key == selectedValue.Key))
							{
								uiElement.selectValues.Add(selectedValue);
							}
						}
						string selectValue = foreFilter?.Value ?? element.selectValue;
						uiElement.selectValue = uiElement.selectValues.FirstOrDefault((Element_SelectValue e) => e.Key == selectValue) ?? uiElement.selectValues.FirstOrDefault();
					}
					else if (element.IsValue && foreFilter != null && foreFilter.Value != null)
					{
						uiElement.valueRule.defaultValue = foreFilter.Value;
					}
					if (!result.Contains(uiElement))
					{
						result.Add(uiElement);
					}
				}
			}
		}
		result.ProcessAdvanced();
		return result;
	}

	public DesignerUIElements Refresh(DesignerUIElements oldElements = null)
	{
		DesignerUIElements result = new DesignerUIElements();
		DesignerUIElement added = null;
		UIElementFilter filter = _protocalAddressConfigContext.Filters.Last();
		do
		{
			if (added != null)
			{
				_protocalAddressConfigContext.UpdateFilter(added.key, added.selectValue?.Key, addIfNotexist: true);
			}
			DesignerUIElements items = Convert(filter);
			added = AddNextItem(items, result);
		}
		while (added != null);
		if (oldElements != null)
		{
			DesignerUIElements tmp = new DesignerUIElements();
			foreach (DesignerUIElement element in oldElements)
			{
				tmp.Add(element);
				if (element.key == filter.Key)
				{
					break;
				}
			}
			bool canAdd = false;
			foreach (DesignerUIElement element2 in result)
			{
				if (canAdd)
				{
					tmp.Add(element2);
				}
				if (element2.key == filter.Key)
				{
					canAdd = true;
				}
			}
			result = tmp;
		}
		foreach (DesignerUIElement item in result.Where((DesignerUIElement e) => e.IsValue))
		{
			DesignerUIElement exist = oldElements?.FirstOrDefault((DesignerUIElement e) => e.key == item.key);
			if (exist != null)
			{
				string backupValue = item.valueRule.defaultValue;
				item.valueRule.defaultValue = exist.valueRule.defaultValue;
				if (!result.Validate(out var _))
				{
					item.valueRule.defaultValue = backupValue;
				}
			}
		}
		return result;
	}

	private DesignerUIElement AddNextItem(DesignerUIElements designerUIElements, DesignerUIElements result)
	{
		foreach (DesignerUIElement item in designerUIElements)
		{
			if (!result.Any((DesignerUIElement e) => e.key == item.key))
			{
				result.Add(item);
				return item;
			}
		}
		return null;
	}

	public ProtocalAddressConfig UpdateFilter(string key, string value)
	{
		_protocalAddressConfigContext.UpdateFilter(key, value);
		return this;
	}

	public ProtocalAddressConfig UpdateFixedFilter(string model, string dataType)
	{
		UpdateFilter("model", model);
		UpdateFilter("dataType", dataType);
		return this;
	}

	public static ProtocalAddressConfig GetDefaultConfig()
	{
		return new ProtocalAddressConfig
		{
			elements = new List<Element>
			{
				new Element
				{
					key = "Address",
					name = "变量地址",
					type = "value",
					valueRule = new ValueRule
					{
						rule = "^.+$"
					}
				},
				new Element
				{
					key = "Length",
					name = "长度",
					type = "value",
					systemType = "StrLength"
				}
			},
			designer = JsonConvert.DeserializeObject<List<JObject>>("\r\n                    [\r\n                        {\r\n\t\t\t\t            \"model\": [],\r\n\t\t\t\t            \"dataType\": [],\r\n\t\t\t\t            \"Address\": [],\r\n\t\t\t\t            \"displayAddress\": \"{Address}\"\r\n\t\t\t            },\r\n\t\t\t            {\r\n\t\t\t\t            \"model\": [],\r\n\t\t\t\t            \"dataType\": [\r\n\t\t\t\t\t            \"字符串\",\r\n\t\t\t\t\t            \"宽字符串\",\r\n\t\t\t\t\t            \"文本变量8位字符集\",\r\n\t\t\t\t\t            \"文本变量16位字符集\"\r\n\t\t\t\t            ],\r\n\t\t\t\t            \"Address\": [],\r\n\t\t\t\t            \"Length\": [],\r\n\t\t\t\t            \"displayAddress\": \"{Address}\"\r\n\t\t\t            }\r\n                    ]\r\n                ")
		};
	}
}
