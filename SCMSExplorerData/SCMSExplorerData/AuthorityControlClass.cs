using System;

namespace SCMSExplorerData;

[Serializable]
public class AuthorityControlClass
{
	public Guid AuthorityID { get; set; }

	public string ElementName { get; set; }

	public bool IsAuthorityControl { get; set; }
}
