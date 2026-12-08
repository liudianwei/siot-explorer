using System;

namespace SCMSExplorerData;

[Serializable]
public class MatrixCellStyleAnimationItem
{
	public string ID { get; set; }

	public bool IsDefault { get; set; }

	public int NO { get; set; }

	public string FillColor { get; set; }

	public string FontColor { get; set; }

	public string Condition { get; set; }

	public string TagName { get; set; }

	public string TagDataType { get; set; }
}
