using System;

namespace SCMSExplorer.Pages.Puppages;

public class RemarkAttribute : Attribute
{
	public string Remark { get; set; }

	public RemarkAttribute(string remark)
	{
		Remark = remark;
	}
}
