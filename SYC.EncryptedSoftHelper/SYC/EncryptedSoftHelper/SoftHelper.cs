using System;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Microsoft.Win32;
using Newtonsoft.Json;
using SYC.Authorization;
using SYC.LogToFile;

namespace SYC.EncryptedSoftHelper;

public class SoftHelper
{
	private static bool loadRunAuth;

	private static DateTime _lastCheckTime;

	private static string _randomNumber;

	private static bool _hasExpiredTime;

	private static DateTime _expiredTime;

	private static bool _hasAuth;

	private static string _manufacturer;

	private static string _serialNumber;

	private static long _authorizationValue;

	private static string _authorizationPoint;

	private static readonly string _rsaPublicKey;

	private static readonly string _filePath;

	private static readonly string _infoFileName;

	private static readonly string _authFileName;

	private static string _aesKey;

	private static string _aesIVStr;

	public static bool HasExpiredTime => _hasExpiredTime;

	public static DateTime ExpiredTime => _expiredTime;

	public static bool HasAuth => _hasAuth;

	public static string Manufacturer => _manufacturer;

	public static string SerialNumber => _serialNumber;

	public static long AuthorizationValue => _authorizationValue;

	public static string AuthorizationPoint => _authorizationPoint;

	static SoftHelper()
	{
		loadRunAuth = false;
		_hasExpiredTime = false;
		_expiredTime = DateTime.Now;
		_hasAuth = false;
		_manufacturer = string.Empty;
		_rsaPublicKey = "<RSAKeyValue><Modulus>38APfvZbsegYoPS+zmNwNIUM5CbTOFk9Us8EMUE03CgKj6D+7JtLyahEUdGQJAtMYYERmo6QcwKkQo/EgZSwA3+vmisz9cAECEQjUOVCekNAqnikMc299A8TUolGZlpFEq/IjjpAyOzC7EfSGPSJdTGrfCm6i0xEjgWmtGi2zU6Bxi5bH8AGOF+OqK3FIyEYgMyW9NAh+UzIFSxA4gAb8LRNinYxCt7sETq/sG8+doZ8CGcaw4t8MsTjr4y3PUM1IuB3GpERfERd+h6tRhOTlAZ4pqzO9g/7XQlIKyXy0nfGQwxkWMTrKQbXVizZQxeQNOT7d6b/1J7M9sTTWIl/1Q==</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
		_filePath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + "\\CMS\\";
		_infoFileName = "info.lic";
		_authFileName = "auth.lic";
		_aesKey = "AesKey_CMSInfo";
		_aesIVStr = "UUDDLLRRAABBBBAA";
		string hardwareCode = GetHardwareCode(0);
		if (string.IsNullOrWhiteSpace(hardwareCode))
		{
			SYCLog.Error("初始化硬件码获取失败");
			return;
		}
		if (TryLoadFile(_infoFileName, out var license))
		{
			string[] snInfo = license.Split(':');
			if (snInfo.Length == 2)
			{
				_serialNumber = snInfo[0];
				_randomNumber = snInfo[1];
				string usedCode = SerialNumberUtils.GetSericeNumberData(_serialNumber, _randomNumber);
				if (!hardwareCode.Equals(usedCode))
				{
					SYCLog.Error("序列号不匹配：" + usedCode + "||" + hardwareCode);
				}
			}
		}
		else if (!TryGenerateSerialNumber(hardwareCode))
		{
			SYCLog.Error("生成序列号失败，请检查日志查看错误详情");
		}
		RunAuthWithHardwareCode(hardwareCode);
	}

	public static string GenerateSerialNumber()
	{
		string hardwareCode = GetHardwareCode(0);
		if (string.IsNullOrWhiteSpace(hardwareCode))
		{
			SYCLog.Error("初始化硬件码获取失败");
			return string.Empty;
		}
		if (!TryGenerateSerialNumber(hardwareCode))
		{
			SYCLog.Error("生成序列号失败，请检查日志查看错误详情");
			return string.Empty;
		}
		return SerialNumber;
	}

	private static bool TryGenerateSerialNumber(string argHardwareCode)
	{
		if (string.IsNullOrWhiteSpace(argHardwareCode))
		{
			SYCLog.Error("生成序列号失败：获取的硬件码为空");
			return false;
		}
		_randomNumber = SerialNumberUtils.MakeRandomNumber(argHardwareCode.Length);
		_serialNumber = SerialNumberUtils.MakeSericeNumber(argHardwareCode, _randomNumber);
		string infoSN = $"{SerialNumber}:{_randomNumber}";
		if (!TrySaveFile(_infoFileName, infoSN))
		{
			SYCLog.Error("生成序列号失败：保存序列号失败，请检查用户权限");
			return false;
		}
		return true;
	}

