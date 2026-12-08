using System;
using Newtonsoft.Json;
using SYC.EncryptedDogHelper;
using SYC.EncryptedSoftHelper;
using SYC.LogToFile;

namespace SYC.AuthManager;

public static class Auth
{
	private static AuthType _lastAuthType;

	private static AuthType _authType;

	private static string _serialNumber;

	private static string _manufacturer;

	private static bool _isPermanent;

	private static DateTime _expiredTime;

	private static bool _hasAuthorizationValue;

	private static ulong _authorizationValue;

	private static string _authorizationPoint;

	private static bool _authorizationValueMismatch;

	public static AuthType AuthType
	{
		get
		{
			return _authType;
		}
		set
		{
			_authType = value;
		}
	}

	public static string SerialNumber => _serialNumber;

	public static string Manufacturer => _manufacturer;

	public static bool IsPermanent => _isPermanent;

	public static DateTime ExpiredTime => _expiredTime;

	public static bool HasAuthorizationValue => _hasAuthorizationValue;

	public static ulong AuthorizationValue => _authorizationValue;

	public static string AuthorizationPoint => _authorizationPoint;

	public static bool AuthorizationValueMismatch => _authorizationValueMismatch;

	static Auth()
	{
		_lastAuthType = AuthType.None;
		_authType = AuthType.None;
		_serialNumber = string.Empty;
		_manufacturer = string.Empty;
		_isPermanent = false;
		_expiredTime = DateTime.Now;
		_hasAuthorizationValue = false;
		_authorizationValue = 0uL;
		_authorizationValueMismatch = false;
		_serialNumber = SoftHelper.SerialNumber;
		_manufacturer = SoftHelper.Manufacturer;
		_isPermanent = !SoftHelper.HasExpiredTime;
		_expiredTime = SoftHelper.ExpiredTime;
		if (EncryptedDog.CheckEncryptedDogStatus())
		{
			UpdateDog();
			_lastAuthType = AuthType.Dog;
		}
		else if (SoftHelper.HasAuth)
		{
			UpdateSoft();
			_lastAuthType = AuthType.Soft;
		}
		_authorizationValueMismatch = false;
	}

	private static void UpdateSoft()
	{
		_authType = AuthType.Soft;
		_serialNumber = SoftHelper.SerialNumber;
		_manufacturer = SoftHelper.Manufacturer;
		_isPermanent = !SoftHelper.HasExpiredTime;
		_expiredTime = SoftHelper.ExpiredTime;
		_hasAuthorizationValue = true;
		ulong data = (ulong)SoftHelper.AuthorizationValue;
		if (_authorizationValue != data || _authorizationPoint == SoftHelper.AuthorizationPoint)
		{
			_authorizationValueMismatch = true;
		}
		_authorizationValue = data;
		_authorizationPoint = SoftHelper.AuthorizationPoint;
	}

	private static void UpdateDog()
	{
		_authType = AuthType.Dog;
		_isPermanent = true;
		_hasAuthorizationValue = true;
		string data = EncryptedDog.GetAuthorizationValues();
		ulong auValue = 18446744073709551612uL;
		string auPoint = null;
		if (!string.IsNullOrEmpty(data) && !ulong.TryParse(data, out auValue))
		{
			dynamic json = JsonConvert.DeserializeObject<object>(data);
			if (json != null)
			{
				auPoint = json.AuthorizedPoint;
				auValue = json.AuthorizedValue;
			}
		}
		if (_authorizationValue != auValue || _authorizationPoint != auPoint)
		{
			_authorizationValueMismatch = true;
		}
		_authorizationPoint = auPoint;
		_authorizationValue = auValue;
	}

	public static bool CheckAuthStatus()
	{
		switch (AuthType)
		{
		case AuthType.Dog:
			if (EncryptedDog.CheckEncryptedDogStatus())
			{
				if (_lastAuthType != AuthType.Dog)
				{
					_lastAuthType = AuthType.Dog;
					UpdateDog();
				}
				return true;
			}
			break;
		case AuthType.Soft:
			SoftHelper.UpdateAuthTimeFromLocal();
			if (SoftHelper.HasAuth)
			{
				if (_lastAuthType != AuthType.Soft)
				{
					_lastAuthType = AuthType.Soft;
					UpdateSoft();
				}
				return true;
			}
			break;
		default:
			if (EncryptedDog.CheckEncryptedDogStatus())
			{
				_lastAuthType = AuthType.Dog;
				UpdateDog();
				return true;
			}
			break;
		}
		return false;
	}

	public static bool ImportAuth(string argFilePath)
	{
		AuthResult result = SoftHelper.RunAuthWithFilePath(argFilePath);
		if (result == AuthResult.Success)
		{
			UpdateSoft();
			AuthorizationHelper.RefreshAuthorization();
			return true;
		}
		SYCLog.Info("激活授权失败：" + result);
		return false;
	}
}
