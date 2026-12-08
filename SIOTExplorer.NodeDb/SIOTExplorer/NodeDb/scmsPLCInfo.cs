using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SIOTExplorer.NodeDb;

[Table("scmsPLCInfo")]
public class scmsPLCInfo
{
	[Key]
	public Guid iId { get; set; }

	[Required]
	public Guid pId { get; set; }

	[Required]
	public string pParam { get; set; }

	[Required]
	public string pParamValue { get; set; }

	[Required]
	public short pParamSort { get; set; }

	[Required]
	public string pParamChinese { get; set; }
}
