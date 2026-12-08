using System.Threading.Tasks;
using Ao.Middleware;

namespace Chart.Dashboard;

public class DashboardEndPoint : IMiddleware<DashboardProcessingContext>
{
	public Task InvokeAsync(MiddlewareContext<DashboardProcessingContext> context, Handler<DashboardProcessingContext> next)
	{
		return Task.FromResult(0);
	}
}
