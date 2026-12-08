using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Datas.Filters;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Chart.Pip.Middlewares;

public class FetchExternalDataMiddleware<TContext> : IMiddleware<TContext> where TContext : ProcessingContext
{
	public async Task InvokeAsync(MiddlewareContext<TContext> context, Handler<TContext> next)
	{
		ExternalDataProvider provider = context.ServiceProvider.GetService<ExternalDataProvider>();
		ExternalData externalData = context.ServiceProvider.EnsureGetService<ExternalData>();
		FetchOptions settings = context.ServiceProvider.GetService<FetchOptions>();
		if (provider == null)
		{
			IDataOptions dataOptions = context.ServiceProvider.EnsureGetService<IDataOptions>();
			string[] variables = context.ServiceProvider.GetService<IVariablesProvider>().GetVariables();
			IDataRowFilterCollection dataRowFilterCollection = context.ServiceProvider.GetService<IDataRowFilterCollection>();
			IControlProvider controlProvider = context.Context.ControlProvider;
			IControlPropertyNameProvider propertyNameProvider = context.ServiceProvider.GetService<IControlPropertyNameProvider>();
			provider = new ExternalDataProvider(dataOptions.ProjectPath, variables, externalData)
			{
				Filters = dataRowFilterCollection,
				ControlProvider = controlProvider,
				PropertyNameProvider = propertyNameProvider
			};
		}
		if (settings != null)
		{
			provider.SkipCombine = settings.SkipExternalDataCombine;
		}
		provider.ControlGroup = context.ServiceProvider.GetService<FilterControlGroup>();
		IDataView dv = await provider.GetAsync();
		if (settings == null || !settings.SkipExternalRowToColumn)
		{
			dv = dv.RowToColumn();
		}
		if (settings != null && settings.ExternalFieldGroup && dv.Count != 0)
		{
			DataView nv = new DataView();
			List<StringValue> keys = dv.OrderByDescending((KeyValuePair<StringValue, IDataRow> x) => x.Value.Count).First().Value.Select((KeyValuePair<StringValue, StringValue> x) => x.Key).ToList();
			int columnCount = dv.GetIndex(0).Value.Count;
			for (int i = 0; i < columnCount; i++)
			{
				DataRow row = new DataRow();
				for (int j = 0; j < dv.Count; j++)
				{
					IDataRow n = dv.GetIndex(j).Value;
					if (n.Count > i)
					{
						KeyValuePair<StringValue, StringValue> val = n[i];
						row.Add(val);
					}
					else
					{
						row.Add(new KeyValuePair<StringValue, StringValue>(keys[j], StringValue.Empty));
					}
				}
				nv.Add(i, row);
			}
			dv = nv;
		}
		IVariableRoundable variableRounder = context.ServiceProvider.EnsureGetService<IVariableRoundable>();
		dv.RoundData(variableRounder, XAxisSettings.Time);
		context.Context.DataView = dv;
		await next(context);
	}
}
