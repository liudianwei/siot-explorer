using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SCMSDataBase;

[Table("SCMSChartSetting")]
public class SCMSChartSetting
{
	[Key]
	public Guid ID { get; set; }

	[Required]
	public string ChartTitle { get; set; }

	[Required]
	public string ChartFontFamily { get; set; }

	[Required]
	public string ChartForeground { get; set; }

	public long ChartFontSize { get; set; }

	[Required]
	public bool ChartFontIsB { get; set; }

	[Required]
	public bool ChartFontIsI { get; set; }

	[Required]
	public string ChartBackground { get; set; }

	[Required]
	public string CursorColor { get; set; }

	[Required]
	public string LineColor { get; set; }

	[Required]
	public string XFontFamily { get; set; }

	[Required]
	public string XForeground { get; set; }

	public long XFontSize { get; set; }

	[Required]
	public bool XFontIsB { get; set; }

	[Required]
	public bool XFontIsI { get; set; }

	[Required]
	public string YFontFamily { get; set; }

	[Required]
	public string YForeground { get; set; }

	public long YFontSize { get; set; }

	[Required]
	public bool YFontIsB { get; set; }

	[Required]
	public bool YFontIsI { get; set; }

	[Required]
	public bool Max { get; set; }

	[Required]
	public bool Min { get; set; }

	[Required]
	public bool Mean { get; set; }

	[Required]
	public bool CursorValue { get; set; }
}
