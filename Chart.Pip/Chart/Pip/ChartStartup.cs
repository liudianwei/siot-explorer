using Ao.Middleware;
using Chart.Model.Identity.Filter;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Pip;

public abstract class ChartStartup<TContext, TElement> : IStartup<TContext>
{
	public TElement Target { get; set; }

	public bool Debug { get; set; }

	public DataSourceTypes SourceType { get; set; }

	public abstract void Configure(IMiddlewareBuilder<TContext> builder);

	public abstract void ConfigureService(IServiceCollection services);
}
