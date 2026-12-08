using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Pip.Services;

namespace Chart.Dashboard;

public class DashboardAnalogDataMiddlware : IMiddleware<DashboardProcessingContext>
{
	public async Task InvokeAsync(MiddlewareContext<DashboardProcessingContext> context, Handler<DashboardProcessingContext> next)
	{
		AnalogDataProvider analogDataProvider = new AnalogDataProvider();
		analogDataProvider.Max = context.Context.ChartElement.Variable.Range.Max;
		analogDataProvider.Min = context.Context.ChartElement.Variable.Range.Min;
		analogDataProvider.MaxRow = 1;
		analogDataProvider.MinRow = 1;
		analogDataProvider.XAxisSettings = new string[1] { "aaaa" };
		analogDataProvider.YAxisSettings = new AnalogYAxisSetting[1]
		{
			new AnalogYAxisSetting
			{
				DecimalDigit = context.Context.ChartElement.Variable.ValueDigit,
				Name = context.Context.ChartElement.Variable.DimensionName
			}
		};
		IDataView datas = await analogDataProvider.GetAsync();
		if (datas != null)
		{
			KeyValuePair<StringValue, IDataRow> row = datas.FirstOrDefault();
			if (row.Value != null)
			{
				KeyValuePair<StringValue, StringValue> column = row.Value.FirstOrDefault();
				if (column.Value != null)
				{
					context.Context.ChartElement.Variable.SetValueNotNotify(column.Value);
				}
			}
		}
		context.Context.DataView = datas;
		await next(context);
	}
}
