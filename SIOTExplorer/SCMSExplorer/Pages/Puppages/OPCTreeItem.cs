using System;
using System.Collections.ObjectModel;

namespace SCMSExplorer.Pages.Puppages;

public class OPCTreeItem
{
	public Guid ID { get; set; }

	public string Name { get; set; }

	public ObservableCollection<OPCTreeItem> Children { get; set; }
}
