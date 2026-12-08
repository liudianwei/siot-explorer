using System.Collections.Generic;
using System.Threading.Tasks;
using ProductFlow.Settings;

namespace ProductFlow.Flushing;

public class IndexFlushAsyncAction : FlushAsyncActionBase
{
	private static readonly IDictionary<string, string> EmptyDatas = new Dictionary<string, string>();

	public IndexFlushAsyncAction(ProductFlowElement element, IProductContentAdapter productContentAdapter, ProductDataContainer container)
		: base(element, productContentAdapter, container)
	{
	}

	protected override Task<IDictionary<string, string>> GetDataAsync()
	{
		return Task.FromResult(EmptyDatas);
	}
}
