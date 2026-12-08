using System;

namespace SCMSExplorerData;

[Serializable]
public class TextAnimationItem
{
	public string ID { get; set; }

	public int NO { get; set; }

	public string ElementName { get; set; }

	public bool IsDefault { get; set; }

	public int StrokeType { get; set; }

	public int ColorType { get; set; }

	public string ForegroundColor { get; set; }

	public string BackgroundColor { get; set; }

	public string BorderColor { get; set; }

	public string Text { get; set; }

	public string Condition { get; set; }

	public string Compare { get; set; }

	public string TagID { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }
}
