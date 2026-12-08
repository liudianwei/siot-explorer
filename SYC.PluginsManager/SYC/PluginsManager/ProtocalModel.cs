using System.Collections.Generic;

namespace SYC.PluginsManager;

public class ProtocalModel
{
	public string protocalKey { get; set; }

	public string protocalName { get; set; }

	public string protocalSupportDesc { get; set; }

	public bool protocalScanParam { get; set; }

	public string protocalDeviceType { get; set; }

	public List<ProtocalSuppiler> protocalSuppiler { get; set; }
}
