namespace SYC.EncryptedSoftHelper;

public enum AuthResult
{
	Success,
	AuthExpired,
	AuthMismatch,
	AuthInvalid,
	FailToLoadAuthFile,
	FailToSaveAuthFile,
	FailToGetNetTime,
	CodeError
}
