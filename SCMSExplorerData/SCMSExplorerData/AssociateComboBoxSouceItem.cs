using System;
using System.Collections.Generic;

namespace SCMSExplorerData;

[Serializable]
public class AssociateComboBoxSouceItem
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public int No { get; set; }

	public string SpcialName { get; set; }

	public bool HasSpcialName => !string.IsNullOrEmpty(SpcialName);

	public List<AssociateComboBoxSouceItem> Childern { get; set; }
}
