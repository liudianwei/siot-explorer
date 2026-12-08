using System.Collections.Generic;

namespace SCMSExplorerData;

public class ViewControl
{
	public string Name { get; set; }

	public string ControlType { get; set; }

	public Dictionary<string, string> PropertyList { get; set; }

	public List<ViewControl> ControlList { get; set; }
}
