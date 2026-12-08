using System;

namespace Chart.Model.Datas.Filters;

public static class DataRowFilterContextExtensions
{
	public static StringValue GetValue(this IDataRowFilterContext ctx, string controlName, string propertyName)
	{
		if (string.IsNullOrEmpty(controlName))
		{
			throw new ArgumentNullException("controlName");
		}
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		if (ctx.ControlProvider != null && ctx.ControlProvider.ContainsKey(controlName))
		{
			IPropertyProvider control = ctx.ControlProvider?[controlName];
			if (control == null || !control.ContainsKey(propertyName))
			{
				return StringValue.Empty;
			}
			return control[propertyName];
		}
		return StringValue.Empty;
	}

	public static StringValue GetComboxControlValue(this IDataRowFilterContext ctx, string controlName)
	{
		return ctx.GetValue(controlName, ctx.PropertyNameProvider.ComboBoxValuePropertyName);
	}

	public static StringValue GetDateTimeControlValue(this IDataRowFilterContext ctx, string controlName)
	{
		return ctx.GetValue(controlName, ctx.PropertyNameProvider.TimePropertyName);
	}

	public static StringValue GetTextInputControlValue(this IDataRowFilterContext ctx, string controlName)
	{
		return ctx.GetValue(controlName, ctx.PropertyNameProvider.TextPropertyName);
	}

	public static StringValue GetNumericalControlValue1(this IDataRowFilterContext ctx, string controlName)
	{
		return ctx.GetValue(controlName, ctx.PropertyNameProvider.NumericalValue1PropertyName);
	}

	public static StringValue GetNumericalControlValue2(this IDataRowFilterContext ctx, string controlName)
	{
		return ctx.GetValue(controlName, ctx.PropertyNameProvider.NumericalValue2PropertyName);
	}

	public static StringValue GetNumericalControlComparerType(this IDataRowFilterContext ctx, string controlName)
	{
		return ctx.GetValue(controlName, ctx.PropertyNameProvider.SelectedComparerTypePropertyName);
	}

	public static StringValue GetTextControlMatch(this IDataRowFilterContext ctx, string controlName)
	{
		return ctx.GetValue(controlName, ctx.PropertyNameProvider.TextMatchPropertyName);
	}
}
