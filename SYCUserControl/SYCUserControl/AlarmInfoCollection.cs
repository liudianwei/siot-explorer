using System.Collections.Generic;

namespace SYCUserControl;

public class AlarmInfoCollection : List<AlarmInfo>
{
	public AlarmInfoCollection()
	{
	}

	public AlarmInfoCollection(int capacity)
		: base(capacity)
	{
	}

	public AlarmInfoCollection(IEnumerable<AlarmInfo> collection)
		: base(collection)
	{
	}
}
