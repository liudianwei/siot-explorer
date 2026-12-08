using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class MatrixGridSetAnimationItem
{
	public string ElementName { get; set; }

	public int MatrixGridSetAmount { get; set; }

	public int Row { get; set; }

	public int Column { get; set; }

	public string MatrixGridElementName { get; set; }

	public int MatrixGridType { get; set; }

	public MatrixGridItem MatrixGrid { get; set; }

	public List<MatrixGridDataItem> MatrixGridDatas { get; set; } = new List<MatrixGridDataItem>();
}
