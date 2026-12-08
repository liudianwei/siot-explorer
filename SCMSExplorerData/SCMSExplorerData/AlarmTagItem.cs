using System;

namespace SCMSExplorerData;

[Serializable]
public class AlarmTagItem
{
	public string GroupID { get; set; }

	public string TagID { get; set; }

	public string TagName { get; set; }
}
