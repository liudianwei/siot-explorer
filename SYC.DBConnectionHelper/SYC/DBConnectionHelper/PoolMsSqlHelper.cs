using System.Data.SqlClient;

namespace SYC.DBConnectionHelper;

public class PoolMsSqlHelper : MsSqlHelper
{
	private readonly SqlConnection connection;

	public PoolMsSqlHelper(string argServer, string argDatabase, string argUserID, string argPwd)
		: base(argServer, argDatabase, argUserID, argPwd)
	{
		connection = new SqlConnection(connectStr);
	}

	protected override SqlConnection GetConnection(string connectStr)
	{
		return GetConnection();
	}

	protected override SqlConnection GetConnection()
	{
		return connection;
	}

	protected override void ResetConnection(SqlConnection conn)
	{
	}

	public override void Dispose()
	{
		connection.Dispose();
	}
}
