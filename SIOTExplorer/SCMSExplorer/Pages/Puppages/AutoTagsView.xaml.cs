using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows;
using System.Windows.Markup;

namespace SCMSExplorer.Pages.Puppages;

public partial class AutoTagsView : Window, IComponentConnector
{
	public AutoTagsView()
	{
		InitializeComponent();
	}

	private void Button_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}
}
