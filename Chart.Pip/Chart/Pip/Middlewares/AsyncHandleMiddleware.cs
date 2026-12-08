using System;
using System.Threading.Tasks;
using Ao.Middleware;

namespace Chart.Pip.Middlewares;

public class AsyncHandleMiddleware<TContext> : IMiddleware<TContext>
{
	public Func<MiddlewareContext<TContext>, Task> Func { get; set; }

	public async Task InvokeAsync(MiddlewareContext<TContext> context, Handler<TContext> next)
	{
		await Func(context);
		await next(context);
	}
}
