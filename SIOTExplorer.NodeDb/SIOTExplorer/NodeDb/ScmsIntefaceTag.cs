using System;
using System.ComponentModel.DataAnnotations;
using SYC.Common;

namespace SIOTExplorer.NodeDb;

public class ScmsIntefaceTag : EntityBase
{
	protected override bool AutoDetectStatus => true;

	[Key]
	public Guid Id { get; set; }

	public string Tags { get; set; }

	[Required]
	public Guid IntefaceId { get; set; }
}
