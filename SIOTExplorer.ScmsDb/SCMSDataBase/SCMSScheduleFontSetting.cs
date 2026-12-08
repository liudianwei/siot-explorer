using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSScheduleFontSetting")]
public class SCMSScheduleFontSetting
{
	[Key]
	public Guid sId { get; set; }

	public bool IsBigSelect { get; set; }

	public bool IsMediumSelect { get; set; }

	public bool IsSmallSelect { get; set; }

	public string FontColor { get; set; }
}
