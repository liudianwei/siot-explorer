using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using Chart.Model;
using Chart.Model.Datas.Filters;
using SCMSExplorerData.ControlEntities;
using SYC.CustomMessageBox;
using Stylet;

namespace SCMSExplorer.Development.Windows;

public class AssociateNumericalConditionViewModel : AutoScreen
{
	public DataGrid dataGrid;

	private IWindowManager WindowManager;

	private IViewManager ViewManager;

	public string Title
	{
		get;
		[CompilerGenerated]
		set
		{
			if (!string.Equals(field, value, StringComparison.Ordinal))
			{
				field = value;
				OnPropertyChanged("Title");
			}
		}
	}

	public ObservableCollection<NumericalComparerItem> DataItems { get; }

	public NumericalComparerTypes[] SelectedComparerTypes => (from d in DataItems
		where d.IsChecked
		select d.Value.Value).ToArray();

	public AssociateNumericalConditionViewModel(IWindowManager WindowManager, IViewManager ViewManager, NumericalComparerTypes[] selectedTypes)
	{
		this.WindowManager = WindowManager;
		this.ViewManager = ViewManager;
		DataItems = new ObservableCollection<NumericalComparerItem>(KnowTypes.KnowNumericalComparerTypes.Select((DescribableValue<NumericalComparerTypes> c) => new NumericalComparerItem(c)));
		if (selectedTypes == null)
		{
			return;
		}
		foreach (NumericalComparerTypes item in selectedTypes)
		{
			NumericalComparerItem numericalComparerItem = DataItems.FirstOrDefault((NumericalComparerItem d) => (NumericalComparerTypes)d.Value == item);
			if (numericalComparerItem != null)
			{
				numericalComparerItem.IsChecked = true;
			}
		}
	}

	public void DataGrid_Loaded(object sender, RoutedEventArgs e)
	{
		dataGrid = sender as DataGrid;
	}

	public void Save()
	{
		if (!DataItems.Any((NumericalComparerItem d) => d.IsChecked))
		{
			SYCMessageBox.Show("请选择至少一项！");
		}
		else
		{
			RequestClose(true);
		}
	}
}
