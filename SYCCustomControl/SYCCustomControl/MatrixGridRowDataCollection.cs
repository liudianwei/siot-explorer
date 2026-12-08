using System.Collections.Generic;

namespace SYCCustomControl;

public class MatrixGridRowDataCollection : List<MatrixGridRowData>
{
	public MatrixGridRowDataCollection()
	{
	}

	public MatrixGridRowDataCollection(int capacity)
		: base(capacity)
	{
	}

	public MatrixGridRowDataCollection(IEnumerable<MatrixGridRowData> collection)
		: base(collection)
	{
	}
}
