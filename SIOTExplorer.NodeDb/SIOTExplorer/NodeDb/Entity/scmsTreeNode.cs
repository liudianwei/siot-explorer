using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb.Entity;

public class scmsTreeNode
{
	[Key]
	public Guid nodeId { get; set; }

	[Required]
	public string nodeName { get; set; }

	[Required]
	public string nodeType { get; set; }

	[Required]
	public Guid nodeFatherId { get; set; }

	[Required]
	public DateTime createTime { get; set; }

	[NotMapped]
	public Guid oldNodeId { get; set; }
}
