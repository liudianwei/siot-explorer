using System.Threading.Tasks;
using Ao.Middleware;

namespace Chart.Pip.Middlewares;

public class DefaultEndPoint<TContext> : IMiddleware<TContext>
{
	public Task InvokeAsync(MiddlewareContext<TContext> context, Handler<TContext> next)
	{
		return Task.FromResult(0);
	}
}
