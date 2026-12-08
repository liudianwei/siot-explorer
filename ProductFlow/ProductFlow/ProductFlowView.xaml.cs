using System.Windows.Controls;
using System.Windows.Markup;

namespace ProductFlow;

public partial class ProductFlowView : ItemsControl, IComponentConnector
{
	public ProductFlowView()
	{
		InitializeComponent();
	}
}
