using System;

namespace SCMSExplorerData;

[Serializable]
public class ItemSerializable
{
	public string Name { get; set; }

	public byte[] DataByte { get; set; }
}
