using System;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Bar.Data;
using Chart.Model.Datas;
using Chart.Pip;

namespace Chart.Bar;

public class BarAnalogDataMiddlware : IMiddleware<BarProcessingContext>
{
	public async Task InvokeAsync(MiddlewareContext<BarProcessingContext> context, Handler<BarProcessingContext> next)
	{
		IDataView data = await AnalogDataHelper.GenDataAsync<BarChartElement, BarVariable, Guid>(context.Context.Data);
		context.Context.DataView = data;
	}
}
