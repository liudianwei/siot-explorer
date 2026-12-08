using SYC.Authorization.Model;

namespace SYC.EncryptedSoftHelper;

public class CMSLicenseInfoExtend : CMSLicenseInfo
{
	public string PointAuth { get; set; }

	public string DeviceAuth { get; set; }
}
