using System;
using System.Text;
using SuperDog;

namespace SYC.EncryptedDogHelper;

public class EncryptedDog
{
	private const int FeatureID = 19110;

	private const int FileId = 19110;

	private const string DefaultScope = "<dogscope />";

	private const string VendorCode = "qHUAfdz0MapNv4qgw24psrzcUTNPdjwYveN0v1pFm3QMlQjcCHVfBRu8ILSp7ZUfIyEqgFjfDZmlgOD/ZwDGrQgw1w6neTYra/TBq7dyOxLaOJ9FUXkEpyFlbJs4zfpqgoocSdkkgNXp9Ebhk4Li+R7It5XwgiAXFG09JH9uIU77waRUzHQMGrmSiLrpyMZLyI0HmsYZIGDwa44PU014Cfom2PZv4xKG8HV37xQahVpDPwfgmZcv+IYrQu/ALmWstsTCbhkbgqUISvXmRNjnICQXn97crcATCeb7FpHkciGLwgcFLF+Sq8ye1+hGM9r4jSN34EinYK25GVmzGCenGv7tU9nr4+QfuAKDGQ807PCHGlQRCeUNvawuqUEZ6kQYIZpsD8RlZPb3FqYgn34rLV0B8fBFFh11i7l/L8sEO0KylDAIkyZj07QvrXN0BaiVfj+E3Ttlzhuq91hAQ64vATf0L0RkHxWbU8FhILdQgptMF3wY6MNOnLIkNRXKlk4DDF+jj+y+53RQHsS6BUOG2+yeGcKLRv2rZ8vlMNABMdl9imxETkB5oohS85wk2FrjV4opAkh+kh/6spCxaoqCFLb/vKSnFVdhjI3DPaiaEiyuLvJInnoFRnR1BYCokfSU0woh+v+GGcdhCBziC0kzl57raqwu9AG8cp2BF61rkbwctuHIYZzTzgSShTOOxV86TddB97huyMCBaFndywhykT4LfWzpMidjnRsH8PDCDEl5eR56I7MuhVO2FytsF2E/CwygRDbuuRRlmhdBwe9hnQRMWUirTShpiGBhRmozErdK1iYjPlPjbeZ/tQjoEP8eaE7B2mZIpnIgSq7rjGC88Z6UDBj/nXftQiQlYp6VTh21dnfDeNJqtyKKucjyXtk+84gz164hdbW1tpkx1Y48uyOR+dptIzitlv3qFtLkAS0I2XW7x4lqqPXNGqGqbwagpr4pI9lz5LxzGio7uqW89A==";

	public static bool CheckEncryptedDogStatus()
	{
		string edInfo = null;
		return CheckEncryptedDogStatus(ref edInfo);
	}

	public static bool CheckEncryptedDogStatus(ref string argInfo)
	{
		using Dog dog = new Dog(new DogFeature(DogFeature.FromFeature(19110).Feature));
		DogStatus status = dog.Login("qHUAfdz0MapNv4qgw24psrzcUTNPdjwYveN0v1pFm3QMlQjcCHVfBRu8ILSp7ZUfIyEqgFjfDZmlgOD/ZwDGrQgw1w6neTYra/TBq7dyOxLaOJ9FUXkEpyFlbJs4zfpqgoocSdkkgNXp9Ebhk4Li+R7It5XwgiAXFG09JH9uIU77waRUzHQMGrmSiLrpyMZLyI0HmsYZIGDwa44PU014Cfom2PZv4xKG8HV37xQahVpDPwfgmZcv+IYrQu/ALmWstsTCbhkbgqUISvXmRNjnICQXn97crcATCeb7FpHkciGLwgcFLF+Sq8ye1+hGM9r4jSN34EinYK25GVmzGCenGv7tU9nr4+QfuAKDGQ807PCHGlQRCeUNvawuqUEZ6kQYIZpsD8RlZPb3FqYgn34rLV0B8fBFFh11i7l/L8sEO0KylDAIkyZj07QvrXN0BaiVfj+E3Ttlzhuq91hAQ64vATf0L0RkHxWbU8FhILdQgptMF3wY6MNOnLIkNRXKlk4DDF+jj+y+53RQHsS6BUOG2+yeGcKLRv2rZ8vlMNABMdl9imxETkB5oohS85wk2FrjV4opAkh+kh/6spCxaoqCFLb/vKSnFVdhjI3DPaiaEiyuLvJInnoFRnR1BYCokfSU0woh+v+GGcdhCBziC0kzl57raqwu9AG8cp2BF61rkbwctuHIYZzTzgSShTOOxV86TddB97huyMCBaFndywhykT4LfWzpMidjnRsH8PDCDEl5eR56I7MuhVO2FytsF2E/CwygRDbuuRRlmhdBwe9hnQRMWUirTShpiGBhRmozErdK1iYjPlPjbeZ/tQjoEP8eaE7B2mZIpnIgSq7rjGC88Z6UDBj/nXftQiQlYp6VTh21dnfDeNJqtyKKucjyXtk+84gz164hdbW1tpkx1Y48uyOR+dptIzitlv3qFtLkAS0I2XW7x4lqqPXNGqGqbwagpr4pI9lz5LxzGio7uqW89A==", "<dogscope />");
		if (status == DogStatus.StatusOk)
		{
			return true;
		}
		argInfo = status.ToString();
		return false;
	}

