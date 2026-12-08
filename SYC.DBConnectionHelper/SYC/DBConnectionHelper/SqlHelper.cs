using System;

namespace SYC.DBConnectionHelper;

public abstract class SqlHelper<TSqlHelper> : IDisposable
{
	protected abstract TSqlHelper GetConnection(string connectStr);

	protected abstract void ResetConnection(TSqlHelper conn);

	public abstract void Dispose();
}
