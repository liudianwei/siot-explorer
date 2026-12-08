using System.Threading.Tasks;
using Ao.Middleware;

namespace Chart.Bar;

public class BarEndPoint : IMiddleware<BarProcessingContext>
{
	public Task InvokeAsync(MiddlewareContext<BarProcessingContext> context, Handler<BarProcessingContext> next)
	{
		return Task.FromResult(0);
	}
}
