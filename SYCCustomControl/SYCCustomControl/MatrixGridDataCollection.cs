using System.Collections.Generic;

namespace SYCCustomControl;

public class MatrixGridDataCollection : List<MatrixGridData>
{
	public MatrixGridDataCollection()
	{
	}

	public MatrixGridDataCollection(int capacity)
		: base(capacity)
	{
	}

	public MatrixGridDataCollection(IEnumerable<MatrixGridData> collection)
		: base(collection)
	{
	}
}
