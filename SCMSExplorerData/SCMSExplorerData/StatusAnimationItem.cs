using System;

namespace SCMSExplorerData;

[Serializable]
public class StatusAnimationItem
{
	public string ID { get; set; }

	public int NO { get; set; }

	public string ElementName { get; set; }

	public bool IsDefault { get; set; }

	public int ColorType { get; set; }

	public string Color { get; set; }

	public string Condition { get; set; }

	public string Compare { get; set; }

	public bool IsTwinkle { get; set; }

	public string TagID { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }
}
