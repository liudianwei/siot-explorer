using System;

namespace SCMSExplorerData;

[Serializable]
public class InputDataItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public string MaxValue { get; set; }

	public string MinValue { get; set; }

	public string TagID { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }
}
