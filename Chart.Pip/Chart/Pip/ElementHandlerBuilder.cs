using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Identity.Filter;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Pip;

public class ElementHandlerBuilder<TElement, TStartup, TProcessingContext> where TElement : INotifyPropertyChanged, IMultipleDataElement where TStartup : IStartup<TProcessingContext>, new() where TProcessingContext : ProcessingContext
{
	private static readonly ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[] EmptyLineHandlers = new ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[0];

	private readonly IEnumerable<TElement> elements;

	private Action<TElement, TStartup> startupConfig;

	private Action<TElement, IServiceCollection> serviceConfig;

	private Func<TElement, TProcessingContext> maker;

	private ElementHandlerBuilder(IEnumerable<TElement> elements)
	{
		this.elements = elements;
	}

	public ElementHandlerBuilder<TElement, TStartup, TProcessingContext> ConfigurateStartup(Action<TElement, TStartup> startupConfig)
	{
		this.startupConfig = startupConfig;
		return this;
	}

	public ElementHandlerBuilder<TElement, TStartup, TProcessingContext> ConfigurateServices(Action<TElement, IServiceCollection> serviceConfig)
	{
		this.serviceConfig = serviceConfig;
		return this;
	}

	public ElementHandlerBuilder<TElement, TStartup, TProcessingContext> ConfigurateContextMaker(Func<TElement, TProcessingContext> maker)
	{
		this.maker = maker;
		return this;
	}

	public IReadOnlyDictionary<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[]> Build()
	{
		Dictionary<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>[]> handlers = (from g in elements.Select((TElement c) =>
			{
				TStartup val = new TStartup();
				startupConfig?.Invoke(c, val);
				Func<TProcessingContext, Task> runner = ChartRunner.Build(val, (IServiceCollection services) =>
				{
					serviceConfig?.Invoke(c, services);
				});
				Func<Task<HandleResult<TElement, TProcessingContext>>> handler = async () =>
				{
					TProcessingContext ctx = maker(c);
					await runner(ctx);
					return new HandleResult<TElement, TProcessingContext>(c, ctx);
				};
				return new ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>(c, handler);
			})
			group g by g.Value.DataSource).ToDictionary((IGrouping<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>> g) => g.Key, (IGrouping<DataSourceTypes, ChangingHandler<TElement, HandleResult<TElement, TProcessingContext>>> g) => g.ToArray());
		foreach (DataSourceTypes item in KnowFilterSettings.KnowDataSourceTypes.Select((DescribableValue<DataSourceTypes> x) => x.Value))
		{
			if (!handlers.ContainsKey(item))
			{
				handlers[item] = EmptyLineHandlers;
			}
		}
		return handlers;
	}

	public static ElementHandlerBuilder<TElement, TStartup, TProcessingContext> From(IEnumerable<TElement> elements)
	{
		return new ElementHandlerBuilder<TElement, TStartup, TProcessingContext>(elements);
	}
}
