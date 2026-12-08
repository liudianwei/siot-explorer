using System.Windows.Media;

namespace SYCCustomControl;

public class MatrixGridSet : MatrixGrid
{
	public MatrixGridSet()
	{
		CellFill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FBD7C8"));
	}

	public override void SetDefaultMatrixGridDatas(int argRow = 1, int argColumn = 7)
	{
		CanRefreshMatrixGrid = false;
		TotalRow = argRow;
		RowGroupAmount = 1;
		RefreshMatrixGridRowDatas();
		TotalColumn = argColumn;
		ColumnGroupAmount = 1;
		RefreshMatrixGridColumnDatas();
		int rowAmount = RowGroupAmount + 1;
		int columnAmount = ColumnGroupAmount + 1;
		MatrixGridDataCollection list = new MatrixGridDataCollection();
		for (int i = 0; i < argRow; i++)
		{
			for (int j = 0; j < argColumn; j++)
			{
				if ((i + 1) % rowAmount != 0 && (j + 1) % columnAmount != 0)
				{
					list.Add(new MatrixGridData
					{
						Row = i,
						Column = j,
						CellType = CellType.MatrixGridText,
						FillColor = "#FBD7C8",
						FontColor = "#333333"
					});
				}
			}
		}
		MatrixGridDatas = list;
		CanRefreshMatrixGrid = true;
		RefreshMatrixGrid();
	}
}
