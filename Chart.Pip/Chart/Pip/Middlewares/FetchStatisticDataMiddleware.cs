using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip.Services;
using Microsoft.Extensions.DependencyInjection;
using SYC.MYSQl;

namespace Chart.Pip.Middlewares;

public class FetchStatisticDataMiddleware<TContext> : IMiddleware<TContext> where TContext : ProcessingContext
{
	public async Task InvokeAsync(MiddlewareContext<TContext> context, Handler<TContext> next)
	{
		StatisticalDataProvider provider = context.ServiceProvider.GetService<StatisticalDataProvider>();
		IVariablesProvider variableProviders = context.ServiceProvider.EnsureGetService<IVariablesProvider>();
		StatisticsData statisticData = context.ServiceProvider.EnsureGetService<StatisticsData>();
		string[] variables = variableProviders.GetVariables();
		FetchOptions options = context.ServiceProvider.GetService<FetchOptions>();
		if (provider == null)
		{
			IControlProvider controlProvider = context.Context.ControlProvider;
			IControlControllable controlController = context.ServiceProvider.EnsureGetService<IControlControllable>();
			IControlPropertyNameProvider propertyNameProvider = context.ServiceProvider.EnsureGetService<IControlPropertyNameProvider>();
			MySqlHelper mySqlHelper = context.ServiceProvider.EnsureGetService<MySqlHelper>();
			IDataOptions databaseOptions = context.ServiceProvider.EnsureGetService<IDataOptions>();
			Func<FilterControlPickerTypes, string, StringValue> getData = (FilterControlPickerTypes type, string propName) =>
			{
				if (!string.IsNullOrEmpty(propName))
				{
					FilterControlPicker filterControlPicker = controlController.ControlPickers.FirstOrDefault((FilterControlPicker f) => f.PickerType == type);
					if (filterControlPicker != null && filterControlPicker.FilterControl != null && controlProvider.ContainsKey(filterControlPicker.FilterControl.ElementName))
					{
						IPropertyProvider propertyProvider = controlProvider[filterControlPicker.FilterControl.ElementName];
						if (propertyProvider != null)
						{
							return propertyProvider.GetValue(propName);
						}
					}
				}
				return StringValue.Empty;
			};
			DateTime beginTime = getData(FilterControlPickerTypes.BeginTime, propertyNameProvider.TimePropertyName).DateTimeValue ?? DateTime.MinValue;
			DateTime endTime = getData(FilterControlPickerTypes.EndTime, propertyNameProvider.TimePropertyName).DateTimeValue ?? DateTime.MaxValue;
			string shiftName = null;
			if (statisticData.ShiftsType != ShiftsTypes.All && statisticData.ShiftsType != ShiftsTypes.New && statisticData.ShiftsType != ShiftsTypes.WithControl)
			{
				shiftName = statisticData.ShiftName;
			}
			else if (statisticData.ShiftsType == ShiftsTypes.WithControl)
			{
				shiftName = getData(FilterControlPickerTypes.Shift, propertyNameProvider.ComboBoxValuePropertyName).Origin ?? string.Empty;
			}
			string timeUnit = getData(FilterControlPickerTypes.TimeUnit, propertyNameProvider.ComboBoxValuePropertyName).Origin ?? string.Empty;
			string dbName = databaseOptions.StatisticsDbName;
			provider = new StatisticalDataProvider
			{
				Variables = variables,
				BeginTime = beginTime,
				EndTime = endTime,
				MySqlHelper = mySqlHelper,
				ShiftValue = shiftName,
				TimeUnitValue = timeUnit,
				StatisticsData = statisticData,
				DatabaseString = dbName,
				SkipFormatterTime = (options?.SkipFormatterTime ?? false)
			};
			if (options != null)
			{
				provider.AllShifts = options.StatisticsAllShifts;
			}
		}
		IDataView res = await provider.GetAsync();
		if (options == null || !options.SkipStatisticRowToColumn)
		{
			res = res.RowToColumn();
		}
		if (statisticData.XAxisSetting == XAxisSettings.Variable)
		{
			KeyValuePair<StringValue, IDataRow>[] rows = res.ToArray();
			res.Clear();
			foreach (string varName in variables)
			{
				KeyValuePair<StringValue, IDataRow> row = rows.FirstOrDefault((KeyValuePair<StringValue, IDataRow> f) => f.Key.Origin == varName);
				if (row.Value == null)
				{
					res.Add(varName, new DataRow());
				}
				else
				{
					res.Add(varName, row.Value);
				}
			}
		}
		if (statisticData.XAxisSetting == XAxisSettings.Variable && statisticData.ValueMethod != ValueMethods.Origin)
		{
			res.Calcuration(statisticData.ValueMethod);
			if (context.ServiceProvider.GetService<IgnoreInsertNull>() == null)
			{
				res.InsertNulls();
			}
		}
		IVariableRoundable variableRounder = context.ServiceProvider.EnsureGetService<IVariableRoundable>();
		res.RoundData(variableRounder, XAxisSettings.Time);
		context.Context.DataView = res;
		await next(context);
	}
}
