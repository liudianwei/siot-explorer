using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace SCMSExplorer;

public class MathConverter : IValueConverter
{
	private static readonly char[] _allOperators = new char[7] { '+', '-', '*', '/', '%', '(', ')' };

	private static readonly List<string> _grouping = new List<string> { "(", ")" };

	private static readonly List<string> _operators = new List<string> { "+", "-", "*", "/", "%" };

	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		string text = parameter as string;
		text = text.Replace(" ", "");
		text = text.Replace("@VALUE", value.ToString());
		List<double> numbers = new List<double>();
		string[] array = text.Split(_allOperators);
		foreach (string text2 in array)
		{
			if (text2 != string.Empty)
			{
				if (!double.TryParse(text2, out var result))
				{
					throw new InvalidCastException();
				}
				numbers.Add(result);
			}
		}
		EvaluateMathString(ref text, ref numbers, 0);
		return numbers[0];
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		throw new NotImplementedException();
	}

	private void EvaluateMathString(ref string mathEquation, ref List<double> numbers, int index)
	{
		string nextToken = GetNextToken(mathEquation);
		while (nextToken != string.Empty)
		{
			mathEquation = mathEquation.Remove(0, nextToken.Length);
			if (_grouping.Contains(nextToken))
			{
				if (!(nextToken == "("))
				{
					if (nextToken == ")")
					{
						break;
					}
				}
				else
				{
					EvaluateMathString(ref mathEquation, ref numbers, index);
				}
			}
			if (_operators.Contains(nextToken))
			{
				string nextToken2 = GetNextToken(mathEquation);
				if (nextToken2 == "(")
				{
					EvaluateMathString(ref mathEquation, ref numbers, index + 1);
				}
				if (numbers.Count <= index + 1 || (double.Parse(nextToken2) != numbers[index + 1] && !(nextToken2 == "(")))
				{
					throw new FormatException("运算符与数字不匹配");
				}
				switch (nextToken)
				{
				case "+":
					numbers[index] += numbers[index + 1];
					break;
				case "-":
					numbers[index] -= numbers[index + 1];
					break;
				case "*":
					numbers[index] *= numbers[index + 1];
					break;
				case "/":
					numbers[index] /= numbers[index + 1];
					break;
				case "%":
					numbers[index] %= numbers[index + 1];
					break;
				}
				numbers.RemoveAt(index + 1);
			}
			nextToken = GetNextToken(mathEquation);
		}
	}

	private string GetNextToken(string mathEquation)
	{
		if (mathEquation == string.Empty)
		{
			return string.Empty;
		}
		string text = "";
		for (int i = 0; i < mathEquation.Length; i++)
		{
			char value = mathEquation[i];
			if (_allOperators.Contains(value))
			{
				if (!(text == ""))
				{
					return text;
				}
				return value.ToString();
			}
			text += value;
		}
		return text;
	}
}
