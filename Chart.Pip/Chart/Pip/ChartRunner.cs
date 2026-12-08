using System;
using System.Threading.Tasks;
using Ao.Middleware;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Pip;

public static class ChartRunner
{
	public static Func<TContext, Task> Build<TContext>(IStartup<TContext> startup, MiddlewareBuilder<TContext> builder, Action<IServiceCollection> serviceConfig = null)
	{
		if (startup == null)
		{
			throw new ArgumentNullException("startup");
		}
		ServiceCollection services = new ServiceCollection();
		startup.ConfigureService(services);
		serviceConfig?.Invoke(services);
		startup.Configure(builder);
		ServiceProvider provider = services.BuildServiceProvider();
		Handler<TContext> handler = builder.Build();
		return (TContext context) => handler(new MiddlewareContext<TContext>(provider, context));
	}

	public static Func<TContext, Task> Build<TContext, TBuilder>(IStartup<TContext> startup, Action<IServiceCollection> serviceConfig = null) where TBuilder : MiddlewareBuilder<TContext>, new()
	{
		return Build(startup, new TBuilder(), serviceConfig);
	}

	public static Func<TContext, Task> Build<TContext>(IStartup<TContext> startup, Action<IServiceCollection> serviceConfig = null)
	{
		return Build<TContext, MiddlewareBuilder<TContext>>(startup, serviceConfig);
	}
}
