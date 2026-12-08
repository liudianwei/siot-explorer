using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Chart.Model;
using Chart.Model.Identity.Filter;

namespace SCMSExplorer.Development.Windows.Animation;

public partial class StatisticDisplaySettingView : UserControl, IComponentConnector
{
	public StatisticDisplaySettingViewModel ViewModel { get; }

	public StatisticDisplaySettingView(StatisticsData data, IEnumerable<DescribableValue<ShiftsTypes>> shifts = null, IEnumerable<DescribableValue<ValueMethods>> valueMethods = null)
	{
		DataContext = (ViewModel = new StatisticDisplaySettingViewModel(data, shifts, valueMethods));
		InitializeComponent();
		Loaded += StatisticDisplaySettingView_Loaded;
	}

	private void StatisticDisplaySettingView_Loaded(object sender, RoutedEventArgs e)
	{
		ViewModel.ComboBox = ShiftCbx;
		ShiftCbx.SelectionChanged += ViewModel.ComboBox_SelectionChanged;
	}
}
