using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsCloud")]
public class scmsCloud
{
	[Key]
	public Guid sId { get; set; }

	[Required]
	public string ServerName { get; set; }

	public int Port { get; set; }
}
