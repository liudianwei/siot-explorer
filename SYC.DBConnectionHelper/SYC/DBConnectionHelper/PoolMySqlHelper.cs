using MySql.Data.MySqlClient;

namespace SYC.DBConnectionHelper;

public class PoolMySqlHelper : MySqlHelper
{
	private readonly MySqlConnection connection;

	public PoolMySqlHelper(string argServer, string argDatabase, string argUserID, string argPwd, string argPort = "3306")
		: base(argServer, argDatabase, argUserID, argPwd, argPort)
	{
		connection = new MySqlConnection(connectStr);
	}

	protected override MySqlConnection GetConnection(string connectStr)
	{
		return GetConnection();
	}

	protected override MySqlConnection GetConnection()
	{
		return connection;
	}

	protected override void ResetConnection(MySqlConnection conn)
	{
	}

	public override void Dispose()
	{
		connection.Dispose();
	}
}