	public static AuthResult RunAuthWithRsa(string argLicense)
	{
		try
		{
			string hardwareCode = GetHardwareCode(0);
			if (string.IsNullOrWhiteSpace(hardwareCode))
			{
				SYCLog.Error("硬件码获取失败");
				return AuthResult.AuthExpired;
			}
			AuthResult result = RunAuth(hardwareCode, argLicense);
			if (result == AuthResult.Success && !TrySaveFile(_authFileName, argLicense))
			{
				return AuthResult.FailToSaveAuthFile;
			}
			return result;
		}
		catch (Exception ex)
		{
			SYCLog.Error("激活授权失败：" + ex);
			return AuthResult.CodeError;
		}
	}

	public static AuthResult RunAuthWithFilePath(string argFilePath)
	{
		try
		{
			if (string.IsNullOrEmpty(argFilePath))
			{
				return AuthResult.FailToLoadAuthFile;
			}
			if (!File.Exists(argFilePath))
			{
				return AuthResult.FailToLoadAuthFile;
			}
			byte[] bytes = File.ReadAllBytes(argFilePath);
			return RunAuthWithRsa(Encoding.UTF8.GetString(bytes));
		}
		catch (Exception ex)
		{
			SYCLog.Error("激活授权失败：" + ex);
			return AuthResult.CodeError;
		}
	}

	public static AuthResult RunAuthWithHardwareCode(string argHardwareCode)
	{
		try
		{
			string license = null;
			if (!TryLoadFile(_authFileName, out license))
			{
				return AuthResult.FailToLoadAuthFile;
			}
			return RunAuth(argHardwareCode, license);
		}
		catch (Exception ex)
		{
			SYCLog.Error("激活授权失败：" + ex);
			return AuthResult.CodeError;
		}
	}

	private static AuthResult RunAuth(string argHardwareCode, string argLicense)
	{
		try
		{
			loadRunAuth = true;
			_hasAuth = false;
			CMSLicenseInfoExtend data = JsonConvert.DeserializeObject<CMSLicenseInfoExtend>(License.Verify(argLicense, _rsaPublicKey));
			if (data == null)
			{
				return AuthResult.AuthInvalid;
			}
			string sn = data.SerialNumber;
			if (SerialNumber == sn && SerialNumberUtils.GetSericeNumberData(sn, _randomNumber) == argHardwareCode)
			{
				_lastCheckTime = DateTime.Now;
				DateTime et = data.ExpiredTime.AddDays(1.0).AddMilliseconds(-1.0);
				if (!data.IsPermanent)
				{
					if (_lastCheckTime > et)
					{
						return AuthResult.AuthExpired;
					}
					_expiredTime = et;
					_hasExpiredTime = true;
				}
				else
				{
					_expiredTime = et;
					_hasExpiredTime = false;
				}
				_authorizationValue = data.ModuleAuth;
				_authorizationPoint = data.PointAuth;
				_manufacturer = data.Manufacturer;
				_hasAuth = true;
				SYCLog.Info("加载授权并进行有效性验证,授权完成设置为true");
				return AuthResult.Success;
			}
			return AuthResult.AuthMismatch;
		}
		catch (Exception)
		{
			return AuthResult.CodeError;
		}
		finally
		{
			loadRunAuth = false;
		}
	}

	public static void UpdateAuthTimeFromLocal()
	{
		if (loadRunAuth || !HasAuth || !HasExpiredTime)
		{
			return;
		}
		DateTime dt = DateTime.Now;
		if (dt < _lastCheckTime || dt > ExpiredTime)
		{
			_lastCheckTime = dt;
			if (!(_lastCheckTime < ExpiredTime))
			{
				_hasAuth = false;
				SYCLog.Info("定时更新授权有效性,设置为fasle");
				_hasExpiredTime = false;
			}
		}
		else
		{
			_lastCheckTime = DateTime.Now;
		}
	}

