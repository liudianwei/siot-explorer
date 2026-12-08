using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsRemote")]
public class scmsRemote
{
	[Key]
	public string NodeId { get; set; }

	[Required]
	public string Server { get; set; }

	public string NodeName { get; set; }

	[Required]
	public string VerifCode { get; set; }

	public bool UseEncry { get; set; }

	public bool UseCompress { get; set; }

	public bool IsEnabled { get; set; }

	public string Adapter { get; set; }
}
