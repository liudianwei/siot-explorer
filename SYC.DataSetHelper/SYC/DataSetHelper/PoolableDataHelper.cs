using System;
using System.Collections.Concurrent;
using SYC.DBConnectionHelper;

namespace SYC.DataSetHelper;

public class PoolableDataHelper : DataHelper
{
	public static readonly PoolableDataHelper Instance = new PoolableDataHelper();

	private readonly ConcurrentDictionary<string, ZipHelper> zipHlpers = new ConcurrentDictionary<string, ZipHelper>();

	private readonly ConcurrentDictionary<string, MsSqlHelper> mssqlHelpers = new ConcurrentDictionary<string, MsSqlHelper>();

	private readonly ConcurrentDictionary<string, MySqlHelper> mysqlHelpers = new ConcurrentDictionary<string, MySqlHelper>();

	protected override ZipHelper LoadData(string filePath, Guid dataSetId)
	{
		return zipHlpers.GetOrAdd(filePath, (string g) => base.LoadData(filePath, dataSetId));
	}

	protected override MsSqlHelper GetMsSqlHelper(DataSourceItem datasourceItem)
	{
		return mssqlHelpers.GetOrAdd(datasourceItem.Server, (string g) => new PoolMsSqlHelper(datasourceItem.Server, datasourceItem.DataBase, datasourceItem.UserName, datasourceItem.Password));
	}

	protected override MySqlHelper GetMySqlHelper(DataSourceItem datasourceItem)
	{
		return mysqlHelpers.GetOrAdd(datasourceItem.Server, (string g) => new PoolMySqlHelper(datasourceItem.Server, datasourceItem.DataBase, datasourceItem.UserName, datasourceItem.Password));
	}
}
