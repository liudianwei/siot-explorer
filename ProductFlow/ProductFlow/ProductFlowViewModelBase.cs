using System.ComponentModel;
using Chart.Model;
using ProductFlow.Flushing;
using ProductFlow.Settings;

namespace ProductFlow;

public abstract class ProductFlowViewModelBase : NotifyableObject
{
	private ProductDataContainer dataContainer;

	private ProductFlowElement element;

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public virtual ProductFlowElement Element
	{
		get
		{
			return element;
		}
		set
		{
			RaisePropertyChanged(ref element, value, "Element");
		}
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
	public ProductDataContainer DataContainer
	{
		get
		{
			return dataContainer;
		}
		set
		{
			RaisePropertyChanged(ref dataContainer, value, "DataContainer");
		}
	}

	public ProductFlowViewModelBase(ProductFlowElement element)
	{
		Element = element;
		DataContainer = new ProductDataContainer();
	}
}
