using System.Data.Entity;
using SQLite.CodeFirst;

namespace BaseDataBase;

public class BaseDbInitializer : SqliteCreateDatabaseIfNotExists<BaseDbContext>
{
	public BaseDbInitializer(DbModelBuilder modelBuilder)
		: base(modelBuilder)
	{
	}
}
