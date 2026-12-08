using System;
using System.Data.Entity;
using SIOTExplorer.NodeDb.Entity;
using SQLite.CodeFirst;

namespace SIOTExplorer.NodeDb;

public class NodeDbInitializer : SqliteCreateDatabaseIfNotExists<NodeDbContext>
{
	public NodeDbInitializer(DbModelBuilder modelBuilder)
		: base(modelBuilder)
	{
	}

	protected override void Seed(NodeDbContext context)
	{
		scmsConfig config = new scmsConfig
		{
			Id = Guid.NewGuid(),
			Key = "NodeDbId",
			Value = context.NodeId.ToString(),
			RecordTime = DateTime.Now
		};
		context.Set<scmsConfig>().Add(config);
		base.Seed(context);
	}
}
