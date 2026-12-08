using System;

namespace SCMSExplorerData;

[Serializable]
public class CommonButtonGroupItem
{
	public string GroupID { get; set; }

	public string ElementName { get; set; }

	public bool HasText { get; set; }

	public string WindowText { get; set; }
}
