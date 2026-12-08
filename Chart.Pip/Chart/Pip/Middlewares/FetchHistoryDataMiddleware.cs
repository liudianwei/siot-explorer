using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Model;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip.Services;
using Microsoft.Extensions.DependencyInjection;
using SYC.InfluxService;

namespace Chart.Pip.Middlewares;

public class FetchHistoryDataMiddleware<TContext> : IMiddleware<TContext> where TContext : ProcessingContext
{
	public async Task InvokeAsync(MiddlewareContext<TContext> context, Handler<TContext> next)
	{
		HistoryData historyData = context.ServiceProvider.EnsureGetService<HistoryData>();
		InfluxDataProvider provider = context.ServiceProvider.GetService<InfluxDataProvider>();
		if (provider == null)
		{
			provider = new InfluxDataProvider(context.ServiceProvider.EnsureGetService<InfluxDB>());
		}
		IInfluxQLBuilder influxQLBuilder = context.ServiceProvider.EnsureGetService<IInfluxQLBuilder>();
		context.ServiceProvider.GetService<FetchOptions>();
		AttackableServiceProvider qlBuilderServiceProvider = new AttackableServiceProvider(context.ServiceProvider);
		qlBuilderServiceProvider.AddService(typeof(IControlProvider), context.Context.ControlProvider);
		string ql = influxQLBuilder.GetQL(qlBuilderServiceProvider);
		provider.QL = ql;
		IDataView dv = (await provider.GetAsync()).RowToColumn();
		if (historyData.XAxisSetting == XAxisSettings.Variable)
		{
			dv.Calcuration(historyData.ValueMethod);
			if (context.ServiceProvider.GetService<IgnoreInsertNull>() == null)
			{
				dv.InsertNulls();
			}
		}
		IVariableRoundable variableRounder = context.ServiceProvider.EnsureGetService<IVariableRoundable>();
		dv.RoundData(variableRounder, XAxisSettings.Time);
		context.Context.DataView = dv;
		await next(context);
	}
}
