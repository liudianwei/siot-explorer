using Ao.Middleware;
using Chart.Line.Data;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip;
using Chart.Pip.Middlewares;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Line;

public class LineStartup : ChartStartup<LineProcessingContext, LineChartElement>
{
	public override void Configure(IMiddlewareBuilder<LineProcessingContext> builder)
	{
		builder.UseExceptionCacher();
		if (Debug)
		{
			builder.Use(new LineAnalogDataMiddlware());
		}
		else
		{
			builder.UseDataStatusFetcher(SourceType);
		}
		builder.Use(new DefaultEndPoint<LineProcessingContext>());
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
