using System;

namespace SCMSExplorerData;

[Serializable]
public class MatrixGridItem
{
	public string ID { get; set; }

	public bool IsSetMatrix { get; set; }

	public int No { get; set; }

	public string Name { get; set; }

	public string NameType { get; set; }

	public string MatrixGridFormat { get; set; }

	public int MatrixGridIndex { get; set; } = 1;
}
