using System;
using System.Collections.Generic;

namespace SCMSExplorer.Pages.Puppages;

public class ABMicroTcpAddressObject
{
	public Func<ABMicroTcpAddressObject, bool> FuncValidate;

	public string FileTypeName { get; set; }

	public string FileTypeID { get; set; }

	public string FileNo { get; set; }

	public bool IsEnableFileNo { get; set; } = true;

	public string CPUNotch { get; set; }

	public bool IsShowCPUNotch { get; set; }

	public string ElementNo { get; set; }

	public bool IsShowElementNo { get; set; } = true;

	public string Bit { get; set; }

	public bool IsShowBit { get; set; }

	public List<string> StateBits { get; set; }

	public bool IsShowStateBits { get; set; }

	public List<string> ChildElementNos { get; set; }

	public bool IsShowChildElementNos { get; set; }

	public string ChildElementNo { get; set; }

	public string Length { get; set; }

	public bool IsShowLength { get; set; }

	public string ErrorMsg { get; set; }

	public bool Validate()
	{
		return FuncValidate(this);
	}
}
