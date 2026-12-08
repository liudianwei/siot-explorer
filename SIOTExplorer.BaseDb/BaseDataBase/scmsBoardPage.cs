using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaseDataBase;

[Table("scmsBoardPage")]
public class scmsBoardPage
{
	[Key]
	public Guid pId { get; set; }

	[Required]
	public int pNO { get; set; }

	[Required]
	public Guid bId { get; set; }

	[Required]
	public string pName { get; set; }

	[Required]
	public bool pIsActive { get; set; }

	[Required]
	public string pTime { get; set; }
}
