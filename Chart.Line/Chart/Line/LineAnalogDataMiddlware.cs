using System;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Line.Data;
using Chart.Model.Datas;
using Chart.Pip;

namespace Chart.Line;

public class LineAnalogDataMiddlware : IMiddleware<LineProcessingContext>
{
	public async Task InvokeAsync(MiddlewareContext<LineProcessingContext> context, Handler<LineProcessingContext> next)
	{
		int max = Math.Max(5, context.Context.Data.Variables.Count);
		IDataView data = await AnalogDataHelper.GenDataAsync<LineChartElement, LineVariable, Guid>(context.Context.Data, 100, max);
		context.Context.DataView = data;
	}
}
