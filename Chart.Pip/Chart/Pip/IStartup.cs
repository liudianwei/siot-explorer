using Ao.Middleware;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Pip;

public interface IStartup<TContext>
{
	void ConfigureService(IServiceCollection services);

	void Configure(IMiddlewareBuilder<TContext> builder);
}
