using System;

namespace SCMSExplorerData;

[Serializable]
public class KeyboardControl
{
	public string ElementName { get; set; }

	public bool IsPopupKeyboard { get; set; }
}
