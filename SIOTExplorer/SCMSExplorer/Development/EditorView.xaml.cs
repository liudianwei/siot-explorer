using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Windows.Controls;
using System.Windows.Markup;

namespace SCMSExplorer.Development;

public partial class EditorView : UserControl, IComponentConnector
{
	public EditorView()
	{
		InitializeComponent();
	}
}
