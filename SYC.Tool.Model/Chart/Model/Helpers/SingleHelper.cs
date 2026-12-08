using System;

namespace Chart.Model.Helpers;

public static class SingleHelper
{
	public static string DigitCut(string value, int digit)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		try
		{
			int index = value.IndexOf('.');
			if (index == -1)
			{
				if (digit == 0)
				{
					return value;
				}
				string digStr = new string('0', digit);
				return value + "." + digStr;
			}
			if (value.Length - index - 1 == digit)
			{
				return value;
			}
			if (value.Length - index - 1 > digit)
			{
				int sub = index + 1 + digit;
				if (digit == 0)
				{
					sub--;
				}
				return value.Substring(0, sub);
			}
			string newstr = new string('0', index + digit + 1 - value.Length);
			value += newstr;
			return value;
		}
		catch (Exception)
		{
			return value;
		}
	}

	public static string DigitCut(this double value, int digit)
	{
		return DigitCut(value.ToString(), digit);
	}

	public static string DigitCut(this decimal value, int digit)
	{
		return DigitCut(value.ToString(), digit);
	}
}
