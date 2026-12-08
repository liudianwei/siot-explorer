using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SCMSExplorer.ItemUserControl;

public partial class ViewGatewayNodeView : UserControl, IComponentConnector
{
	public ViewGatewayNodeView()
	{
		InitializeComponent();
	}

	private void ImageButton_Click(object sender, EventArgs e)
	{
		ContextMenu contextMenu = (sender as FrameworkElement).ContextMenu;
		contextMenu.PlacementTarget = sender as FrameworkElement;
		contextMenu.IsOpen = false;
		contextMenu.IsOpen = true;
	}
}
