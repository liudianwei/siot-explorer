using System.Collections.Generic;
using System.Threading.Tasks;
using Ao.Middleware;
using Chart.Model.Datas;
using Chart.Model.Identity;
using Chart.Model.Identity.Filter;
using Chart.Pip;

namespace Chart.Pie;

public class PieAnalogDataMiddlware : IMiddleware<PieProcessingContext>
{
	public async Task InvokeAsync(MiddlewareContext<PieProcessingContext> context, Handler<PieProcessingContext> next)
	{
		AnalogDataHelper.IsTime(context.Context.Data);
		IEnumerable<VariableInfoBase> variables2;
		if (!context.Context.Data.IsUseVariables2)
		{
			IEnumerable<VariableInfoBase> variables = context.Context.Data.Variables;
			variables2 = variables;
		}
		else
		{
			IEnumerable<VariableInfoBase> variables = context.Context.Data.Variables2;
			variables2 = variables;
		}
		IDataView view = await AnalogDataHelper.GenData(variables2, XAxisSettings.Time);
		context.Context.DataView = view;
	}
}
