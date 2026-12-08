using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb.Entity;

[Table("scmsExpressionPeriod")]
public class scmsExpressionPeriod
{
	[Key]
	public Guid eId { get; set; }

	public int ePeriod { get; set; }
}
