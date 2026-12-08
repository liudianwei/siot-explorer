using Ao.Middleware;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pie.Data;
using Chart.Pip;
using Chart.Pip.Middlewares;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Pie;

public class PieStartup : ChartStartup<PieProcessingContext, PieChartElement>
{
	public override void Configure(IMiddlewareBuilder<PieProcessingContext> builder)
	{
		builder.UseExceptionCacher();
		if (Debug)
		{
			builder.Use(new PieAnalogDataMiddlware());
		}
		else
		{
			builder.UseDataStatusFetcher(SourceType);
		}
		builder.Use(new DefaultEndPoint<PieProcessingContext>());
	}

	public override void ConfigureService(IServiceCollection services)
	{
		services.AddChartServices(Target);
		services.AddDataSourceProvider();
		services.AddInfluxDb();
		services.AddDb();
		services.AddSingleton<IgnoreInsertNull>();
		services.AddSingleton((IVariableRoundable)Target);
		if (SourceType == DataSourceTypes.External)
		{
			services.AddExternalFilterCollection(Target.ExternalData);
		}
	}
}