	public static string GetEncryptedDogAuthorizationValue()
	{
		using Dog dog = new Dog(new DogFeature(DogFeature.FromFeature(19110).Feature));
		string result = null;
		if (dog.Login("qHUAfdz0MapNv4qgw24psrzcUTNPdjwYveN0v1pFm3QMlQjcCHVfBRu8ILSp7ZUfIyEqgFjfDZmlgOD/ZwDGrQgw1w6neTYra/TBq7dyOxLaOJ9FUXkEpyFlbJs4zfpqgoocSdkkgNXp9Ebhk4Li+R7It5XwgiAXFG09JH9uIU77waRUzHQMGrmSiLrpyMZLyI0HmsYZIGDwa44PU014Cfom2PZv4xKG8HV37xQahVpDPwfgmZcv+IYrQu/ALmWstsTCbhkbgqUISvXmRNjnICQXn97crcATCeb7FpHkciGLwgcFLF+Sq8ye1+hGM9r4jSN34EinYK25GVmzGCenGv7tU9nr4+QfuAKDGQ807PCHGlQRCeUNvawuqUEZ6kQYIZpsD8RlZPb3FqYgn34rLV0B8fBFFh11i7l/L8sEO0KylDAIkyZj07QvrXN0BaiVfj+E3Ttlzhuq91hAQ64vATf0L0RkHxWbU8FhILdQgptMF3wY6MNOnLIkNRXKlk4DDF+jj+y+53RQHsS6BUOG2+yeGcKLRv2rZ8vlMNABMdl9imxETkB5oohS85wk2FrjV4opAkh+kh/6spCxaoqCFLb/vKSnFVdhjI3DPaiaEiyuLvJInnoFRnR1BYCokfSU0woh+v+GGcdhCBziC0kzl57raqwu9AG8cp2BF61rkbwctuHIYZzTzgSShTOOxV86TddB97huyMCBaFndywhykT4LfWzpMidjnRsH8PDCDEl5eR56I7MuhVO2FytsF2E/CwygRDbuuRRlmhdBwe9hnQRMWUirTShpiGBhRmozErdK1iYjPlPjbeZ/tQjoEP8eaE7B2mZIpnIgSq7rjGC88Z6UDBj/nXftQiQlYp6VTh21dnfDeNJqtyKKucjyXtk+84gz164hdbW1tpkx1Y48uyOR+dptIzitlv3qFtLkAS0I2XW7x4lqqPXNGqGqbwagpr4pI9lz5LxzGio7uqW89A==", "<dogscope />") == DogStatus.StatusOk)
		{
			DogFile file = dog.GetFile(19110);
			if (!file.IsLoggedIn())
			{
				return result;
			}
			int size = 0;
			if (file.FileSize(ref size) != DogStatus.StatusOk)
			{
				return result;
			}
			if (size > 0)
			{
				byte[] bytes = new byte[size];
				if (file.Read(bytes, 0, bytes.Length) != DogStatus.StatusOk)
				{
					return result;
				}
				result = Encoding.UTF8.GetString(bytes);
			}
		}
		return result;
	}

	public static ulong GetAuthorizationValue()
	{
		string data = GetEncryptedDogAuthorizationValue();
		if (!string.IsNullOrEmpty(data))
		{
			ulong result = 0uL;
			ulong.TryParse(data, out result);
			return result;
		}
		return 18446744073709551612uL;
	}

	public static string GetAuthorizationValues()
	{
		return GetEncryptedDogAuthorizationValue();
	}

	public static bool GetEncryptedDogTime(ref DateTime argDt, ref string argInfo)
	{
		using Dog dog = new Dog(new DogFeature(DogFeature.FromFeature(19110).Feature));
		if (dog != null)
		{
			DateTime time = DateTime.Now;
			DogStatus status = dog.GetTime(ref time);
			if (status == DogStatus.StatusOk)
			{
				argDt = time;
				return true;
			}
			argInfo = status.ToString();
		}
		return false;
	}
}
