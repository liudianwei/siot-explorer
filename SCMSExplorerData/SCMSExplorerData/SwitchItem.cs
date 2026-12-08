using System;

namespace SCMSExplorerData;

[Serializable]
public class SwitchItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public string TagID { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }

	public string OnText { get; set; }

	public string OffText { get; set; }

	public string OnColor { get; set; }

	public string OffColor { get; set; }

	public double CornerRadius { get; set; }

	public int ModeType { get; set; }

	public int FormType { get; set; }

	public int ColorType { get; set; }
}
