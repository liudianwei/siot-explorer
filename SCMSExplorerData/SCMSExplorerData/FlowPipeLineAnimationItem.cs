using System;

namespace SCMSExplorerData;

[Serializable]
public class FlowPipeLineAnimationItem
{
	public string ID { get; set; }

	public int NO { get; set; }

	public bool IsDefault { get; set; }

	public string Color { get; set; }

	public string Condition { get; set; }

	public string Compare { get; set; }
}
