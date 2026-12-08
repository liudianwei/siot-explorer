using System.Windows;
using Chart.Model;
using ProductFlow.Settings.Information;

namespace ProductFlow.Flushing;

public class ProductShowInfo : NotifyableObject
{
	private UIElement uIElement;

	public UIElement UIElement
	{
		get
		{
			return uIElement;
		}
		set
		{
			RaisePropertyChanged(ref uIElement, value, "UIElement");
		}
	}

	public ShowInfo ShowInfo { get; }

	public ProductShowInfo(ShowInfo showInfo)
	{
		ShowInfo = showInfo;
	}
}
