using System.Linq;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Model;

namespace Chart.Dashboard;

public class LoadValueFromDataViewMiddleware : IMiddleware<DashboardProcessingContext>
{
	public Task InvokeAsync(MiddlewareContext<DashboardProcessingContext> context, Handler<DashboardProcessingContext> next)
	{
		if (context.Context.DataView != null)
		{
			StringValue v = context.Context.DataView.FirstOrDefault().Value?.FirstOrDefault().Value;
			context.Context.ChartElement.Variable.Value = v ?? ((StringValue)0);
		}
		return next(context);
	}
}
