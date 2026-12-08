using System;
using System.Data;
using System.Data.Entity;

namespace SYC.DBConnectionHelper;

public class SQLiteConnectionEx : IDisposable
{
	private DbContext _dbContext;

	private DbContext _dbContextResource;

	private DbContextTransaction _tran;

	public SQLiteConnectionEx(ref DbContext dbContext, DbContext dbContextResource)
	{
		_dbContext = dbContext;
		_dbContextResource = dbContextResource;
		dbContext = dbContext ?? _dbContextResource;
		if (_dbContext == null && _dbContextResource != null)
		{
			_tran = _dbContextResource.Database.BeginTransaction();
		}
		DbContext obj = dbContext;
		if (obj == null || obj.Database.Connection.State != ConnectionState.Open)
		{
			dbContext?.Database.Connection.Open();
		}
	}

	public void Dispose()
	{
		if (_dbContext == null && _dbContextResource != null)
		{
			_tran.Commit();
			_dbContextResource.Dispose();
		}
	}
}
