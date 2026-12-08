using System.Data.Entity.Core.EntityClient;
using System.Data.SQLite;
using System.Data.SqlClient;
using MySql.Data.MySqlClient;
using SYC.Common;

namespace SYC.DBConnectionHelper;

public class EFHelper
{
	public static SqlConnection GetSqlConnection(string argCatalog)
	{
		return new SqlConnection(GetEntitySqlConnectionString(argCatalog));
	}

	public static string GetEntitySqlConnectionString(string argModel)
	{
		string argDataSource = ConfigurationManagerHelper.Read("MSSQLDataSource");
		string catalog = ConfigurationManagerHelper.Read("MSSQLCatalog");
		string user = ConfigurationManagerHelper.Read("MSSQLUser");
		string pwd = ConfigurationManagerHelper.Read("MSSQLPWD");
		return GetEntitySqlConnectionString(argDataSource, catalog, user, pwd, argModel);
	}

	public static string GetEntitySqlConnectionString(string argDataSource, string argCatalog, string argUser, string argPwd, string argModel)
	{
		EntityConnectionStringBuilder entityConnectionStringBuilder = new EntityConnectionStringBuilder();
		entityConnectionStringBuilder.Provider = "System.Data.SqlClient";
		entityConnectionStringBuilder.ProviderConnectionString = $"data source={argDataSource};initial catalog={argCatalog};persist security info=True;user id={argUser};password={argPwd};MultipleActiveResultSets=True;App=EntityFramework";
		entityConnectionStringBuilder.Metadata = string.Format("res://*/{0}.csdl|res://*/{0}.ssdl|res://*/{0}.msl", argModel);
		return entityConnectionStringBuilder.ConnectionString;
	}

	public static MySqlConnection GetMySqlConnection(string argCatalog)
	{
		return new MySqlConnection(GetEntityMySqlConnectionString(argCatalog));
	}

	public static string GetEntityMySqlConnectionString(string argCatalog)
	{
		string server = ConfigurationManagerHelper.Read("MySQLServer");
		string user = ConfigurationManagerHelper.Read("MySQLUserID");
		string pwd = ConfigurationManagerHelper.Read("MySQLPassword");
		string port = ConfigurationManagerHelper.Read("MySQLPort");
		return string.Format("server={0};user id={2};password={3};connect timeout=15;persistsecurityinfo=true;port={4};database={1};charset=utf8mb4", server, argCatalog, user, pwd, port);
	}

	public static string GetEntityMySqlConnectionString(string argDataSource, string argCatalog, string argUser, string argPwd, string argModel)
	{
		EntityConnectionStringBuilder entityConnectionStringBuilder = new EntityConnectionStringBuilder();
		entityConnectionStringBuilder.Provider = "MySql.Data.MySqlClient";
		entityConnectionStringBuilder.ProviderConnectionString = string.Format("server={0};user id={2};password={3};persistsecurityinfo=True;database={1};Charset=utf8mb4", argDataSource, argCatalog, argUser, argPwd);
		entityConnectionStringBuilder.Metadata = string.Format("res://*/{0}.csdl|res://*/{0}.ssdl|res://*/{0}.msl", argModel);
		return entityConnectionStringBuilder.ConnectionString;
	}

	public static SQLiteConnection GetSQLiteConnection(string argPath)
	{
		return new SQLiteConnection("Data Source=" + argPath + "; BinaryGUID=False");
	}

	public static string GetEntitySqliteConnectionString(string argModel, string database)
	{
		string Path = ConfigurationManagerHelper.Read("ProjectPath") + "\\datasource\\" + database;
		return new EntityConnectionStringBuilder
		{
			Metadata = string.Format("res://*/{0}.csdl|res://*/{0}.ssdl|res://*/{0}.msl", argModel),
			Provider = "System.Data.SQLite.EF6",
			ProviderConnectionString = $"data source={Path};BinaryGUID=False"
		}.ConnectionString;
	}
}
