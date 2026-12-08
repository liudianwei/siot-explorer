using System;
using System.ComponentModel;

namespace ProductFlow.Settings;

[Serializable]
public class ProductFlowElement : ProductFlowElementBase
{
	public ProductLayout Layout { get; }

	public ProductFlowElement()
	{
		Layout = new ProductLayout();
		Layout.Column.Value = 4;
		Layout.Row.Value = 4;
	}

	protected override void OnWatch()
	{
		Layout.Row.PropertyChanged += Row_PropertyChanged;
		Layout.Column.PropertyChanged += Column_PropertyChanged;
	}

	private void Column_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		FlushCorrelationInfos();
	}

	private void Row_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		FlushCorrelationInfos();
	}

	protected override void OnUnWatch()
	{
		Layout.Row.PropertyChanged -= Row_PropertyChanged;
		Layout.Column.PropertyChanged -= Column_PropertyChanged;
	}

	protected override int GetTotalProductCount()
	{
		return Layout.Row.Value * Layout.Column.Value;
	}
}
