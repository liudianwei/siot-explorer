using System;

namespace SCMSExplorerData;

[Serializable]
public class MediaItem
{
	public string FileName { get; set; }

	public string FileNameWithoutExtension { get; set; }
}
