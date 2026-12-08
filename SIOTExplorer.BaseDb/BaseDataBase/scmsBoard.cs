using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SYC.Common;

namespace BaseDataBase;

[Table("scmsBoard")]
public class scmsBoard
{
	[Key]
	public Guid bId { get; set; }

	[Required]
	public int bNO { get; set; }

	[Required]
	public string bName { get; set; }

	[Required]
	public bool bIsActive { get; set; }

	public SelfAdaptionMode bSelfAdaptionMode { get; set; }
}
