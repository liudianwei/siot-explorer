using System;
using System.Threading.Tasks;
using Ao.Middleware;
using SYC.LogToFile;

namespace Chart.Pip.Middlewares;

public class ExceptionMiddleware<TContext> : IMiddleware<TContext>
{
	public Task InvokeAsync(MiddlewareContext<TContext> context, Handler<TContext> next)
	{
		try
		{
			return next(context);
		}
		catch (Exception message)
		{
			SYCLog.Error(message);
			return Task.FromResult(0);
		}
	}
}
