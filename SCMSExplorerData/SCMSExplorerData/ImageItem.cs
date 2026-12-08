using System;

namespace SCMSExplorerData;

[Serializable]
public class ImageItem
{
	public string FileName { get; set; }

	public byte[] DataByte { get; set; }
}
