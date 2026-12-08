using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CSharp;
using Newtonsoft.Json;

namespace ProtocalManagement;

public class BatchAddConfig
{
	private static string FixChars = "0123456789ABCDEFGHJKLMNPQRSTUVWXYZ";

	[JsonIgnore]
	public string Key { get; set; }

	public string step { get; set; }

	public string format { get; set; }

	public bool FormatIsNumber => format != "String";

	[JsonIgnore]
	public int? ReallyStepValue { get; private set; }

	public bool Increase(string strLength, BatchAddConfig config, DesignerUIElement element)
	{
		bool increaseNext = false;
		int intValue;
		if (config.format == "String")
		{
			string value = element.valueRule.defaultValue;
			bool flag = Regex.IsMatch(value.Substring(value.Length - 1, 1), "^\\d+$");
			MatchCollection mactches = Regex.Matches(value, "\\d+");
			if (flag && mactches.Count > 0)
			{
				element.valueRule.defaultValue = value.Substring(0, value.Length - mactches[mactches.Count - 1].Length) + (int.Parse(mactches[mactches.Count - 1].ToString()) + 1);
			}
			else
			{
				element.valueRule.defaultValue = value + "0";
			}
		}
		else if (config.format.StartsWith("M:"))
		{
			string[] value2 = config.format.Substring(2).Split('|');
			string[] firstConfig = value2[0].Split('-');
			int getLength = element.valueRule.defaultValue.Length - int.Parse(firstConfig[1]);
			if (getLength < 0)
			{
				getLength = 0;
			}
			string nextValue = element.valueRule.defaultValue.Substring(getLength);
			string rightPart = Increase(nextValue, config.GetStep(strLength), int.Parse(firstConfig[0]), out var increaseCount);
			nextValue = new string(element.valueRule.defaultValue.Take(getLength).ToArray());
			string leftPart = Increase(string.IsNullOrEmpty(nextValue) ? "0" : nextValue, increaseCount, int.Parse(value2[1]), out increaseCount);
			if (increaseCount == 0 && leftPart == "0")
			{
				leftPart = string.Empty;
			}
			if (increaseCount != 0)
			{
				leftPart += JinZhiConvert(increaseCount, value2[1]);
			}
			element.valueRule.defaultValue = new string(leftPart.Reverse().ToArray()) + rightPart;
		}
		else if (int.TryParse(element.valueRule.defaultValue, out intValue) && element.valueRule.minValue.HasValue && element.valueRule.maxValue.HasValue)
		{
			List<int> values = Enumerable.Range(element.valueRule.minValue.Value, element.valueRule.maxValue.Value - element.valueRule.minValue.Value + 1).ToList();
			int nextIndex = values.IndexOf(intValue) + config.GetStep(strLength);
			if (nextIndex > values.Count - 1)
			{
				nextIndex = 0;
				increaseNext = true;
			}
			element.valueRule.defaultValue = values[nextIndex].ToString();
		}
		else
		{
			string result = Increase(element.valueRule.defaultValue, config.GetStep(strLength), int.Parse(format), out var increaseCount2);
			if (increaseCount2 != 0)
			{
				string temp = result + JinZhiConvert(increaseCount2);
				temp = new string(temp.Reverse().ToArray());
				if (Regex.IsMatch(temp, element.valueRule.rule))
				{
					result = new string(temp.Reverse().ToArray());
				}
			}
			element.valueRule.defaultValue = new string(result.Reverse().ToArray());
		}
		return increaseNext;
	}

	private string Increase(string value, int step, int format, out int increaseCount)
	{
		increaseCount = 0;
		List<char> source = FixChars.Take(format).ToList();
		string result = string.Empty;
		bool first = true;
		foreach (char item in value.Reverse())
		{
			int nextIndex = source.IndexOf(item);
			int currentStep = (first ? step : increaseCount);
			increaseCount = 0;
			step = 1;
			for (int i = 0; i < currentStep; i++)
			{
				nextIndex++;
				if (nextIndex > source.Count - 1)
				{
					nextIndex = 0;
					increaseCount++;
				}
			}
			result += source[nextIndex];
			first = false;
		}
		return result;
	}

	private string JinZhiConvert(int Val, string format = null)
	{
		int intFormat = int.Parse(format ?? this.format);
		List<string> r = new List<string>();
		do
		{
			int y = Val % intFormat;
			r.Add(FixChars[y].ToString());
			Val = (int)Math.Floor((double)Val / (double)intFormat);
		}
		while (Val > 0);
		r.Reverse();
		return string.Join("", r.ToArray());
	}

	public int GetStep(string strLength)
	{
		if (ReallyStepValue.HasValue)
		{
			return ReallyStepValue.Value;
		}
		if (!step.Contains("StrLength"))
		{
			ReallyStepValue = int.Parse(step);
		}
		else
		{
			int stepInt = int.Parse(strLength);
			string code = $"\r\n                public class BatchAddConfigStepHelper {{\r\n                   public int StrLength={stepInt};\r\n                   public int Get() {{ return {step}; }}\r\n                }}\r\n                ";
			CompilerParameters options = new CompilerParameters();
			options.GenerateExecutable = false;
			options.GenerateInMemory = false;
			Type type = new CSharpCodeProvider().CompileAssemblyFromSource(options, code).CompiledAssembly.GetType("BatchAddConfigStepHelper");
			object abc = Activator.CreateInstance(type);
			object result = type.GetMethod("Get").Invoke(abc, null);
			ReallyStepValue = (int)result;
		}
		return ReallyStepValue.Value;
	}
}
