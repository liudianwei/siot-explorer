using Ao.Middleware;
using Chart.LineBar.Data;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip;
using Chart.Pip.Middlewares;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.LineBar;

public class LineBarStartup : ChartStartup<LineBarProcessingContext, LineBarChartElement>
{
	public override void Configure(IMiddlewareBuilder<LineBarProcessingContext> builder)
	{
		builder.UseExceptionCacher();
		if (Debug)
		{
			builder.Use(new LineBarAnalogDataMiddlware());
		}
		else
		{
			builder.UseDataStatusFetcher(SourceType);
		}
		builder.Use(new DefaultEndPoint<LineBarProcessingContext>());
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
