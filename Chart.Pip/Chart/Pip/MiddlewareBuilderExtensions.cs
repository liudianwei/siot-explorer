using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Datas.Filters;
using Chart.Model.Helpers;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip.Middlewares;
using Chart.Pip.Services;
using Microsoft.Extensions.DependencyInjection;
using SYC.InfluxService;
using StatisticsDataBase;

namespace Chart.Pip;

public static class MiddlewareBuilderExtensions
{
	public static void AddInfluxDb(this IServiceCollection services)
	{
		services.AddSingleton<InfluxDB>();
	}

	public static void AddDataSourceProvider(this IServiceCollection services)
	{
		services.AddSingleton<DataSourceProvider>();
	}

	public static void AddExternalFilterCollection(this IServiceCollection services, ExternalData externalData)
	{
		if (externalData == null)
		{
			throw new ArgumentNullException("externalData");
		}
		IEnumerable<ExternalFilterSetting> source = externalData.FilterSettingItems.Where((ExternalFilterSetting x) => !string.IsNullOrEmpty(x.FilterFieldName));
		FilterControlGroup group = new FilterControlGroup();
		DataRowFilterCollection filterCollection = new DataRowFilterCollection(((IEnumerable<KeyValuePair<string, IDataRowFilter[]>>)(from x in source
			group x by x.FilterFieldName).ToDictionary((IGrouping<string, ExternalFilterSetting> x) => x.Key, (IGrouping<string, ExternalFilterSetting> x) =>
		{
			List<IDataRowFilter> list = new List<IDataRowFilter>();
			foreach (ExternalFilterSetting current in x)
			{
				IDataRowFilter dataRowFilter = null;
				switch (current.FilterType)
				{
				case FilterTypes.Date:
					if (!string.IsNullOrEmpty(current.FilterControlValue?.First) && !string.IsNullOrEmpty(current.FilterControlValue?.Second))
					{
						dataRowFilter = new DateTimeDataRowFilter(current.FilterControlValue.First, current.FilterControlValue.Second);
					}
					break;
				case FilterTypes.Text:
					if (!string.IsNullOrEmpty(current.FilterControlValue?.First))
					{
						dataRowFilter = new StringDataRowFilter(current.FilterControlValue.First);
					}
					break;
				case FilterTypes.Number:
					if (!string.IsNullOrEmpty(current.FilterControlValue?.First))
					{
						dataRowFilter = new NumericalDataRowFilter(current.FilterControlValue.First);
					}
					break;
				}
				if (dataRowFilter != null)
				{
					list.Add(dataRowFilter);
					if (!string.IsNullOrEmpty(current.Group))
					{
						List<IDataRowFilter> value = null;
						if (!group.TryGetValue(current.Group, out value))
						{
							value = new List<IDataRowFilter>();
							group.Add(current.Group, value);
						}
						value.Add(dataRowFilter);
						dataRowFilter.Group = current.Group;
					}
				}
			}
			return list.ToArray();
		})).ToDictionary((Func<KeyValuePair<string, IDataRowFilter[]>, string>)((KeyValuePair<string, IDataRowFilter[]> x) => x.Key), (Func<KeyValuePair<string, IDataRowFilter[]>, IReadOnlyCollection<IDataRowFilter>>)((KeyValuePair<string, IDataRowFilter[]> x) => x.Value)));
		services.AddSingleton(group);
		services.AddSingleton((IDataRowFilterCollection)filterCollection);
	}

	public static T EnsureGetService<T>(this IServiceProvider provider)
	{
		T service = provider.GetService<T>();
		if (service == null)
		{
			ThrowHelper.ThrowSerivceNotFound<T>();
		}
		return service;
	}

	public static void AddChartServices(this IServiceCollection services, IChartWithMultipleSources chartobj)
	{
		services.AddSingleton((IVariablesProvider)chartobj);
		services.AddSingleton((IControlControllable)chartobj);
		services.AddSingleton((IMultipleDataElement)chartobj);
		services.AddSingleton((IInfluxQLBuilder)chartobj);
		services.AddSingleton((IMultipleDataStatus)chartobj);
		services.AddSingleton(chartobj.RealtimeData);
		services.AddSingleton(chartobj.HistoryData);
		services.AddSingleton(chartobj.StatisticsData);
		services.AddSingleton(chartobj.ExternalData);
	}

	public static IMiddlewareBuilder<TContext> UseDataStatusFetcher<TContext>(this IMiddlewareBuilder<TContext> builder, DataSourceTypes type) where TContext : ProcessingContext
	{
		switch (type)
		{
		case DataSourceTypes.Realy:
			builder.Use(new FetchRealyDataMiddleware<TContext>());
			break;
		case DataSourceTypes.History:
			builder.Use(new FetchHistoryDataMiddleware<TContext>());
			break;
		case DataSourceTypes.Statistic:
			builder.Use(new FetchStatisticDataMiddleware<TContext>());
			break;
		case DataSourceTypes.External:
			builder.Use(new FetchExternalDataMiddleware<TContext>());
			break;
		default:
			throw new NotSupportedException(type.ToString());
		}
		return builder;
	}

	public static void AddDb(this IServiceCollection services)
	{
		services.AddScoped<StatisticsDbContext>();
	}

	public static void UseExceptionCacher<TContext>(this IMiddlewareBuilder<TContext> builder)
	{
		builder.Use(new ExceptionMiddleware<TContext>());
	}

	public static void Use<TContext>(this IMiddlewareBuilder<TContext> builder, Action<MiddlewareContext<TContext>> action)
	{
		builder.Use(new HandleMiddleware<TContext>
		{
			Action = action
		});
	}

	public static void Use<TContext>(this IMiddlewareBuilder<TContext> builder, Func<MiddlewareContext<TContext>, Task> func)
	{
		builder.Use(new AsyncHandleMiddleware<TContext>
		{
			Func = func
		});
	}
}
