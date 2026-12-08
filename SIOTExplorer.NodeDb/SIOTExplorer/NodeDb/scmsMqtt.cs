using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsMqtt")]
public class scmsMqtt
{
	[Key]
	public Guid sId { get; set; }

	[Required]
	public string Name { get; set; }

	[Required]
	public string ServerName { get; set; }

	public int Port { get; set; }

	[Required]
	public string Username { get; set; }

	[Required]
	public string Password { get; set; }

	[Required]
	public string ClientId { get; set; }

	[Required]
	public int Qos { get; set; }

	public int PushType { get; set; }

	public int TimingPeriod { get; set; }

	public int ChangingPeriod { get; set; }

	public DateTime AddTime { get; set; }
}
