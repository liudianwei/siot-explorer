using System.Collections.Generic;

namespace ProtocalManagement;

public class AdvancedParams
{
	public string moduleName { get; set; }

	public List<ProtocalParam> moduleParams { get; set; } = new List<ProtocalParam>();
}
