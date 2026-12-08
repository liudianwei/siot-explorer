using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SCMSExplorer.Development.Windows.Animation;

public partial class AuxiliaryItemView : ListBox, IComponentConnector
{
	public AuxiliaryItemView()
	{
		InitializeComponent();
		Unloaded += AuxiliaryItemView_Unloaded;
	}

	private void AuxiliaryItemView_Unloaded(object sender, RoutedEventArgs e)
	{
		if (DataContext is IDisposable)
		{
			((IDisposable)DataContext).Dispose();
		}
	}
}
