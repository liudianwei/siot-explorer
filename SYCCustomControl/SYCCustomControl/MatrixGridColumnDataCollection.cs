using System.Collections.Generic;

namespace SYCCustomControl;

public class MatrixGridColumnDataCollection : List<MatrixGridColumnData>
{
	public MatrixGridColumnDataCollection()
	{
	}

	public MatrixGridColumnDataCollection(int capacity)
		: base(capacity)
	{
	}

	public MatrixGridColumnDataCollection(IEnumerable<MatrixGridColumnData> collection)
		: base(collection)
	{
	}
}
