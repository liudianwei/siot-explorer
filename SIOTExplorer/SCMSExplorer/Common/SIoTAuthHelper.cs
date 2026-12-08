using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using SYC.AuthManager;
using SYC.Authorization;

namespace SCMSExplorer.Common;

internal class SIoTAuthHelper
{
	private const string CMS_PUBLIC_KEY = "<RSAKeyValue><Modulus>38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	private const string SIOT_PUBLIC_KEY = "<RSAKeyValue><Modulus>zSLGpqX49FiU8XEp8Bwyilgid0vVJFN/RNCUVb1//OxOl2TReK2+GpEAL9WX1pH9LP7ItF5O0clMuIQkroNOr+m6bsLWNEewVhanrX1ANZQq27CjUMVg4ttW/aTsNyFtKP5xxlx+ycFucZQmPWkxVw7UUHmnVXwMHlPJ2JFHjBX/ubjOr4wwMg0ndeqZxtKCM/ecTnCt/XW2PCJt+fpKQti/xjSn01Q1iyjOIPrIqjzSpPJ9K/n1W+jQv18tgXiZTIsjb0K407ywsRrtvvhYx+8ih5kqTHsS8ELHL8bJGsZi8VyXWc33sejzn5Q4fSRbEMxBYMqW3UbAYY9qb/HvHQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";

	public static CMSLicenseInfoExtend GetAuthInfoFromLicense(string licensePath)
	{
		return JsonConvert.DeserializeObject<CMSLicenseInfoExtend>(License.Verify(File.ReadAllText(licensePath, Encoding.UTF8), "<RSAKeyValue><Modulus>38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>"));
	}

	public static string GetSNFromLicense(string licensePath)
	{
		return JsonConvert.DeserializeObject<CMSLicenseInfoExtend>(License.Verify(File.ReadAllText(licensePath, Encoding.UTF8), "<RSAKeyValue><Modulus>38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>"))?.SerialNumber;
	}

	public static long GetPointsFromValue(ulong authValue)
	{
		if (authValue < 0)
		{
			return 0L;
		}
		ulong num = authValue & 7;
		if (num <= 5)
		{
			switch ((uint)num)
			{
			case 0u:
				return 512L;
			case 1u:
				return 1024L;
			case 2u:
				return 3000L;
			case 3u:
				return 8000L;
			case 4u:
				return 0L;
			case 5u:
			{
				if (long.TryParse(Auth.AuthorizationPoint, out var result))
				{
					return result;
				}
				return 0L;
			}
			}
		}
		return 0L;
	}

	public static string GetSiotLicense(CMSLicenseInfoExtend sourceInfo)
	{
		long num = sourceInfo.ModuleAuth & 7;
		ulong moduleAuth = (ulong)(-8 + num);
		return EncryptLicense(JsonConvert.SerializeObject(new
		{
			serialNumber = sourceInfo.SerialNumber,
			manufacturer = sourceInfo.Manufacturer,
			isPermanent = sourceInfo.IsPermanent,
			expiredTime = sourceInfo.ExpiredTime.ToString("yyyyMMdd235959"),
			moduleAuth = moduleAuth
		}));
	}

	public static string GetSiotTrialLicense(string sn, int trialTime)
	{
		return EncryptLicense(JsonConvert.SerializeObject(new
		{
			serialNumber = sn,
			manufacturer = "Trial",
			isPermanent = false,
			expiredTime = DateTime.Now.AddHours(trialTime).ToString("yyyyMMddHHmmss"),
			moduleAuth = 18446744073709551612uL
		}));
	}

	private static string EncryptLicense(string source)
	{
		RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider();
		rSACryptoServiceProvider.FromXmlString("<RSAKeyValue><Modulus>zSLGpqX49FiU8XEp8Bwyilgid0vVJFN/RNCUVb1//OxOl2TReK2+GpEAL9WX1pH9LP7ItF5O0clMuIQkroNOr+m6bsLWNEewVhanrX1ANZQq27CjUMVg4ttW/aTsNyFtKP5xxlx+ycFucZQmPWkxVw7UUHmnVXwMHlPJ2JFHjBX/ubjOr4wwMg0ndeqZxtKCM/ecTnCt/XW2PCJt+fpKQti/xjSn01Q1iyjOIPrIqjzSpPJ9K/n1W+jQv18tgXiZTIsjb0K407ywsRrtvvhYx+8ih5kqTHsS8ELHL8bJGsZi8VyXWc33sejzn5Q4fSRbEMxBYMqW3UbAYY9qb/HvHQ==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>");
		return Convert.ToBase64String(rSACryptoServiceProvider.Encrypt(Encoding.UTF8.GetBytes(source), fOAEP: false));
	}
}
