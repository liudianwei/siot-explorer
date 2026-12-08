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

public class FetchRealyDataMiddleware<TContext> : IMiddleware<TContext> where TContext : ProcessingContext
{
	public async Task InvokeAsync(MiddlewareContext<TContext> context, Handler<TContext> next)
	{
		RealtimeData realyData = context.ServiceProvider.EnsureGetService<RealtimeData>();
		string[] variables = context.ServiceProvider.EnsureGetService<IVariablesProvider>().GetVariables();
		IDataView res = null;
		if (realyData.XAxisSetting == XAxisSettings.Variable && realyData.TimeType == TimeTypes.Now)
		{
			RedisDataProvider provider = context.ServiceProvider.GetService<RedisDataProvider>();
			if (provider == null)
			{
				provider = new RedisDataProvider
				{
					Variables = variables
				};
			}
			res = await provider.GetAsync();
			if (context.ServiceProvider.GetService<IgnoreInsertNull>() == null)
			{
				res.InsertNulls();
			}
		}
		if (res == null)
		{
			string ql = context.ServiceProvider.EnsureGetService<IInfluxQLBuilder>().GetQL(context.ServiceProvider);
			res = await new InfluxDataProvider(context.ServiceProvider.EnsureGetService<InfluxDB>())
			{
				QL = ql
			}.GetAsync();
			if (context.ServiceProvider.GetService<IgnoreInsertNull>() == null)
			{
				res = res.RowToColumn();
			}
			if (realyData.XAxisSetting == XAxisSettings.Variable && realyData.TimeType == TimeTypes.Recent)
			{
				res.Calcuration(realyData.ValueMethod);
				res.InsertNulls();
			}
		}
		IVariableRoundable variableRounder = context.ServiceProvider.EnsureGetService<IVariableRoundable>();
		res.RoundData(variableRounder, XAxisSettings.Time);
		context.Context.DataView = res;
		await next(context);
	}
}
