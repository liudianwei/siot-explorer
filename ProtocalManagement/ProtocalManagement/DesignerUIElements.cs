using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;

namespace ProtocalManagement;

public class DesignerUIElements : List<DesignerUIElement>
{
	public string GetDisplayAddress(string dataType)
	{
		if (this.Any())
		{
			string displayAddress = this.Last()?.DisplayAddress;
			displayAddress = displayAddress.Replace("{dataType}", dataType);
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				DesignerUIElement item = enumerator.Current;
				displayAddress = displayAddress.Replace("{" + item.key + "}", (item.selectValue?.Key ?? item.valueRule?.FormatDefaultValue) ?? "");
			}
			return displayAddress;
		}
		return null;
	}

	public string GetStrLength()
	{
		return this.FirstOrDefault((DesignerUIElement e) => e.IsStrLength)?.valueRule?.defaultValue;
	}

	public bool Validate(out string error)
	{
		error = null;
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				DesignerUIElement item = enumerator.Current;
				if (!item.IsValue)
				{
					continue;
				}
				if (string.IsNullOrEmpty(item.valueRule.defaultValue))
				{
					error = "抱歉，" + item.name + "不可为空，请输入！";
					return false;
				}
				bool isInt = int.TryParse(item.valueRule.defaultValue, out var intValue);
				if (item.valueRule.minValue.HasValue && item.valueRule.maxValue.HasValue)
				{
					if (!isInt || intValue > item.valueRule.maxValue || intValue < item.valueRule.minValue)
					{
						error = $"抱歉，{item.name}格式不正确，只能输入{item.valueRule.minValue}至{item.valueRule.maxValue}之间的整数！";
						return false;
					}
				}
				else if (item.valueRule.minValue.HasValue)
				{
					if (!isInt || intValue < item.valueRule.minValue)
					{
						error = $"抱歉，{item.name}格式不正确，只能输入大于等于{item.valueRule.minValue}的整数！";
						return false;
					}
				}
				else if (item.valueRule.maxValue.HasValue)
				{
					if (!isInt || intValue > item.valueRule.maxValue)
					{
						error = $"抱歉，{item.name}格式不正确，只能输入小于等于{item.valueRule.maxValue}的整数！";
						return false;
					}
				}
				else if (item.valueRule.customFormat != null && item.valueRule.customFormat.StartsWith("M:"))
				{
					string[] firstConfig = item.valueRule.customFormat.Substring(2).Split('|')[0].Split('-');
					int getLength = item.valueRule.defaultValue.Length - int.Parse(firstConfig[1]);
					if (getLength < 0)
					{
						getLength = 0;
					}
					string nextValue = item.valueRule.defaultValue.Substring(getLength);
					if (!IsMatchPart(int.Parse(firstConfig[1]), nextValue))
					{
						error = "抱歉，" + item.name + "格式不正确，请输入！";
						return false;
					}
					string mValue = item.valueRule.defaultValue.Substring(0, getLength);
					if (!string.IsNullOrEmpty(mValue) && !IsMatchPart(10, mValue))
					{
						error = "抱歉，" + item.name + "格式不正确，请输入！";
						return false;
					}
				}
				if (!string.IsNullOrEmpty(item.valueRule.rule) && !Regex.IsMatch(item.valueRule.defaultValue, item.valueRule.rule))
				{
					error = "抱歉，" + item.name + "格式不正确，请输入！";
					return false;
				}
			}
		}
		return true;
	}

	private bool IsMatchPart(int v1, string value)
	{
		string matchStr = "^[0-9A-F]$";
		switch (v1)
		{
		case 16:
			matchStr = "^[0-9A-F]$";
			break;
		case 10:
			matchStr = "^[0-9]+$";
			break;
		}
		return Regex.Match(value, matchStr).Success;
	}

	public void ProcessAdvanced()
	{
		using Enumerator enumerator = GetEnumerator();
		while (enumerator.MoveNext())
		{
			DesignerUIElement element = enumerator.Current;
			JToken advancedStr = element.TryGetValue(element.key + "_Advanced");
			if (advancedStr == null)
			{
				continue;
			}
			string title = advancedStr["Title"]?.ToString();
			if (title == null)
			{
				continue;
			}
			element.name = title;
			using Enumerator enumerator2 = GetEnumerator();
			while (enumerator2.MoveNext())
			{
				DesignerUIElement item = enumerator2.Current;
				element.name = element.name.Replace("{" + item.key + "}", item.selectValue?.Key ?? "");
			}
		}
	}
}
