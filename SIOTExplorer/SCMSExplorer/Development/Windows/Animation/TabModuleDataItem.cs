using System;

namespace SCMSExplorer.Development.Windows.Animation;

public class TabModuleDataItem
{
	public string ID { get; set; }

	public Guid SCMSModelID { get; set; }

	public Guid SCMSChildMenuID { get; set; }

	public string SCMSChildMenuName { get; set; }

	public Guid ModuleParaId { get; set; }

	public string ParaName { get; set; }

	public string ParaType { get; set; }

	public string ParaEume { get; set; }
}
