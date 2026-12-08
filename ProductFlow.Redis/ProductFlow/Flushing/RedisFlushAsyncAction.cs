using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductFlow.Settings;
using SYC.DataService;

namespace ProductFlow.Flushing;

public class RedisFlushAsyncAction : FlushAsyncActionBase
{
	public RedisFlushAsyncAction(ProductFlowElement element, IProductContentAdapter productContentAdapter, ProductDataContainer container)
		: base(element, productContentAdapter, container)
	{
	}

	protected override Task<IDictionary<string, string>> GetDataAsync()
	{
		List<string> keys = (from l in Element.GetAllVariables().Distinct()
			select (l)).ToList();
		return Task.FromResult((IDictionary<string, string>)new DAService().BatchRead(keys));
	}
}
