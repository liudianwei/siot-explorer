using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class ControlGroupItem
{
	public string GroupID { get; set; }

	public List<string> ElementNameList { get; set; }
}
