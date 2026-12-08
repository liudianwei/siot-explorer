using SYC.Authorization.Model;

namespace SCMSExplorer.Common;

public class CMSLicenseInfoExtend : CMSLicenseInfo
{
	public string PointAuth { get; set; }

	public string DeviceAuth { get; set; }
}
