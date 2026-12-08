using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;

namespace SCMSExplorer.Pages.Puppages;

public partial class ConditionSettingView : Window, IComponentConnector, IStyleConnector
{
	public ConditionSettingView()
	{
		InitializeComponent();
	}

	public void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		MouseWheelEventArgs e2 = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta);
		e2.RoutedEvent = UIElement.MouseWheelEvent;
		e2.Source = sender;
		sv.RaiseEvent(e2);
	}

	private void VariableDataGridRow_PreviewMouseDown(object sender, MouseButtonEventArgs e)
	{
		if (sender is DataGridRow { DataContext: VariableDataItem dataContext } && DataContext is ConditionSettingViewModel { SelectedVariableDataItem: var selectedVariableDataItem } conditionSettingViewModel && selectedVariableDataItem?.VariableName == dataContext.VariableName)
		{
			conditionSettingViewModel.SelectVariable();
		}
	}
}
