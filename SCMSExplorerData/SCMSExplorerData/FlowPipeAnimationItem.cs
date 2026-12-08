using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class FlowPipeAnimationItem
{
	public string ElementName { get; set; }

	public string LineTagName { get; set; }

	public string LineTagDataType { get; set; }

	public List<FlowPipeLineAnimationItem> FlowPipeLineAnimationList { get; set; } = new List<FlowPipeLineAnimationItem>();

	public string SpeedTagName { get; set; }

	public string SpeedTagDataType { get; set; }
}
