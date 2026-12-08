using System;

namespace SCMSExplorerData;

[Serializable]
public class PopupButtonItem
{
	public string ID { get; set; }

	public string ElementName { get; set; }

	public string viewtitle { get; set; }

	public string viewpositionX { get; set; }

	public string viewpositionY { get; set; }

	public string viewWidth { get; set; }

	public string viewHeight { get; set; }

	public string viewName { get; set; }

	public bool viewcenter { get; set; }
}
