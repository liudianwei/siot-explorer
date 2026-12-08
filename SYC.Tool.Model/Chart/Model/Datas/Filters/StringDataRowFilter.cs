using System;

namespace Chart.Model.Datas.Filters;

public class StringDataRowFilter : DataRowFilterBase
{
	public static readonly string IncludeMatch = "模糊匹配";

	public static readonly string TargetMatch = "精准匹配";

	public string TextControl { get; }

	public StringDataRowFilter(string textControl)
	{
		if (string.IsNullOrEmpty(textControl))
		{
			throw new ArgumentNullException("textControl");
		}
		TextControl = textControl;
	}

	protected override bool IndexDataIsWant(IDataRowFilterContext ctx, int index)
	{
		if (ctx.ControlProvider.ContainsKey(TextControl))
		{
			StringValue target = ctx.Row[index].Value;
			StringValue matchType = ctx.GetTextControlMatch(TextControl);
			StringValue text = StringValue.Empty;
			if (matchType == StringValue.Empty)
			{
				matchType = new StringValue(TargetMatch);
				text = ctx.GetComboxControlValue(TextControl);
				if (text.Origin == "全部")
				{
					text = StringValue.Empty;
				}
			}
			else
			{
				text = ctx.GetTextInputControlValue(TextControl);
			}
			if (string.IsNullOrEmpty(text.Origin))
			{
				return true;
			}
			if (matchType.Origin != IncludeMatch)
			{
				return text?.GetHashCode() == target?.GetHashCode();
			}
			if (string.IsNullOrEmpty(text.Origin) && string.IsNullOrEmpty(target.Origin))
			{
				return true;
			}
			return target.Origin.Contains(text.Origin);
		}
		return true;
	}
}
