using System;

namespace SCMSExplorerData;

[Serializable]
public class DataAnimationItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public string IntegerCount { get; set; }

	public string DecimalCount { get; set; }

	public string TagID { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }

	public bool HasColorEffect { get; set; }

	public bool IsDoubleClickShowLine { get; set; }
}
