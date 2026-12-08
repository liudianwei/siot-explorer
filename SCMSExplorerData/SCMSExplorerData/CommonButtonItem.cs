using System;

namespace SCMSExplorerData;

[Serializable]
public class CommonButtonItem
{
	public string ID { get; set; }

	public string GroupID { get; set; }

	public string TagID { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }

	public string TagValue { get; set; }
}
