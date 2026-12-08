using System;

namespace SCMSExplorerData;

[Serializable]
public class TabModuleButtonItem
{
	public string TabModuleButtonID { get; set; }

	public string ElementName { get; set; }

	public string SCMSChildMenuID { get; set; }

	public string SCMSChildMenuKey { get; set; }

	public string SCMSChildMenuName { get; set; }

	public string SCMSModelID { get; set; }
}