	private static string GetHardwareCode(short retryCount = 0)
	{
		try
		{
			string cpuID = null;
			string baseBoardSN = null;
			string machineGuid = null;
			using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementClass("Win32_Processor").GetInstances().GetEnumerator())
			{
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject mo = (ManagementObject)managementObjectEnumerator.Current;
					if (mo.Properties["ProcessorId"].Value != null)
					{
						cpuID = mo.Properties["ProcessorId"].Value.ToString();
					}
				}
			}
			using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = new ManagementClass("Win32_BaseBoard").GetInstances().GetEnumerator())
			{
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject mo2 = (ManagementObject)managementObjectEnumerator.Current;
					if (mo2.Properties["SerialNumber"].Value != null)
					{
						baseBoardSN = mo2.Properties["SerialNumber"].Value.ToString();
					}
				}
			}
			RegistryKey keyBase = ((!Environment.Is64BitOperatingSystem) ? RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32) : RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64));
			RegistryKey key = keyBase.OpenSubKey("SOFTWARE\\Microsoft\\Cryptography", RegistryKeyPermissionCheck.ReadSubTree);
			if (key != null && key.GetValue("MachineGuid") != null)
			{
				machineGuid = key.GetValue("MachineGuid").ToString();
			}
			cpuID = ((!string.IsNullOrWhiteSpace(cpuID)) ? new string(cpuID.Where((char c) => char.IsLetterOrDigit(c)).ToArray()) : "FFFFFFFFFF");
			baseBoardSN = ((!string.IsNullOrWhiteSpace(baseBoardSN)) ? new string(baseBoardSN.Where((char c) => char.IsLetterOrDigit(c)).ToArray()) : "FFFFFFFFFF");
			machineGuid = ((!string.IsNullOrWhiteSpace(machineGuid)) ? machineGuid.Replace("-", string.Empty) : "FFFFFFFFFF");
			return $"{cpuID}-{baseBoardSN}-{machineGuid}";
		}
		catch (Exception ex)
		{
			if (retryCount < 5)
			{
				Thread.Sleep(100);
				retryCount++;
				return GetHardwareCode(retryCount);
			}
			SYCLog.Error("获取硬件码失败" + ex);
			return string.Empty;
		}
	}

	public static bool TryLoadFile(string fileName, out string fileContent, bool isOutPath = false)
	{
		string file = null;
		file = ((isOutPath || fileName.Contains("\\")) ? fileName : (_filePath + fileName));
		fileContent = null;
		try
		{
			if (File.Exists(file))
			{
				string contentAesStr = Encoding.UTF8.GetString(File.ReadAllBytes(file));
				if (!string.IsNullOrWhiteSpace(contentAesStr))
				{
					string contentStr = AESDecrypt(contentAesStr);
					if (!string.IsNullOrWhiteSpace(contentStr))
					{
						fileContent = contentStr;
						return true;
					}
				}
			}
		}
		catch (Exception ex)
		{
			SYCLog.Error("读取文件出错：" + ex);
			return false;
		}
		return false;
	}

	public static bool TrySaveFile(string fileName, string fileContent)
	{
		if (!Directory.Exists(_filePath))
		{
			Directory.CreateDirectory(_filePath);
		}
		string file = _filePath + fileName;
		try
		{
			if (File.Exists(file))
			{
				string historyPath = $"{_filePath}History\\";
				string historyFile = string.Format("{0}[{1}]{2}", historyPath, DateTime.Now.ToString("yyyyMMddHHmmssfff"), fileName);
				if (!Directory.Exists(historyPath))
				{
					Directory.CreateDirectory(historyPath);
				}
				File.Move(file, historyFile);
			}
			string contentAesStr = AESEncrypt(fileContent);
			byte[] contentBytes = Encoding.UTF8.GetBytes(contentAesStr);
			File.WriteAllBytes(file, contentBytes);
			return true;
		}
		catch (Exception ex)
		{
			SYCLog.Error("保存文件出错：" + ex);
			return false;
		}
	}

	private static string AESEncrypt(string Data)
	{
		return AESEncrypt(Data, _aesKey, _aesIVStr);
	}

	private static string AESEncrypt(string encryptData, string aesKey, string aesIV)
	{
		byte[] plainBytes = Encoding.UTF8.GetBytes(encryptData);
		byte[] bKey = new byte[32];
		Array.Copy(Encoding.UTF8.GetBytes(aesKey.PadRight(bKey.Length)), bKey, bKey.Length);
		byte[] bVector = new byte[16];
		Array.Copy(Encoding.UTF8.GetBytes(aesIV.PadRight(bVector.Length)), bVector, bVector.Length);
		byte[] Cryptograph = null;
		Rijndael Aes = Rijndael.Create();
		try
		{
			using MemoryStream Memory = new MemoryStream();
			using CryptoStream Encryptor = new CryptoStream(Memory, Aes.CreateEncryptor(bKey, bVector), CryptoStreamMode.Write);
			Encryptor.Write(plainBytes, 0, plainBytes.Length);
			Encryptor.FlushFinalBlock();
			Cryptograph = Memory.ToArray();
		}
		catch
		{
			Cryptograph = null;
		}
		return Convert.ToBase64String(Cryptograph);
	}

	private static string AESDecrypt(string Data)
	{
		return AESDecrypt(Data, _aesKey, _aesIVStr);
	}

	private static string AESDecrypt(string decryptData, string aesKey, string aesIV)
	{
		byte[] encryptedBytes = Convert.FromBase64String(decryptData);
		byte[] bKey = new byte[32];
		Array.Copy(Encoding.UTF8.GetBytes(aesKey.PadRight(bKey.Length)), bKey, bKey.Length);
		byte[] bVector = new byte[16];
		Array.Copy(Encoding.UTF8.GetBytes(aesIV.PadRight(bVector.Length)), bVector, bVector.Length);
		byte[] original = null;
		Rijndael Aes = Rijndael.Create();
		try
		{
			using MemoryStream Memory = new MemoryStream(encryptedBytes);
			using CryptoStream Decryptor = new CryptoStream(Memory, Aes.CreateDecryptor(bKey, bVector), CryptoStreamMode.Read);
			using MemoryStream originalMemory = new MemoryStream();
			byte[] Buffer = new byte[1024];
			int readBytes = 0;
			while ((readBytes = Decryptor.Read(Buffer, 0, Buffer.Length)) > 0)
			{
				originalMemory.Write(Buffer, 0, readBytes);
			}
			original = originalMemory.ToArray();
		}
		catch
		{
			original = null;
		}
		return Encoding.UTF8.GetString(original);
	}
}
