using System;
using System.ComponentModel.DataAnnotations;

namespace SIOTExplorer.NodeDb.Entity;

public class scmsBasicConfigInfo
{
	public Guid pId { get; set; }

	[Key]
	public Guid iId { get; set; }

	public string Key { get; set; }

	public string Value { get; set; }
}
