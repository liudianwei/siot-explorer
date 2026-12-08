using System;
using System.ComponentModel.DataAnnotations;

namespace SIOTExplorer.NodeDb.Entity;

public class scmsBasicConfig
{
	[Key]
	public Guid pId { get; set; }

	public string ModuleName { get; set; }
}
