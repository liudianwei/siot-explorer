using System;

namespace SCMSExplorerData;

[Serializable]
public class ViewItem
{
	public string ID { get; set; }

	public string Name { get; set; }

	public int ElementCount { get; set; }

	public byte[] DataByte { get; set; }
}
