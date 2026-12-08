using Ao.Middleware;
using Chart.Bar.Data;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip;
using Chart.Pip.Middlewares;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Bar;

public class BarStartup : ChartStartup<BarProcessingContext, BarChartElement>
{
	public override void Configure(IMiddlewareBuilder<BarProcessingContext> builder)
	{
		builder.UseExceptionCacher();
		if (Debug)
		{
			builder.Use(new BarAnalogDataMiddlware());
		}
		else
		{
			builder.UseDataStatusFetcher(SourceType);
		}
		builder.Use(new DefaultEndPoint<BarProcessingContext>());
	}

	public override void ConfigureService(IServiceCollection services)
	{
		services.AddChartServices(Target);
		services.AddDataSourceProvider();
		services.AddInfluxDb();
		services.AddDb();
		services.AddSingleton((IVariableRoundable)Target);
		if (SourceType == DataSourceTypes.External)
		{
			services.AddExternalFilterCollection(Target.ExternalData);
		}
	}
}
