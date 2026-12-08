using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class MatrixGridAnimationItem
{
	public string ElementName { get; set; }

	public int Row { get; set; }

	public int Column { get; set; }

	public List<MatrixGridItem> MatrixGridList { get; set; } = new List<MatrixGridItem>();

	public List<MatrixGridDataItem> MatrixGridDatas { get; set; } = new List<MatrixGridDataItem>();

	public bool HasMatrixCellStyle { get; set; }

	public List<MatrixCellStyleAnimationItem> MatrixCellStyles { get; set; } = new List<MatrixCellStyleAnimationItem>();
}
