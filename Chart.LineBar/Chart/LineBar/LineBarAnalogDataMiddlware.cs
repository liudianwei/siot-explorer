using System;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.LineBar.Data;
using Chart.Model.Datas;
using Chart.Model.Identity.Filter;
using Chart.Pip;

namespace Chart.LineBar;

public class LineBarAnalogDataMiddlware : IMiddleware<LineBarProcessingContext>
{
	public async Task InvokeAsync(MiddlewareContext<LineBarProcessingContext> context, Handler<LineBarProcessingContext> next)
	{
		if (context.Context.Data.DataSource != DataSourceTypes.External)
		{
			int max = Math.Max(5, context.Context.Data.Variables.Count);
			IDataView data = await AnalogDataHelper.GenDataAsync<LineBarChartElement, LineBarVariable, Guid>(context.Context.Data, 300, max);
			context.Context.DataView = data;
		}
		else
		{
			IDataView data2 = await AnalogDataHelper.GenDataAsync<LineBarChartElement, LineBarVariable, Guid>(context.Context.Data);
			context.Context.DataView = data2;
		}
	}
}
