using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ProductFlow.Flushing;

public class ProductDataContainer : ObservableCollection<ProductDataContainerItem>
{
	public ProductDataContainer()
	{
	}

	public ProductDataContainer(List<ProductDataContainerItem> list)
		: base(list)
	{
	}

	public ProductDataContainer(IEnumerable<ProductDataContainerItem> collection)
		: base(collection)
	{
	}
}
