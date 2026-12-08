using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsopcuaservervariable")]
public class ScmsOpcuaServerVariable
{
	[Key]
	public string vName { get; set; }

	public int vReadEnable { get; set; }

	public int vWriteEnable { get; set; }
}
