using System;
using System.Threading.Tasks;
using Ao.Middleware;

namespace Chart.Pip.Middlewares;

public class HandleMiddleware<TContext> : IMiddleware<TContext>
{
	public Action<MiddlewareContext<TContext>> Action { get; set; }

	public Task InvokeAsync(MiddlewareContext<TContext> context, Handler<TContext> next)
	{
		Action?.Invoke(context);
		return next(context);
	}
}
