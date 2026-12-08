using System;

namespace SCMSExplorerData;

[Serializable]
public class MatrixGridDataItem
{
	public string ID { get; set; }

	public int Row { get; set; }

	public int Column { get; set; }

	public int CellType { get; set; }

	public string TagName { get; set; }
}
