using System.Data.Entity;
using SQLite.CodeFirst;

namespace SCMSDataBase;

public class ScmsDbInitializer : SqliteCreateDatabaseIfNotExists<ScmsDbContext>
{
	public ScmsDbInitializer(DbModelBuilder modelBuilder)
		: base(modelBuilder)
	{
	}

	protected override void Seed(ScmsDbContext context)
	{
		base.Seed(context);
	}
}
