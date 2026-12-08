using System;

namespace SCMSExplorer;

public class UpdateTabPages
{
	public string Mark { get; set; }

	public object Value { get; set; }

	public Action<object, int> CallBack { get; set; }
}
