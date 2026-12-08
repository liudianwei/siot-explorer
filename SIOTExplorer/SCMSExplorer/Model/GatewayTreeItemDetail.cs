using System.Collections.Generic;
using BaseDataBase;
using SCMSExplorer.ItemUserControl;

namespace SCMSExplorer.Model;

public class GatewayTreeItemDetail
{
	public scmsGateway Gateway { get; set; }

	public ViewGatewayNodeViewModel GatewayNode { get; set; }

	public List<scmsTree> TreeList { get; set; }
}
