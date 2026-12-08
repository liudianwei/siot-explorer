using System.Collections.Generic;
using System.Dynamic;

namespace ProtocalManagement;

public class SiteParams
{
	public int maxCount { get; set; }

	public string rule { get; set; }

	public string ruleErrorMessage { get; set; }

	public List<ExpandoObject> innerVariables { get; set; }
}
