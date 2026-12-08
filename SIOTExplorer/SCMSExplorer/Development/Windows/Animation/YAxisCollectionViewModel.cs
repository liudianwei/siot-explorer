using System.Windows.Media;
using Chart.Model;
using Chart.Model.Identity;
using Prism.Commands;
using SYC.PopUpControls;

namespace SCMSExplorer.Development.Windows.Animation;

public class YAxisCollectionViewModel : NotifyableObject
{
	public ChartYAxisCollection YAxises { get; }

	public DelegateCommand<ChartYAxis> CloseCommand { get; }

	public DelegateCommand<ChartYAxis> SelectColorCommand { get; }

	public YAxisCollectionViewModel(ChartYAxisCollection yaxises)
	{
		YAxises = yaxises;
		CloseCommand = new DelegateCommand<ChartYAxis>(Close);
		SelectColorCommand = new DelegateCommand<ChartYAxis>(SelectColor);
	}

	private void SelectColor(ChartYAxis axis)
	{
		ColorPicker.GetSolidColorBrush(new SolidColorBrush(axis.Color), (SolidColorBrush b) =>
		{
			axis.Color = b.Color;
		});
	}

	private void Close(ChartYAxis axis)
	{
		YAxises.Remove(axis);
	}
}
