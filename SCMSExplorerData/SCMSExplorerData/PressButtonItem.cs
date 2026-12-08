using System;

namespace SCMSExplorerData;

[Serializable]
public class PressButtonItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public int ControlType { get; set; }

	public string TagID { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }
}
