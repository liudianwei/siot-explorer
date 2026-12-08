using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsCloudDevice")]
public class scmsCloudDevice
{
	[Key]
	public Guid dId { get; set; }

	[Required]
	public Guid sId { get; set; }

	public string Name { get; set; }

	[Required]
	public string ServerName { get; set; }

	public int Port { get; set; }

	[Required]
	public string CloudDeviceId { get; set; }

	[Required]
	public string OriginalSecret { get; set; }

	public int PushType { get; set; }

	public int TimingPeriod { get; set; }

	public int ChangingPeriod { get; set; }
}
