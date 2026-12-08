using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace ProductFlow.Flushing;

public class ProductDataContainerItem : ObservableCollection<ProductShowInfo>
{
	public ProductDataContainerItem()
	{
	}

	public ProductDataContainerItem(List<ProductShowInfo> list)
		: base(list)
	{
	}

	public ProductDataContainerItem(IEnumerable<ProductShowInfo> collection)
		: base(collection)
	{
	}
}
