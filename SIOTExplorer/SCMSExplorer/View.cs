using System;
using System.Windows.Controls;

namespace SCMSExplorer;

public class View
{
	public string ID { get; set; }

	public string Name { get; set; }

	public Canvas Canvas { get; set; }

	public DateTime UpdateTime { get; set; } = DateTime.Now;

	public bool IsNewView { get; set; }
}
