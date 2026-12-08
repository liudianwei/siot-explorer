using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class TDLight
{
	public string ID { get; set; }

	public string LTDID { get; set; }

	public List<StatusAnimationItem> VariablelList { get; set; } = new List<StatusAnimationItem>();

	public StatusAnimationItem DefaultColorItem { get; set; }
}
