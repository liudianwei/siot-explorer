using System;
using System.Collections.Generic;
using System.Linq;
using Ao.Middleware;
using Chart.Dashboard.Data;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip;
using Chart.Pip.Middlewares;
using Chart.Pip.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Dashboard;

public class DashboardStartup : ChartStartup<DashboardProcessingContext, DashboardChartElement>
{
	public override void ConfigureService(IServiceCollection services)
	{
		services.AddDb();
		services.AddInfluxDb();
		services.AddDataSourceProvider();
		services.AddSingleton(Target);
		services.AddSingleton(Target.ExternalData);
		services.AddSingleton((IVariablesProvider)Target);
		services.AddSingleton((IVariableRoundable)Target);
		if (SourceType == DataSourceTypes.External)
		{
			services.AddExternalFilterCollection(Target.ExternalData);
		}
	}

	public override void Configure(IMiddlewareBuilder<DashboardProcessingContext> builder)
	{
		builder.UseExceptionCacher();
		if (SourceType == DataSourceTypes.History || SourceType == DataSourceTypes.Statistic)
		{
			throw new NotSupportedException($"不支持{SourceType}类型");
		}
		if (Debug)
		{
			if (SourceType == DataSourceTypes.Realy)
			{
				builder.Use(new DashboardAnalogDataMiddlware());
			}
		}
		else if (SourceType == DataSourceTypes.Realy)
		{
			Chart.Pip.MiddlewareBuilderExtensions.Use(builder, async (MiddlewareContext<DashboardProcessingContext> ctx) =>
			{
				RedisDataProvider provider = new RedisDataProvider();
				DashboardVariable variable = ctx.Context.ChartElement.Variable;
				provider.Variables = new string[1] { variable.VariableName };
				IDataView dv = await provider.GetAsync();
				ctx.Context.DataView = dv;
				if (dv != null)
				{
					KeyValuePair<StringValue, IDataRow> row = dv.FirstOrDefault();
					if (row.Value != null)
					{
						KeyValuePair<StringValue, StringValue> column = row.Value.FirstOrDefault();
						if (column.Value != null)
						{
							ctx.Context.ChartElement.Variable.SetValueNotNotify(column.Value);
						}
					}
					else
					{
						ctx.Context.ChartElement.Variable.SetValueNotNotify(0f);
					}
				}
			});
		}
		else if (SourceType == DataSourceTypes.External)
		{
			builder.Use(new FetchExternalDataMiddleware<DashboardProcessingContext>());
			builder.Use(new LoadValueFromDataViewMiddleware());
		}
		builder.Use(new DashboardEndPoint());
	}
}
